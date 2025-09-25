using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace TexBlendNet;

public partial class MainWindow : Window {
    private readonly BackgroundWorker backgroundWorker;
    public MainWindow() {
        InitializeComponent();
        backgroundWorker = (BackgroundWorker)FindResource("backgroundWorker");
    }

    private void OnLoaded(object sender, RoutedEventArgs e) {
        trvLibrary.Items.Add(ctx.Root);
    }

    void AddSelectedLayer() {
        ctx.AddLayer(trvLibrary.SelectedItem.ToString());
        lstLayers.SelectedIndex = 0;
    }

    private void OnLibraryDoubleClick(object sender, MouseButtonEventArgs e) => AddSelectedLayer();
    private void OnLibraryKeyDown(object sender, KeyEventArgs e) {
        if (e.Key == Key.Enter) AddSelectedLayer();
    }
    private void OnLayerSelected(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => ctx.SelectLayerIndex = lstLayers.SelectedIndex;

    private void OnCanGenerate(object sender, CanExecuteRoutedEventArgs e) =>
      e.CanExecute = ctx.LayersDisplay.Count >= 2 && !ctx.IsExporting;

    private void OnGenerate(object sender, ExecutedRoutedEventArgs e) {
        txtExporting.Text = "Exporting...";
        progressBar.Value = 0;
        ctx.IsExporting = true;
        backgroundWorker.RunWorkerAsync();
    }

    #region Background worker
    private void BgwDoWork(object sender, DoWorkEventArgs e) {
        var a = ctx.Blend(@"E:\Skyrim SE\MO2\mods\Diamond Tweaks Source\out\test.tga");
        var n = a.Length;

        for (var i = 0; i < n; i++) {
            a[i]();
            backgroundWorker.ReportProgress(ctx.ProgressAsInt(i, n));
        }
    }

    private void BgwProgressChanged(object sender, ProgressChangedEventArgs e) =>
      progressBar.Value = e.ProgressPercentage;

    private void BgwRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e) {
        ctx.IsExporting = false;
        //DMLib_WPF.Dialogs.MessageBox.Asterisk(this, "File was blended sucessfully", "Success");
        txtExporting.Text = "Done";
    }

    #endregion
}
