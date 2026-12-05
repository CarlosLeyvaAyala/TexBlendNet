// DMLib includes must be deleted once nuget works again
#I "..\..\DMLib-FSharp"
#load "Combinators.fs"
#load "MathL.fs"
#load "Result.fs"
#load "Option.fs"
#load "Tuples.fs"
#load "Array.fs"
#load "String.fs"
#load "List.fs"
#load "Map.fs"
#load "Dictionary.fs"
#load "Objects.fs"
#load "Collections.fs"
#load "Files.fs"
#load "IO\IO.Path.fs"
#load "IO\File.fs"
#load "IO\Directory.fs"
#load "IO\Extensions.fs"
#load "Json.fs"
#load "Misc.fs"
#load "Types\NonEmptyString.fs"
#load "Types\RecordId.fs"
#load "Types\MemoryAddress.fs"
#load "Types\CanvasPoint.fs"
#load "Types\Chance.fs"
#load "Types\Skyrim\EDID.fs"
#load "Types\Skyrim\Weight.fs"
#load "Types\Skyrim\EspFileName.fs"
#load "Types\Skyrim\UniqueId.fs"

// project
#load "Domain.fs"

open System
open System.IO
open TexBlend.Core
open DMLib
open DMLib.String
open DMLib.IO
open DMLib.IO.Path

let libraryPath =
    @"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library"


module Scanner =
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

        let allChildren = childDirs @ childFiles

        if List.isEmpty allChildren then
            None
        else
            let fileChildren = allChildren |> List.filter (fun c -> not c.IsDirectory)
            let dirChildren = allChildren |> List.filter (fun c -> c.IsDirectory)

            // VS Code style compaction: If there are NO files and EXACTLY ONE subfolder,
            // flatten them into a single combined node label.
            if List.isEmpty fileChildren && dirChildren.Length = 1 then
                let singleChild = dirChildren.Head

                Some
                    { Name = sprintf "%s / %s" dirInfo.Name singleChild.Name
                      FullPath = singleChild.FullPath
                      IsDirectory = true
                      Tooltip = ""
                      Children = singleChild.Children }
            else
                Some
                    { Name = dirInfo.Name
                      FullPath = dirInfo.FullName
                      IsDirectory = true
                      Tooltip = ""
                      Children = allChildren }

    let scanDirectory (rootPath: string) : FileNode option =
        let dirInfo = DirectoryInfo(rootPath)
        if not dirInfo.Exists then None else scanRecursive dirInfo

Scanner.scanDirectory libraryPath
