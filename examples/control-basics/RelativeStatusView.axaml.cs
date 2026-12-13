using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class RelativeStatusView : UserControl
{
    // casebook:begin load-view
    public RelativeStatusView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
