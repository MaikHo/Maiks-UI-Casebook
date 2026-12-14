using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class RowActionView : UserControl
{
    public RowActionView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new RowActionViewModel();
    }
}
