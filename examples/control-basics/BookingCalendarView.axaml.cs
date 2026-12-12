using System;
using CultureInfo = System.Globalization.CultureInfo;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class BookingCalendarView : UserControl
{
    // casebook:begin configure-calendar
    public BookingCalendarView()
    {
        AvaloniaXamlLoader.Load(this);
        var calendar = this.FindControl<Calendar>("BookingCalendar")!;
        var summary = this.FindControl<TextBlock>("SelectionSummary")!;

        calendar.DisplayDate = new DateTime(2027, 6, 1);
        calendar.BlackoutDates.Add(new CalendarDateRange(new DateTime(2027, 6, 18)));

        ShowSelection(calendar, summary);
        calendar.SelectedDatesChanged += (_, _) => ShowSelection(calendar, summary);
    }
    // casebook:end configure-calendar

    // casebook:begin show-selection
    private static void ShowSelection(Calendar calendar, TextBlock summary)
    {
        var dates = calendar.SelectedDates;
        if (dates.Count == 0)
        {
            summary.Text = "No dates selected";
            return;
        }

        static string Format(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var first = Format(dates.Min());
        var last = Format(dates.Max());
        summary.Text = dates.Count == 1 ? first : $"{first} to {last}";
    }
    // casebook:end show-selection
}
