using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class TextWidthView : UserControl
{
    // casebook:begin load-view
    public TextWidthView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
