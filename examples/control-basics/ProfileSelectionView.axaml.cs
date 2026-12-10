using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ProfileSelectionView : UserControl
{
    public ProfileSelectionView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ProfileSelectionViewModel();
    }
}
