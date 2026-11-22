namespace Backend

open System.IO
open DMLib
open DMLib.String
open DMLib.Collections
open DMLib.IO
open System.Windows.Controls
open Backend.Layers
open ImageMagick
open System
open System.Diagnostics

type PageCtx() =
    inherit DMLib_WPF.WPFBindable()

    let root = LibraryItem("Body and Feet - Color", "")
    let mutable sortedLayers: string list = []
    let mutable canvasLayers: CanvasLayer list = []
    let mutable selectedIdx = -1
    let mutable isExporting = false

    let addCanvasLayer filename =
        let topMost =
            match canvasLayers with
            | [] -> 0
            | lst -> lst |> List.maxBy (fun v -> v.ZIndex) |> (fun v -> v.ZIndex + 1)

        canvasLayers <- canvasLayers @ [ CanvasLayer(filename, topMost) ]

    do
        let basePath =
            @"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\Body and Feet\Color\"

        let (|ShouldBeIgnored|_|) fn =
            fn |> Path.changeExt ".ignore" |> File.Exists |> Option.ofBool ()

        Directory.GetFiles(basePath, "*.*", SearchOption.AllDirectories)
        |> Array.Parallel.filter (function
            | ShouldBeIgnored _ -> false
            | IsInExtensionList [ "png" ] _ -> true
            | _ -> false)
        |> Array.map (Tuple.dupMapSnd (replace basePath ""))
        |> Array.iter (fun v -> root.Add v)

    member _.Root = root

    member _.LayersDisplay =
        sortedLayers |> List.map SortableLayer |> List.rev |> toObservableCollection

    member _.CanvasLayers = canvasLayers |> toObservableCollection

    member t.AddLayer filename =
        sortedLayers <- sortedLayers @ [ filename ]
        addCanvasLayer filename

        [ nameof t.LayersDisplay; nameof t.CanvasLayers ] |> t.OnPropertyChanged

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
        match canvasLayers |> List.filter (fun v -> v.ZIndex = selectedIdx) with
        | [] -> CanvasLayer("", -1) // Dummy canvas
        | i :: _ -> i

    member _.Blend(filename: string) =
        let o = canvasLayers |> List.sortBy (fun i -> i.ZIndex)
        let bg = new MagickImage(o[0].FileName)

        let generate =
            o
            |> List.skip 1
            |> List.map (fun v ->
                fun () ->
                    let fg = new MagickImage(v.FileName)
                    bg.Blend v.Opacity fg)

        let save () = bg.Write filename

        generate
        |> List.toArray
        |> Array.append' [| save |]
        |> Array.map (fun f -> Action(f))

    member _.ProgressAsInt (i: int) (n: int) =
        Debug.WriteLine i
        Debug.WriteLine n
        Debug.WriteLine DateTime.Now

        float (i + 1) / float n |> MathL.floatToPercent |> int

    // TODO: Use state machine
    member t.IsExporting
        with get () = isExporting
        and set v =
            isExporting <- v
            nameof t.IsExporting |> t.OnPropertyChanged
