using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class TemplateView : UserControl
{
    public TemplateView() => AvaloniaXamlLoader.Load(this);
}
