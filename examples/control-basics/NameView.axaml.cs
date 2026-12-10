using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class NameView : UserControl
{
    public NameView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new NameViewModel();
    }
}
