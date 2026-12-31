# CalendarDatePicker: typed text and the committed calendar date

A maintenance form often needs an optional calendar day: the operator can type it or open a calendar to choose it. Unlike [DatePicker](https://maikho.github.io/Maiks-UI-Casebook/en/controls/date-picker/), whose value is a nullable `DateTimeOffset`, CalendarDatePicker exposes `SelectedDate` as `DateTime?`. [Calendar](https://maikho.github.io/Maiks-UI-Casebook/en/controls/calendar/) can select a range instead.

## Properties and events <!-- casebook:type-and-api -->

| API | Meaning |
| --- | --- |
| `SelectedDate` | Committed optional date; its default binding mode is TwoWay. |
| `Text` | Editable text representation, not a second authoritative business date. |
| `SelectedDateFormat`, `CustomDateFormatString` | Display and typed parsing format; the current culture/calendar still matters. |
| `DisplayDate`, `IsDropDownOpen` | Shown month and popup state, not the selected date. |
| `DateValidationError` | Rejected parse or selection; setting `ThrowException=false` does not accept an invalid date. |
| `SelectedDateChanged` | Selection change, not a notification for every edit or every confirmation. |

The custom format in this example is `yyyy-MM-dd`; it is not a UTC conversion or a guarantee of Gregorian parsing for every culture.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **CalendarDatePicker**. Type `2027-06-16` and press Enter. The field represents the confirmed date. Replace it with `2027-02-30` and press Enter: the last entry is rejected, the previous date remains selected, and the message explains the rejected attempt. Select **Clear date** to clear both the committed date and the displayed draft.

## How the files fit together <!-- casebook:example -->

**ViewModel:** the optional date is created as null; it is the only application value stored in this example. There is no artificial domain model.

{{code path="CalendarInputViewModel.cs" region="date-value"}}

**View:** the constructor supplies the actual ViewModel instance as DataContext. The error message reports the last rejected attempt and is cleared by an actual date change or the clear action; re-entering the same selected date need not raise a change event. The clear action additionally clears the editable text via public properties, including when the selected date was already null.

{{code path="CalendarInputView.axaml.cs" region="connect-date"}}

**XAML:** TwoWay binding connects the confirmed date, not every keystroke. The error event goes to the view's small status message. The sample host in Program.cs instantiates this view in its CalendarDatePicker tab.

{{code path="CalendarInputView.axaml"}}

[Complete example project](../../../examples/control-basics/README.md)

## Diagnostic behavior <!-- casebook:verification -->

The Linux Fluent Headless test uses actual keyboard text input and Enter with the existing pinned Avalonia 12.2.1 packages.

| State or action | Observed result |
| --- | --- |
| Start | Model and selected date are null. |
| Model sets June 14 | Text displays 2027-06-14. |
| Type June 16, before Enter | Editor displays the new draft; model remains June 14. |
| Enter | June 16 reaches the model. |
| Enter impossible February 30 | Error message; June 16 retained, displayed text restored. |
| Enter different valid June 17 | Model changes; previous message clears. |
| Clear | Selection and message cleared. |
| Invalid date with no selection | Model stays null, but the inner text field still displays the invalid draft in this tested sequence. |
| Clear again | Invalid text and message cleared despite the model already being null. |

A non-null model value therefore does not prove that the user has accepted their most recent text edit. Production saving must define how pending text and rejected attempts are handled; the sample deliberately does not save or reserve anything. Headless checks do not prove native popups, all cultures, screen reader behavior, or date-range constraints.

### Theme and version boundary

The CalendarDatePicker implementation directory is unchanged between the pinned 12.2.1 and 12.2.2 tags. The **Fluent2** 12.2.2 template changes its padding resource to 4,5,4,6 and sets the nested TextBox MinHeight to zero. This is a source comparison, not a Fluent2 layout measurement; the sample uses the existing **Fluent** 12.2.1 theme. Do not copy upstream source files: some have MS-PL headers even though the package declares MIT. The original source-only example adds no package or asset.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: CalendarDatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CalendarDatePicker/CalendarDatePicker.cs)
- [Avalonia 12.2.1: properties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CalendarDatePicker/CalendarDatePicker.Properties.cs)
- [Avalonia 12.2.1: validation event arguments](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CalendarDatePicker/CalendarDatePickerDateValidationErrorEventArgs.cs)
- [Avalonia 12.2.1: Fluent2 template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent2/Controls/CalendarDatePicker.axaml) · [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent2/Controls/CalendarDatePicker.axaml)
- [Avalonia 12.2.1: licensing notices](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/NOTICE.md)
