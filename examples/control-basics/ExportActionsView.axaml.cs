using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ExportActionsView : UserControl
{
    // casebook:begin wire-export-actions
    public ExportActionsView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ExportActionsViewModel();
    }
    // casebook:end wire-export-actions
}
