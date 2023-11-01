namespace Backend.Commands

open System.Windows.Input
open DMLib_WPF.Commands

[<Sealed>]
type AppCmds private () =
    static let create = createCmd<AppCmds>
    static let basic = basicCmd create

    static member val Generate =
        { name = "Generate"
          text = "Generates blended file"
          gestures =
            [ { keyDisplay = "F9"
                key = Key.F9
                modifiers = ModifierKeys.None }
              { keyDisplay = "Ctrl+B"
                key = Key.B
                modifiers = ModifierKeys.Control } ] }
        |> create
//static member val FileJsonExport = basic "FileJsonExport" "Exports file to json"
