using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewFlyoutView : UserControl
{
    public PreviewFlyoutView() => AvaloniaXamlLoader.Load(this);
}
