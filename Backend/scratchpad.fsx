#r "nuget: Magick.NET-Q8-x64"

// DMLib includes must be deleted once nuget works again
#load "..\..\DMLib-FSharp\Combinators.fs"
#load "..\..\DMLib-FSharp\MathL.fs"
#load "..\..\DMLib-FSharp\Result.fs"
#load "..\..\DMLib-FSharp\Option.fs"
#load "..\..\DMLib-FSharp\Tuples.fs"
#load "..\..\DMLib-FSharp\Array.fs"
#load "..\..\DMLib-FSharp\String.fs"
#load "..\..\DMLib-FSharp\List.fs"
#load "..\..\DMLib-FSharp\Map.fs"
#load "..\..\DMLib-FSharp\Dictionary.fs"
#load "..\..\DMLib-FSharp\Objects.fs"
#load "..\..\DMLib-FSharp\Collections.fs"
#load "..\..\DMLib-FSharp\Files.fs"
#load "..\..\DMLib-FSharp\IO\IO.Path.fs"
#load "..\..\DMLib-FSharp\IO\File.fs"
#load "..\..\DMLib-FSharp\IO\Directory.fs"
#load "..\..\DMLib-FSharp\Json.fs"
#load "..\..\DMLib-FSharp\Misc.fs"
#load "..\..\DMLib-FSharp\Types\NonEmptyString.fs"
#load "..\..\DMLib-FSharp\Types\RecordId.fs"
#load "..\..\DMLib-FSharp\Types\MemoryAddress.fs"
#load "..\..\DMLib-FSharp\Types\CanvasPoint.fs"
#load "..\..\DMLib-FSharp\Types\Chance.fs"
#load "..\..\DMLib-FSharp\Types\Skyrim\EDID.fs"
#load "..\..\DMLib-FSharp\Types\Skyrim\Weight.fs"
#load "..\..\DMLib-FSharp\Types\Skyrim\EspFileName.fs"
#load "..\..\DMLib-FSharp\Types\Skyrim\UniqueId.fs"

open System
open ImageMagick
open System.IO
open DMLib
open DMLib.String
open DMLib.IO.Path

#time "on"

//////////////////////////////////////////////////////
//type MagickImage with
//    member bg.Blend alpha (fg: MagickImage) =
//        fg.Evaluate(Channels.Alpha, EvaluateOperator.Divide, 1.0 / alpha)

//        if fg.Width <> bg.Width || fg.Height <> fg.Height then
//            fg.Resize(bg.Width, bg.Height)

//        bg.Composite(fg, CompositeOperator.Over)

//let t = @"F:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\test.png"

//let images =
//    [ "femalebody_1t.png", 1.0
//      "hairyt.png", 0.3
//      "flat.png", 1.0 ]
//    |> List.map (Tuple.mapFst (combine2 @"F:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces"))

//let bg = new MagickImage(fst images[0])

//images
//|> List.skip 1
//|> List.iter (fun (n, a) ->
//    use fg = new MagickImage(n)
//    bg.Blend a fg)

//bg.Write t

//////////////////////////////////////////////////////
type FileOrDirName = string

type LibraryItem(header, fullPath) =
    let mutable items: Map<FileOrDirName, LibraryItem> = Map.empty
    member val Header = header
    member val FullPath = fullPath
    member _.Items = items |> Map.toArray |> Array.Parallel.map snd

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



let basePath =
    @"F:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\"

let files =
    Directory.GetFiles(basePath, "*.*", SearchOption.AllDirectories)
    |> Array.Parallel.map (Tuple.dupMapSnd (replace basePath ""))


let root = LibraryItem("Library", "")
files |> Array.iter (fun v -> root.Add v)
root
root.Items[0]
root.Items[0].Items[0]
root.Items[0].Items[0].Items[0]
root.Items[0].Items[0].Items[0].Items[0]
root.Items[0].Items[0].Items[0].Items[0].Items[0]

fst files[0] |> changeExt "txt"



let fn =
    @"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\Body and Feet\Color\Diamond Skin\xx.png"

@"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\Body and Feet\Color\Diamond Skin\flat breasts.png"
|> changeExt ".ignore"
|> File.Exists

let (|ShouldBeIgnored|_|) fn =
    fn |> changeExt ".ignore" |> File.Exists |> Option.ofBool ()

(|ShouldBeIgnored|_|)
    "E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\Body and Feet\Color\Diamond Skin\xx.png"
