using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ScrollAreaView : UserControl
{
    // casebook:begin jump-to-edge
    private readonly ScrollViewer scroller;

    public ScrollAreaView()
    {
        AvaloniaXamlLoader.Load(this);
        scroller = this.FindControl<ScrollViewer>("NotesScroller")!;
    }

    private void OnGoToEnd(object? sender, RoutedEventArgs e)
    {
        var bottom = System.Math.Max(0, scroller.Extent.Height - scroller.Viewport.Height);
        scroller.Offset = new Vector(scroller.Offset.X, bottom);
    }

    private void OnGoToStart(object? sender, RoutedEventArgs e) =>
        scroller.Offset = new Vector(scroller.Offset.X, 0);
    // casebook:end jump-to-edge
}
