using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class MenuPreviewView : UserControl
{
    // casebook:begin wire-menu-preview
    public MenuPreviewView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new MenuPreviewViewModel();
    }
    // casebook:end wire-menu-preview
}
