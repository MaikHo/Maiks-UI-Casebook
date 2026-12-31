using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewToggleView : UserControl
{
    // casebook:begin wire-preview-toggle
    public PreviewToggleView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new PreviewToggleViewModel();
    }
    // casebook:end wire-preview-toggle
}
