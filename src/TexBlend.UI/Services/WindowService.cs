using Photino.NET;
using System;
using System.Runtime.InteropServices;

namespace TexBlend.UI.Services;

public class WindowService {
    private PhotinoWindow? _window;
    private bool _isMaximized = false;

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    private const int SW_MINIMIZE = 6;
    private const int SW_MAXIMIZE = 3;
    private const int SW_RESTORE = 9;

    public void Initialize(PhotinoWindow window) {
        _window = window;
    }

    public void Minimize() {
        if (_window != null) {
            ShowWindow(_window.WindowHandle, SW_MINIMIZE);
        }
    }

    public void ToggleMaximize() {
        if (_window == null) return;

        if (_isMaximized) {
            ShowWindow(_window.WindowHandle, SW_RESTORE);
            _isMaximized = false;
        }
        else {
            ShowWindow(_window.WindowHandle, SW_MAXIMIZE);
            _isMaximized = true;
        }
    }

    public void Close() {
        _window?.Close();
    }
}