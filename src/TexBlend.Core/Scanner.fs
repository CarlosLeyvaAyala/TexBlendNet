module TexBlend.Core.Scanner

open System
open System.IO
open TexBlend.Core
open DMLib
open DMLib.String
open DMLib.IO
open DMLib.IO.Path

let private (|IsValidExtension|_|) (filePath: string) =
    let ext = filePath |> getExt |> toLower

    if isExtensionL [ "png"; "tga"; "dds" ] ext then
        Some()
    else
        None

let private (|ShouldBeIgnored|_|) fn =
    fn |> Path.changeExt ".ignore" |> File.Exists |> Option.ofBool ()

let rec private scanRecursive (dirInfo: DirectoryInfo) : FileNode option =
    let files =
        dirInfo.GetFiles()
        |> Array.filter (fun f ->
            match f.FullName with
            | ShouldBeIgnored -> false
            | IsValidExtension -> true
            | _ -> false)

    let subDirs = dirInfo.GetDirectories()

    // Recursively scan subdirectories into an F# list
    let childDirs = subDirs |> Array.toList |> List.choose scanRecursive

    // Convert files into file nodes
    let childFiles =
        files
        |> Array.toList
        |> List.map (fun f ->
            { Name = f.Name
              FullPath = f.FullName
              IsDirectory = false
              Tooltip = f.FullName |> changeExt "txt" |> File.readAllText |> Option.defaultValue ""
              Children = [] })

    match childDirs @ childFiles with
    | [] -> None
    | allChildren ->
        let fileChildren = allChildren |> List.filter (fun c -> not c.IsDirectory)
        let dirChildren = allChildren |> List.filter (fun c -> c.IsDirectory)

        // VS Code style compaction: If there are NO files and EXACTLY ONE subfolder,
        // flatten them into a single combined node label.
        match fileChildren, dirChildren with
        | [], [ singleChild ] ->
            Some
                { Name = sprintf "%s / %s" dirInfo.Name singleChild.Name
                  FullPath = singleChild.FullPath
                  IsDirectory = true
                  Tooltip = ""
                  Children = singleChild.Children }

        | _ ->
            Some
                { Name = dirInfo.Name
                  FullPath = dirInfo.FullName
                  IsDirectory = true
                  Tooltip = ""
                  Children = allChildren }

let rec private sortChildren (f: FileNode) =
    match f.Children with
    | [] -> f
    | children ->
        let sortedSubs = children |> List.map sortChildren

        { f with
            Children = sortedSubs |> List.sortBy _.Name }

let internal scanDirectory (rootPath: string) : FileNode option =
    let dirInfo = DirectoryInfo(rootPath)

    if not dirInfo.Exists then
        None
    else
        dirInfo |> scanRecursive |> Option.map sortChildren

let ScanDirectory (rootPath: string) : FileNode = scanDirectory rootPath |> Option.toObj
