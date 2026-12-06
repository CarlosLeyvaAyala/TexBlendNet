using System.Runtime.InteropServices;

namespace TexBlend.UI.Helpers;


public static class WindowInteropHelper {
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_CAPTION_COLOR = 35;
    private const int DWMWA_TEXT_COLOR = 36;

    public static void ApplyPhotoshopThemeTitleBar(IntPtr hwnd) {
        if (hwnd == IntPtr.Zero) return;

        // 1. Enable Windows dark mode title bar
        int useDarkMode = 1;
        DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));

        // 2. Set caption background color to match Photoshop Dark Theme (#282828 or #333333)
        // Note: COLORREF uses 0x00BBGGRR format (Hex: #2b2b2b -> 0x002b2b2b)
        int captionColor = 0x002b2b2b;
        DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(int));

        // 3. Set title bar text/icon color to light grey (#f0f0f0 -> 0x00f0f0f0)
        int textColor = 0x00f0f0f0;
        DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref textColor, sizeof(int));
    }
}