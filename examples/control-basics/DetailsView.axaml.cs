using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class DetailsView : UserControl
{
    // casebook:begin create-viewmodel
    public DetailsView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new DetailsViewModel();
    }
    // casebook:end create-viewmodel
}
