using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class SectionStripView : UserControl
{
    // casebook:begin strip-context
    public SectionStripView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new SectionStripViewModel();
    }
    // casebook:end strip-context
}
