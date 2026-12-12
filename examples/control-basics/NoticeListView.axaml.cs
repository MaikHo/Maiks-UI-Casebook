using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class NoticeListView : UserControl
{
    // casebook:begin view-context
    public NoticeListView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new NoticeListViewModel();
    }
    // casebook:end view-context
}
