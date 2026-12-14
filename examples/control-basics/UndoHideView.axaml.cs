using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class UndoHideView : UserControl
{
    public UndoHideView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new UndoHideViewModel();
    }
}
