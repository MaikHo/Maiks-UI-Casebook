using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class SliderPreviewView : UserControl
{
    public SliderPreviewView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new SliderPreviewViewModel();
    }
}
