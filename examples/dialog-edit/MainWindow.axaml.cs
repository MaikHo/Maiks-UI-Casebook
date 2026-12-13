using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace DialogEdit;

public sealed partial class MainWindow : Window
{
    public MainWindowModel Model { get; } = new();

    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = Model;
    }

    private async void OnEdit(object? sender, RoutedEventArgs args) => await EditNameAsync();

    // casebook:begin dialog-invocation
    public async Task EditNameAsync()
    {
        if (OwnedWindows.Count != 0) return;
        var dialog = new EditNameWindow
        {
            DataContext = new EditNameModel(Model.ConfirmedName)
        };
        var accepted = await dialog.ShowDialog<DisplayProfile?>(this);
        Model.Apply(accepted);
    }
    // casebook:end dialog-invocation
}
