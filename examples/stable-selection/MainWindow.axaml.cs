using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace StableSelection;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new SelectionViewModel();
    }

    private void ReloadWithBoth(object? sender, RoutedEventArgs args) =>
        ((SelectionViewModel)DataContext!).Reload(includeExport: true);

    private void ReloadWithoutExport(object? sender, RoutedEventArgs args) =>
        ((SelectionViewModel)DataContext!).Reload(includeExport: false);
}
