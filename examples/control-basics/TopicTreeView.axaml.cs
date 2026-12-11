using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class TopicTreeView : UserControl
{
    // casebook:begin wire-tree
    public TopicTreeView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new TopicTreeViewModel();
    }
    // casebook:end wire-tree
}
