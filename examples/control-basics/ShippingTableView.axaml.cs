using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ShippingTableView : UserControl
{
    public ShippingTableView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ShippingTableViewModel();
    }
}
