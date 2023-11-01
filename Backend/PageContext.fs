namespace Backend

open System.IO
open DMLib
open DMLib.String
open DMLib.Collections
open DMLib.IO
open System.Windows.Controls
open Backend.Layers
open ImageMagick

type PageCtx() =
    inherit DMLib_WPF.WPFBindable()

    let root = LibraryItem("Body and Feet - Color", "")
    let mutable sortedLayers: string list = []
    let mutable canvasLayers: CanvasLayer list = []
    let mutable selectedIdx = -1

    let addCanvasLayer filename =
        let topMost =
            match canvasLayers with
            | [] -> 0
            | lst ->
                lst
                |> List.maxBy (fun v -> v.ZIndex)
                |> fun v -> v.ZIndex + 1

        canvasLayers <- canvasLayers @ [ CanvasLayer(filename, topMost) ]

    do
        let basePath =
            @"F:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\Body and Feet\Color\"

        Directory.GetFiles(basePath, "*.*", SearchOption.AllDirectories)
        |> Array.Parallel.filter (function
            | IsInExtensionList [ "png" ] _ -> true
            | _ -> false)
        |> Array.Parallel.map (Tuple.dupMapSnd (replace basePath ""))
        |> Array.iter (fun v -> root.Add v)

    member val Canvas: Canvas = null with get, set
    member _.Root = root

    member _.LayersDisplay =
        sortedLayers
        |> List.map SortableLayer
        |> List.rev
        |> toObservableCollection

    member _.CanvasLayers = canvasLayers |> toObservableCollection

    member t.AddLayer filename =
        sortedLayers <- sortedLayers @ [ filename ]
        addCanvasLayer filename

        [ nameof t.LayersDisplay
          nameof t.CanvasLayers ]
        |> t.OnPropertyChanged

    member t.SelectLayerIndex
        with get () = selectedIdx
        and set zIndex =
            selectedIdx <-
                match sortedLayers.Length - 1, zIndex with
                | -1, _
                | _, -1 -> -1
                | 0, _ -> 0
                // Flip, because layers as presented to the player are reverse sorted
                | n, i -> [| 0..n |] |> Array.rev |> Array.item i

            nameof t.SelectedLayer |> t.OnPropertyChanged

    member _.SelectedLayer =
        match canvasLayers
              |> List.filter (fun v -> v.ZIndex = selectedIdx)
            with
        | [] -> CanvasLayer("", -1) // Dummy canvas
        | i :: _ -> i

    member _.Blend(filename: string) =
        let o = canvasLayers |> List.sortBy (fun i -> i.ZIndex)
        use bg = new MagickImage(o[0].FileName)

        o
        |> List.skip 1
        |> List.iter (fun v ->
            use fg = new MagickImage(v.FileName)
            bg.Blend v.Opacity fg)

        bg.Write filename
