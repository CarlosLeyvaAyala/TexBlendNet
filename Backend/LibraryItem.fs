namespace Backend

open DMLib
open DMLib.String
open DMLib.Collections
open DMLib.IO.Path
open DMLib.IO.File
open DMLib.Combinators

type FileOrDirName = string

type LibraryItem(header, fullPath) =
    let mutable items: Map<FileOrDirName, LibraryItem> = Map.empty
    member val Header = header
    member val FullPath = fullPath

    member _.Items =
        items
        |> Map.toArray
        |> Array.Parallel.map snd
        |> toObservableCollection

    member _.IsFile =
        match fullPath with
        | IsEmptyStr -> false
        | _ -> true

    member _.Add(fullPath, relativePath) =
        match relativePath |> split "\\" |> Array.toList with
        | [ filename ] -> items <- items.Add(filename, LibraryItem(filename, fullPath))
        | dir :: rest ->
            let childDir =
                match items |> Map.tryFind dir with
                | None -> LibraryItem(dir, "")
                | Some d -> d

            items <- items.Add(dir, childDir)
            childDir.Add(fullPath, rest |> List.fold (smartFold "\\") "")
        | [] -> ()

    override t.ToString() = t.FullPath

    member private _.tooltipRaw =
        fullPath
        |> changeExt "txt"
        |> readAllText
        |> Option.defaultValue ""

    member t.Tooltip = t.tooltipRaw |> regexReplace @"^([A-Z])+: " ""
    member t.HasTooltip = Not isNullOrWhiteSpace t.Tooltip
    member t.HasWarning = t.tooltipRaw |> startsWith "WARNING: "
