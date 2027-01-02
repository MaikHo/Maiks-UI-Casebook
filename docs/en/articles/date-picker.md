# DatePicker: choose an optional inspection date

An inspection date need not be known when the form opens. The DatePicker can start empty, and **Clear date** removes a selection. [CalendarDatePicker](https://maikho.github.io/Maiks-UI-Casebook/en/controls/calendar-date-picker/) offers an editable text field and a drop-down calendar instead.

## Properties and state <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `SelectedDate` is a `DateTimeOffset?` and its default binding mode is TwoWay. A value of `null` means no selection. When the popup opens without a selection, it starts at today's date; opening it does not set the bound value. The built-in `DatePicker.Clear()` also sets `null`. This example clears the ViewModel instead to show the opposite direction of the binding.

An inspection date represents a calendar day, not necessarily an instant. If the domain only needs year, month and day, make that conversion an explicit decision. Converting a date near midnight to UTC can move it to the previous day. The example does not persist dates.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **DatePicker**. Open the empty picker, change the day, and confirm. The chosen date appears. Select **Clear date** to return to an empty selection.

## Where each snippet belongs <!-- casebook:example -->

**ViewModel:** `InspectionDate` holds the optional form value. The example needs no separate domain model. `PropertyChanged` notifies the binding whenever the value changes.

{{code path="InspectionDateViewModel.cs" region="optional-date"}}

**View and DataContext:** The constructor creates the ViewModel and supplies it to the XAML as its `DataContext`. The handler clears the same property. `x:DataType` describes its type for compiled binding, not its runtime instance.

{{code path="InspectionDateView.axaml.cs" region="wire-date"}}

**XAML:** The picker binds `SelectedDate` with an explicit `Mode=TwoWay`. A confirmed selection updates the ViewModel; a value set by the ViewModel reappears in the picker.

{{code path="InspectionDateView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Equal instants are not the same calendar day <!-- casebook:calendar-date-identity -->

An imported inspection date **2026-12-14 00:00 +02:00** (A) and **2026-12-13 22:00 +00:00** (B) represent the same UTC instant. In .NET, `A == B` is therefore true, while `A.EqualsExact(B)` is false. The existing ViewModel already uses `EqualsExact` to distinguish the two representations. Avalonia still uses default equality at other boundaries. DatePicker refreshes the displayed date parts when it receives a `SelectedDate` change notification.

These six steps run against the actual bound example under Linux Fluent Headless 12.2.1, after the original reset. The counted event is `SelectedDateChanged`; the day comes from the actual `PART_DayTextBlock` TextBlock.

| Action | ViewModel | SelectedDate | Displayed day | Cumulative events |
| --- | --- | --- | --- | ---: |
| ViewModel = A | A | A | 14 | 1 |
| ViewModel = B | B | A | 14 | 1 |
| ViewModel = null | null | null | Placeholder | 2 |
| ViewModel = B | B | B | 13 | 3 |
| Picker.SetCurrentValue with A | B | A | 13 | 3 |
| Picker.SetCurrentValue with A + 1 day | 2026-12-15 +02:00 | 2026-12-15 +02:00 | 15 | 4 |

In the fifth step, the readable target value really changes, but without a change notification or refreshed display. This is not an intentional DatePicker time-zone conversion. Nor does it prove every binding path behaves the same way. The original `DatePicker.cs` and `EffectiveValue<T>` files are byte-identical in 12.2.1 and 12.2.2 for this comparison; the latter version was not executed here.

**Domain guidance:** If only a calendar day is stored, `DateOnly` is one possible unambiguous domain representation. Define the mapping to the picker explicitly and consistently, including the time-zone/offset policy. Check model, target value and displayed date separately when loading and confirming. Neither UTC equality nor an event alone confirms the desired calendar day. The intermediate null assignment here is a diagnostic step, not a general workaround: it produces additional events and a temporarily empty state.

[Test code in the existing headless project](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs), with “Date identity” output. No native input, general DST/time-zone rule, persistence or runtime verification under 12.2.2.

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless test checks an empty start, setting the date from the ViewModel, choosing and confirming a different day, and clearing the selection. It does not cover native windows, all date formats, or screen readers.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: DatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePicker.cs)
- [Avalonia 12.2.1: DatePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePickerPresenter.cs)

- [Avalonia 12.2.1: `EffectiveValue<T>`](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.2: `EffectiveValue<T>`](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.2: DatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/DatePicker.cs)
- [.NET 10.0.15: DateTimeOffset.Equals and EqualsExact](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.Private.CoreLib/src/System/DateTimeOffset.cs)
