# NumericUpDown: enter a decimal or change it in steps

Use `NumericUpDown` for a precise number with visible buttons to raise and lower it. The increment controls how far a button moves the value. It does not impose a grid on typed values.

## Properties <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `Value` is a `decimal?`. An empty field can therefore produce `null`, while 0 is a number. `Increment` applies to the spinner. `Minimum` and `Maximum` define the input range. With `ClipValueToMinMax="True"`, parsable text outside that range is clamped to the nearest boundary. With clipping disabled, that edit does not replace the previous value. Keep domain checks where they belong, including for values loaded from a file or returned by a service.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and select **NumericUpDown**. The field begins at `2,00`. Replace it with `2,25` and press Enter. Click the upper spinner button to reach `2,75`, not `2,50`. Entering `6,00` clamps the value to `5,00`. Clearing the field leaves it unset rather than setting it to zero.

## Display precision is not domain rounding <!-- casebook:display-precision -->

The existing example uses `FormatString="F2"` and fixed German number formatting. If the ViewModel imports the decimal 2.346, the field displays 2,35 while the value remains 2.346. The Avalonia 12.2.1 and 12.2.2 source compares the input text with the current formatted value: if the text matches exactly, ConvertTextToValue returns the existing Value instead of parsing the rounded text again. A different valid spelling may produce a new value.

| Operation in the existing example | Field text | Value and ViewModel |
| --- | --- | --- |
| Model sets 2.346 with F2 | 2,35 | 2.346 |
| Enter without changing the displayed text | 2,35 | 2.346 |
| Change text to 2,350 | 2,350 while editing | 2.350 |
| Model resets to 2.346; format becomes F1 | 2,3 | 2.346 |
| Increase spinner (+0.5) | 2,8 | 2.846 |

If a dosage permits only two decimal places, express the selected rounding or rejection policy in the domain model or the confirming command. Display formatting is not a validation rule, and increment is not quantization. The five states exercise the existing TwoWay binding; no general claim about cultures, arbitrary TextConverter implementations or financial rounding.

## Read the files in order <!-- casebook:example -->

**ViewModel:** It holds the optional preview value. The sample needs no separate model and does not save anything.

{{code path="NumericDoseViewModel.cs"}}

**View code:** It assigns the ViewModel to the `DataContext`. The sample fixes German number formatting so the decimal separator is predictable across test machines. An application can instead use the user's settings.

{{code path="NumericDoseView.axaml.cs"}}

**XAML:** `Value` is bound in both directions. `FormatString="F2"` displays two decimal places; the separator follows `NumberFormat`. `x:DataType` does not instantiate the ViewModel.

{{code path="NumericDoseView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Headless probe checks a typed value between steps, a spinner click, both clipping settings, clearing the field and updates from the ViewModel. It does not cover native rendering, keyboard navigation, touch or screen readers. Original MIT example with no new packages or assets.

Five additional real Linux Headless states exercise the bound 12.2.1 example with model input, Enter in the field, altered spelling, format change and a genuine spinner click. The original file is byte-identical in 12.2.1/12.2.2; 12.2.2 was not run. [Test code](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs).

## Source <!-- casebook:sources -->

[Avalonia 12.2.1: NumericUpDown.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)

[Avalonia 12.2.2: NumericUpDown.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)
