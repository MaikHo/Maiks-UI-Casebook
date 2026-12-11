using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class TopicSearchView : UserControl
{
    // casebook:begin wire-search
    public TopicSearchView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new TopicSearchViewModel();
    }
    // casebook:end wire-search
}
