# TimePicker: choose an optional inspection time

An inspection can have a planned time of day without a fixed date. The time starts empty and remains optional.

## Properties and state <!-- casebook:type-and-api -->

With Avalonia 12.2.1, `SelectedTime` is a nullable `TimeSpan` and binds TwoWay by default. Here a non-null value represents a time of day, not an elapsed duration, a date, or a time zone. `null` means no selection; `00:00` is midnight. The popup uses the local clock as its starting point when nothing is selected. Opening it does not set the bound value.

`ClockIdentifier="24HourClock"` selects 24-hour display; use `12HourClock` for the alternative. `MinuteIncrement="15"` steps the minute selector in quarter hours. Do not rely on that setting to validate data set elsewhere. If quarter hours are a business rule, validate them separately before saving. This example does not save.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **TimePicker**. Open the empty picker, change the time and confirm. Reopen it, change a minute, and press Escape: the prior time remains. **Clear time** returns to the empty state.

## Where the snippets go <!-- casebook:example -->

**ViewModel:** `InspectionTime` holds the optional form value. The example does not need a separate domain model. `PropertyChanged` tells the view about changes from the ViewModel.

{{code path="InspectionTimeViewModel.cs" region="optional-time"}}

**View and DataContext:** The view creates the ViewModel. The reset button changes the same property to `null`; it does not overwrite the control's binding.

{{code path="InspectionTimeView.axaml.cs" region="wire-time"}}

**XAML:** TwoWay binding carries the confirmed value to the ViewModel and reflects later changes back in the picker.

{{code path="InspectionTimeView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Imported time and confirmation <!-- casebook:imported-time -->

An imported form value may have greater precision than the picker. `MinuteIncrement` and `UseSeconds` do not immediately alter the already bound `TimeSpan?`. When the popup opens, the presenter receives that value as a starting point; its selectors have their own increments and layout state. On confirmation, it constructs a new `TimeSpan` from hours, minutes and optional seconds, without fractions. The new value is passed through `SetCurrentValue`, preserving the TwoWay binding.

The following probe starts after resetting the existing 24-hour example with `MinuteIncrement=15` and `UseSeconds=false`, using the actual view and bound ViewModel:

| Action | ViewModel value |
| --- | --- |
| Import `09:08:42.500` | `09:08:42.500` |
| Open, minute selector reports `0` | `09:08:42.500` |
| Escape without confirmation | `09:08:42.500` |
| Reopen and confirm without further input | `09:00:00` |
| `UseSeconds=true`, import `09:15:42.500`, open and confirm | `09:15:42` |

The grid value `0` is what this specific headless sequence observed, not a general rounding rule or a guarantee of the selector's visual position. The original `DateTimePickerPanel` code distinguishes the calculated value from its index and updates the scroll position. When precision is a business requirement, preserve the imported value separately and treat the picker as a draft. Apply it only after explicit business confirmation, checking seconds and fractions as well. The example still does not save files or implement import; the probe assigns the imported form value directly in the ViewModel.

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless check covers the initial empty value, a model update, popup confirmation, Escape without applying the change, and reset. It does not cover a native window, every culture or a screen reader.


Additional actual Linux Fluent headless 12.2.1 [test](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs): five import/confirmation states as above. Three original files are byte-identical across the two versions; no 12.2.2 runtime, native, pixel, culture or business save verification. No new delivered dependency.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: TimePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/TimePicker.cs)
- [Avalonia 12.2.1: TimePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/TimePickerPresenter.cs)

- [Avalonia 12.2.1: DateTimePickerPanel.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DateTimePickerPanel.cs)
- [Avalonia 12.2.2: TimePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/TimePicker.cs)
- [Avalonia 12.2.2: TimePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/TimePickerPresenter.cs)
- [Avalonia 12.2.2: DateTimePickerPanel.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/DateTimePickerPanel.cs)
