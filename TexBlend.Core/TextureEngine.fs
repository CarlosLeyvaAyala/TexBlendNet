module TexBlend.Core.TextureEngine

open System
open System.IO
open System.Runtime.InteropServices
open DirectXTexNet
open DMLib.String
open DMLib.IO
open DMLib.IO.Path

/// Loads .dds, .tga, or .png into a standardized RGBA8888 TextureData
let loadTexture (filePath: string) : TextureData =
    use scratch =
        match filePath with
        | IsExtension "dds" _ -> TexHelper.Instance.LoadFromDDSFile(filePath, DDS_FLAGS.NONE)
        | IsExtension "tga" _ -> TexHelper.Instance.LoadFromTGAFile(filePath)
        | _ -> TexHelper.Instance.LoadFromWICFile(filePath, WIC_FLAGS.NONE)

    let meta = scratch.GetMetadata()

    // Decompress if block-compressed, or convert format to standard RGBA8888
    use uncompressed =
        if TexHelper.Instance.IsCompressed(meta.Format) then
            scratch.Decompress(DXGI_FORMAT.R8G8B8A8_UNORM)
        elif meta.Format <> DXGI_FORMAT.R8G8B8A8_UNORM then
            scratch.Convert(DXGI_FORMAT.R8G8B8A8_UNORM, TEX_FILTER_FLAGS.DEFAULT, 0.5f)
        else
            scratch

    let img = uncompressed.GetImage(0, 0, 0)
    let byteCount = meta.Width * meta.Height * 4
    let buffer = Array.zeroCreate<byte> byteCount
    Marshal.Copy(img.Pixels, buffer, 0, byteCount)

    { Width = meta.Width
      Height = meta.Height
      Pixels = buffer }

/// Composites visible layers from bottom to top supporting Normal, Add, and Multiply blend modes
let compositeLayers (layers: LayerItem seq) : TextureData option =
    let visibleLayers = layers |> Seq.filter (fun l -> l.IsVisible) |> Seq.toArray

    if visibleLayers.Length = 0 then
        None
    else
        let width = visibleLayers.[0].Texture.Width
        let height = visibleLayers.[0].Texture.Height
        let totalBytes = width * height * 4
        let output = Array.zeroCreate<byte> totalBytes

        for layer in visibleLayers do
            if layer.Texture.Width = width && layer.Texture.Height = height then
                let src = layer.Texture.Pixels
                let opacity = Math.Clamp(layer.Opacity, 0.0f, 1.0f)

                for i in 0..4 .. (totalBytes - 4) do
                    let sr = float32 src.[i] / 255.0f
                    let sg = float32 src.[i + 1] / 255.0f
                    let sb = float32 src.[i + 2] / 255.0f
                    let sa = (float32 src.[i + 3] / 255.0f) * opacity

                    if sa > 0.0f then
                        let dr = float32 output.[i] / 255.0f
                        let dg = float32 output.[i + 1] / 255.0f
                        let db = float32 output.[i + 2] / 255.0f
                        let da = float32 output.[i + 3] / 255.0f

                        let br, bg, bb =
                            match layer.BlendMode with
                            | BlendMode.Add -> min 1.0f (dr + sr), min 1.0f (dg + sg), min 1.0f (db + sb)
                            | BlendMode.Multiply -> dr * sr, dg * sg, db * sb
                            | BlendMode.Normal
                            | _ -> sr, sg, sb

                        let outA = sa + da * (1.0f - sa)

                        if outA > 0.0f then
                            let outR = (br * sa + dr * da * (1.0f - sa)) / outA
                            let outG = (bg * sa + dg * da * (1.0f - sa)) / outA
                            let outB = (bb * sa + db * da * (1.0f - sa)) / outA

                            output.[i] <- byte (Math.Clamp(outR * 255.0f, 0.0f, 255.0f))
                            output.[i + 1] <- byte (Math.Clamp(outG * 255.0f, 0.0f, 255.0f))
                            output.[i + 2] <- byte (Math.Clamp(outB * 255.0f, 0.0f, 255.0f))
                            output.[i + 3] <- byte (Math.Clamp(outA * 255.0f, 0.0f, 255.0f))

        Some
            { Width = width
              Height = height
              Pixels = output }

/// Flattens layers, auto-generates mipmaps, compresses to BC7_UNORM, and saves to a Skyrim SE ready DDS
let exportBc7Dds (layers: LayerItem seq) (outputPath: string) : bool =
    match compositeLayers layers with
    | None -> false
    | Some composite ->
        let handle = GCHandle.Alloc(composite.Pixels, GCHandleType.Pinned)

        try
            let ptr = handle.AddrOfPinnedObject()
            let slicePitch = int64 (composite.Width * composite.Height * 4)

            use baseImg =
                TexHelper.Instance.Initialize2D(
                    DXGI_FORMAT.R8G8B8A8_UNORM,
                    composite.Width,
                    composite.Height,
                    1,
                    1,
                    CP_FLAGS.NONE
                )

            let rawImg = baseImg.GetImage(0, 0, 0)
            Marshal.Copy(composite.Pixels, 0, rawImg.Pixels, composite.Pixels.Length)

            // Generate full mipmap chain automatically down to 1x1
            use mipChain = baseImg.GenerateMipMaps(TEX_FILTER_FLAGS.DEFAULT, 0)

            // Compress to BC7_UNORM using parallel CPU threads
            use compressed =
                mipChain.Compress(DXGI_FORMAT.BC7_UNORM, TEX_COMPRESS_FLAGS.PARALLEL, 0.5f)

            compressed.SaveToDDSFile(DDS_FLAGS.NONE, outputPath)
            true
        finally
            handle.Free()
