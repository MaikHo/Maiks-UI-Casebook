using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewTipView : UserControl
{
    public PreviewTipView() => AvaloniaXamlLoader.Load(this);

    // casebook:begin preview-tip-action
    private void OnPreview(object? sender, RoutedEventArgs args)
    {
        if (this.FindControl<TextBlock>("PreviewResult") is { } result)
            result.Text = "Temporary text preview opened";
    }
    // casebook:end preview-tip-action
}
