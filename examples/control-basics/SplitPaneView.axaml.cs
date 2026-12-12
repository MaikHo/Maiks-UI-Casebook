using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class SplitPaneView : UserControl
{
    public SplitPaneView() => AvaloniaXamlLoader.Load(this);
}
