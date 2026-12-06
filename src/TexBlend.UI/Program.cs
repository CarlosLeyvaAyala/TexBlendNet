using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using Photino.Blazor;
using TexBlend.UI.Helpers;
using TexBlend.UI.Services;

namespace TexBlend.UI;

public class Program {
    [STAThread]
    public static void Main(string[] args) {
        var appBuilder = PhotinoBlazorAppBuilder.CreateDefault(args);
        appBuilder.Services.AddLogging();
        appBuilder.Services.AddMudServices();

        var windowService = new WindowService();
        appBuilder.Services.AddSingleton(windowService);

        appBuilder.RootComponents.Add<App>("app");

        var app = appBuilder.Build();

        app.MainWindow
            .SetSize(1400, 800)
            .Center()
            .SetContextMenuEnabled(false)
            .SetDevToolsEnabled(false)
            .SetLogVerbosity(0)
            .SetIconFile("favicon.ico")
            .SetTitle("TexBlend.NET")
            .SetChromeless(true)
            .SetMaximized(true);

        // Apply custom title bar theme when window is ready
        app.MainWindow.RegisterWindowCreatedHandler((sender, _) => {
            var hwnd = app.MainWindow.WindowHandle;
            WindowInteropHelper.ApplyPhotoshopThemeTitleBar(hwnd);
        });

        AppDomain.CurrentDomain.UnhandledException += (sender, error) => {
            app.MainWindow.ShowMessage("Fatal exception", error.ExceptionObject.ToString());
        };

        windowService.Initialize(app.MainWindow);
        app.Run();
    }
}

