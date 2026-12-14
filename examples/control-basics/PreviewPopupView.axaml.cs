using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewPopupView : UserControl
{
    public PreviewPopupView() => AvaloniaXamlLoader.Load(this);

    // casebook:begin preview-popup-actions
    private void OnOpenOptions(object? sender, RoutedEventArgs args) => SetPopupOpen(true);

    private void OnCloseOptions(object? sender, RoutedEventArgs args) => SetPopupOpen(false);

    private void SetPopupOpen(bool open)
    {
        if (this.FindControl<Popup>("PreviewOptionsPopup") is { } popup)
            popup.IsOpen = open;
    }
    // casebook:end preview-popup-actions
}
