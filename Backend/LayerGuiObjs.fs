namespace Backend.Layers

open DMLib_WPF
open DMLib.IO.Path

type CanvasLayer(filename: string, zindex) =
    inherit WPFBindable()
    let mutable zIdx: int = zindex
    let mutable alpha = 100.0

    member _.FileName = filename

    member t.ZIndex
        with get () = zIdx
        and set v =
            zIdx <- v
            nameof t.ZIndex |> t.OnPropertyChanged

    /// Range: [0.0 .. 1.0]
    member _.Opacity = alpha / 100.0

    /// Range: [0 .. 100]
    member t.Alpha
        with get () = alpha
        and set v =
            alpha <- v

            [ nameof t.Opacity; nameof t.Alpha ]
            |> t.OnPropertyChanged

type SortableLayer(filename) =
    inherit WPFBindable()
    member _.Display = getFileNameWithoutExtension filename
    override t.ToString() = t.Display
