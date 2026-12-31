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

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless test checks an empty start, setting the date from the ViewModel, choosing and confirming a different day, and clearing the selection. It does not cover native windows, all date formats, or screen readers.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: DatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePicker.cs)
- [Avalonia 12.2.1: DatePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePickerPresenter.cs)
