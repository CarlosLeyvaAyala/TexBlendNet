[<AutoOpen>]
module Backend.Magick

open ImageMagick

type MagickImage with
    member bg.Blend alpha (fg: MagickImage) =
        fg.Evaluate(Channels.Alpha, EvaluateOperator.Divide, 1.0 / alpha)

        if fg.Width <> bg.Width || fg.Height <> fg.Height then
            fg.Resize(bg.Width, bg.Height)

        bg.Composite(fg, CompositeOperator.Over)
