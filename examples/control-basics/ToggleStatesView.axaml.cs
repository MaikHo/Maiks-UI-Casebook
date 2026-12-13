using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ToggleStatesView : UserControl
{
    // casebook:begin load-view
    public ToggleStatesView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
