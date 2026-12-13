using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class DockLayoutView : UserControl
{
    // casebook:begin load-view
    public DockLayoutView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
