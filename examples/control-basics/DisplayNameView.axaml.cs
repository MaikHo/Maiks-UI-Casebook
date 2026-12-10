using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class DisplayNameView : UserControl
{
    public DisplayNameView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new DisplayNameViewModel();
    }
}
