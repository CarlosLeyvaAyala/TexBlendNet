using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace TexBlendNet;

public partial class MainWindow : Window {
  public MainWindow() => InitializeComponent();

  private void OnLoaded(object sender, RoutedEventArgs e) {
    trvLibrary.Items.Add(ctx.Root);
  }

  private void OnLibraryDoubleClick(object sender, MouseButtonEventArgs e) {
    Debug.WriteLine(trvLibrary.SelectedItem.ToString());
  }
}
