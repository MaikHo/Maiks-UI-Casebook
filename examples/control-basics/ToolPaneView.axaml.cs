using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ToolPaneView : UserControl
{
    // casebook:begin create-viewmodel
    public ToolPaneView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ToolPaneViewModel();
    }
    // casebook:end create-viewmodel
}
