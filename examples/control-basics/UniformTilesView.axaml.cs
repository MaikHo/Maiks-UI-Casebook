using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class UniformTilesView : UserControl
{
    // casebook:begin load-view
    public UniformTilesView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
