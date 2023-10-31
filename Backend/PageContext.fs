namespace Backend

open System.IO
open DMLib
open DMLib.String

type PageCtx() =
    let root = LibraryItem("Library", "")

    do
        let basePath =
            @"F:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\"

        Directory.GetFiles(basePath, "*.*", SearchOption.AllDirectories)
        |> Array.Parallel.map (Tuple.dupMapSnd (replace basePath ""))
        |> Array.iter (fun v -> root.Add v)

    member _.Root = root
