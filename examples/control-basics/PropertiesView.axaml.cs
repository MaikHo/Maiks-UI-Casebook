using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PropertiesView : UserControl
{
    public PropertiesView() => AvaloniaXamlLoader.Load(this);
}
