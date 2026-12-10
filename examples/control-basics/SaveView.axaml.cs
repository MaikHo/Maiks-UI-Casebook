using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class SaveView : UserControl
{
    public SaveView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new SaveViewModel();
    }
}
