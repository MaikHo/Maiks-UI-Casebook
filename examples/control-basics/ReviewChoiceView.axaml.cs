using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ReviewChoiceView : UserControl
{
    public ReviewChoiceView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ReviewChoiceViewModel();
    }
}
