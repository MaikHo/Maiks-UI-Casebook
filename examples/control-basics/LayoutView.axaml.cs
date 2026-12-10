using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class LayoutView : UserControl
{
    public LayoutView() => AvaloniaXamlLoader.Load(this);
}
