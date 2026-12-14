using System.Globalization;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class NumericDoseView : UserControl
{
    public NumericDoseView()
    {
        AvaloniaXamlLoader.Load(this);
        this.FindControl<NumericUpDown>("QuantityInput")!.NumberFormat =
            CultureInfo.GetCultureInfo("de-DE").NumberFormat;
        DataContext = new NumericDoseViewModel();
    }
}
