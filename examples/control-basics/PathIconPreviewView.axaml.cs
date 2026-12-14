using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PathIconPreviewView : UserControl
{
    public PathIconPreviewView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
