using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class WrapCardsView : UserControl
{
    // casebook:begin load-view
    public WrapCardsView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
