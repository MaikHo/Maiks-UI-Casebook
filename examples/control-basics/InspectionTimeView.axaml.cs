using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class InspectionTimeView : UserControl
{
    // casebook:begin wire-time
    public InspectionTimeView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new InspectionTimeViewModel();
    }

    private void ClearTime(object? sender, RoutedEventArgs e)
    {
        if (DataContext is InspectionTimeViewModel model)
            model.InspectionTime = null;
    }
    // casebook:end wire-time
}
