# Calendar: Pick a date range on a calendar

A booking form may need several consecutive days. `Calendar` shows a month with individual day cells, unlike the [DatePicker](https://maikho.github.io/Maiks-UI-Casebook/en/controls/date-picker/) example, which accepts one optional date.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Calendar**. June 2027 appears with no date selected. Click the 14th and then the 16th: the selection includes June 14, 15, and 16. The summary reads `2027-06-14 to 2027-06-16`. Clicking the unavailable 18th leaves the selection unchanged.

## How the files fit together <!-- casebook:example -->

`Program.cs` hosts `BookingCalendarView` in a tab. `BookingCalendarView.axaml` declares the calendar and its summary. `SingleRange` allows one continuous range. With `AllowTapRangeSelection`, click the start, then the end.

{{code path="BookingCalendarView.axaml" region="calendar-view"}}

The constructor in `BookingCalendarView.axaml.cs` loads the view, sets the initial month, and blocks an example date. `DisplayDate` determines which month is visible, not what is selected. `BlackoutDates` excludes days from the control's selection.

{{code path="BookingCalendarView.axaml.cs" region="configure-calendar"}}

`SelectedDates` contains every selected day, including both endpoints. On selection changes, `ShowSelection` uses that collection to update the visible summary. This example keeps the state in the view and needs no model or view model.

{{code path="BookingCalendarView.axaml.cs" region="show-selection"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Linux headless test clicks real day cells and checks the selected dates, summary, and unavailable day. It does not check native touch or screen readers. A production booking still needs a fresh availability check when saving; selecting dates here does not reserve anything.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: Calendar.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Calendar/Calendar.cs)
- [Avalonia 12.2.1: CalendarItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Calendar/CalendarItem.cs)
- [Official Calendar documentation](https://docs.avaloniaui.net/controls/input/date-and-time/calendar)
