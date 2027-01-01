using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace DialogEdit;

public sealed partial class EditNameWindow : Window
{
    public EditNameWindow() => AvaloniaXamlLoader.Load(this);

    // casebook:begin dialog-buttons
    private void OnConfirm(object? sender, RoutedEventArgs args)
    {
        if (DataContext is EditNameModel draft && draft.Confirm() is { } accepted)
            Close(accepted);
    }

    private void OnCancel(object? sender, RoutedEventArgs args) => Close(null);
    // casebook:end dialog-buttons
}
