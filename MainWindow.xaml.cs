using System.Windows;
using System.Windows.Input;

namespace TexBlendNet;

public partial class MainWindow : Window {
  public MainWindow() => InitializeComponent();

  private void OnLoaded(object sender, RoutedEventArgs e) {
    trvLibrary.Items.Add(ctx.Root);
  }

  void AddSelectedLayer() => ctx.AddLayer(trvLibrary.SelectedItem.ToString());
  private void OnLibraryDoubleClick(object sender, MouseButtonEventArgs e) => AddSelectedLayer();
  private void OnLibraryKeyDown(object sender, KeyEventArgs e) {
    if (e.Key == Key.Enter) AddSelectedLayer();
  }
  private void OnLayerSelected(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => ctx.SelectLayerIndex = lstLayers.SelectedIndex;
}
