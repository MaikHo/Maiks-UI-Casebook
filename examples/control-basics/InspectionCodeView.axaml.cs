using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class InspectionCodeView : UserControl
{
    // casebook:begin wire-code
    public InspectionCodeView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new InspectionCodeViewModel();
    }

    private void ApplyCode(object? sender, RoutedEventArgs e)
    {
        if (DataContext is InspectionCodeViewModel model)
            model.Apply();
    }
    // casebook:end wire-code
}
