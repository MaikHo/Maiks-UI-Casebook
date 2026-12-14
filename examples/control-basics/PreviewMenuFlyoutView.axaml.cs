using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewMenuFlyoutView : UserControl
{
    public PreviewMenuFlyoutView() => AvaloniaXamlLoader.Load(this);

    // casebook:begin preview-menu-flyout-actions
    private void ShowCompactPreview(object? sender, RoutedEventArgs args) =>
        this.FindControl<TextBlock>("CurrentPreview")!.Text = "Compact preview";

    private void ShowDetailedPreview(object? sender, RoutedEventArgs args) =>
        this.FindControl<TextBlock>("CurrentPreview")!.Text = "Detailed preview";
    // casebook:end preview-menu-flyout-actions
}
