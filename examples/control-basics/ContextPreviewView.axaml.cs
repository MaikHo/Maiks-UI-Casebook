using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ContextPreviewView : UserControl
{
    private int _previewCount;

    public ContextPreviewView() => AvaloniaXamlLoader.Load(this);

    // casebook:begin context-preview-events
    private void OnContextOpening(object? sender, CancelEventArgs args) =>
        args.Cancel = this.FindControl<CheckBox>("OfferContext")?.IsChecked != true;

    private void OnPreview(object? sender, RoutedEventArgs args)
    {
        if (this.FindControl<TextBlock>("PreviewStatus") is { } status)
            status.Text = $"Preview opened: {++_previewCount}";
    }
    // casebook:end context-preview-events
}
