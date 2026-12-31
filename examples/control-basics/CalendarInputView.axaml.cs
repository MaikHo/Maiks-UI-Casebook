using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class CalendarInputView : UserControl
{
    // casebook:begin connect-date
    public CalendarInputView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new CalendarInputViewModel();
    }

    private void ClearDate(object? sender, RoutedEventArgs e)
    {
        if (DataContext is CalendarInputViewModel model)
            model.MaintenanceDate = null;
        // Clear an uncommitted draft even when the selected date is already null.
        var picker = this.FindControl<CalendarDatePicker>("CalendarInput")!;
        picker.SetCurrentValue(CalendarDatePicker.TextProperty, null);
        picker.SetCurrentValue(CalendarDatePicker.TextProperty, string.Empty);
        ClearDateError(null, null);
    }

    private void ShowDateError(object? sender, CalendarDatePickerDateValidationErrorEventArgs e)
    {
        e.ThrowException = false;
        this.FindControl<TextBlock>("DateError")!.Text =
            "Last entry rejected; committed date unchanged.";
    }

    private void ClearDateError(object? sender, SelectionChangedEventArgs? e)
        => this.FindControl<TextBlock>("DateError")!.Text = string.Empty;
    // casebook:end connect-date
}
