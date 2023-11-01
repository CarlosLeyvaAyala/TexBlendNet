using System.Windows;
using System.Windows.Input;

namespace TexBlendNet;

public partial class MainWindow : Window {
  public MainWindow() => InitializeComponent();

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

  private void OnCanGenerate(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = ctx.LayersDisplay.Count >= 2;
  private void OnGenerate(object sender, ExecutedRoutedEventArgs e) {
    ctx.Blend(@"F:\Skyrim SE\MO2\mods\Diamond Tweaks Source\out\test.tga");
    DMLib_WPF.Dialogs.MessageBox.Asterisk(this, "File was blended correctly", "Success");
  }
}
