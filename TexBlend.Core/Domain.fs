namespace TexBlend.Core

open System

type BlendMode =
    | Normal
    | Add
    | Multiply

type FileNode =
    { Name: string
      FullPath: string
      IsDirectory: bool
      Children: FileNode list
      Tooltip: string }

type TextureData =
    {
        Width: int
        Height: int
        /// Raw RGBA8888 byte array (4 bytes per pixel)
        Pixels: byte[]
    }

type LayerItem =
    { Id: Guid
      Name: string
      FilePath: string
      Texture: TextureData
      Opacity: float32 // 0.0f to 1.0f
      BlendMode: BlendMode
      IsVisible: bool }
