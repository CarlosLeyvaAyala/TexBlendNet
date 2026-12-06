using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;
using Photino.Blazor;
using TexBlend.Core;
using TexBlend.UI.Components;

namespace TexBlend.UI;

public class Program {
    [STAThread]
    public static void Main(string[] args) {
        var builder = PhotinoBlazorAppBuilder.CreateDefault(args);

        builder.Services.AddMudServices();
        builder.Services.AddLogging();
        // Register your application state or F# bridge services here
        // builder.Services.AddSingleton<TextureWorkspaceService>();

        builder.RootComponents.Add<Routes>("#app");

        var app = builder.Build();

        // Configure the native desktop window properties
        app.MainWindow
            .SetTitle("TexBlend.NET")
            .SetSize(1400, 900)
            .Center();

        AppDomain.CurrentDomain.UnhandledException += (sender, error) => {
            // Catch desktop unhandled errors gracefully
            System.Diagnostics.Debug.WriteLine(error.ExceptionObject.ToString());
        };

        app.Run();
    }
}