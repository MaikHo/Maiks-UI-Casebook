using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class RadioChoiceView : UserControl
{
    public RadioChoiceView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new RadioChoiceViewModel();
    }
}
