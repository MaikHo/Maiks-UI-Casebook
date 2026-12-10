using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewSwitchView : UserControl
{
    public PreviewSwitchView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new PreviewSwitchViewModel();
    }
}
