using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class InspectionDateView : UserControl
{
    // casebook:begin wire-date
    public InspectionDateView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new InspectionDateViewModel();
    }

    private void ClearDate(object? sender, RoutedEventArgs e)
    {
        if (DataContext is InspectionDateViewModel model)
            model.InspectionDate = null;
    }
    // casebook:end wire-date
}
