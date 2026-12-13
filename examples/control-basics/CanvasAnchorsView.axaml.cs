using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class CanvasAnchorsView : UserControl
{
    // casebook:begin load-view
    public CanvasAnchorsView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
