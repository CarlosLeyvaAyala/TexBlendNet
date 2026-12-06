#r "nuget: DirectXTexNet, 1.0.7"
#r @"C:\Users\Osrail\.nuget\packages\directxtexnet\1.0.7\runtimes\win-x64\native\DirectXTexNetImpl.dll"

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
#load "TextureEngine.fs"

open System
open System.IO
open TexBlend.Core
open DMLib
open DMLib.String
open DMLib.IO
open DMLib.IO.Path

////////////////////////////////////////////////////////////////
let nugetRoot =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".nuget",
        "packages",
        "directxtexnet"
    )
// Adjust version folder if needed, or point to your bin\Debug\net10.0-windows\runtimes\win-x64\native folder
let nativeDir = Path.Combine(nugetRoot, "1.0.7", "runtimes", "win-x64", "native")
Environment.SetEnvironmentVariable("PATH", nativeDir + ";" + Environment.GetEnvironmentVariable("PATH"))

////////////////////////////////////////////////////////////////
let libraryPath =
    @"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library"

TextureEngine.loadTexture
    @"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\pieces\TexBlendNet\Library\Body and Feet\Color\0. Diamond Skin\_base.png"
