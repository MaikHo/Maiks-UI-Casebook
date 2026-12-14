# NumericUpDown: enter a decimal or change it in steps

Use `NumericUpDown` for a precise number with visible buttons to raise and lower it. The increment controls how far a button moves the value. It does not impose a grid on typed values.

## Properties <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `Value` is a `decimal?`. An empty field can therefore produce `null`, while 0 is a number. `Increment` applies to the spinner. `Minimum` and `Maximum` define the input range. With `ClipValueToMinMax="True"`, parsable text outside that range is clamped to the nearest boundary. With clipping disabled, that edit does not replace the previous value. Keep domain checks where they belong, including for values loaded from a file or returned by a service.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and select **NumericUpDown**. The field begins at `2,00`. Replace it with `2,25` and press Enter. Click the upper spinner button to reach `2,75`, not `2,50`. Entering `6,00` clamps the value to `5,00`. Clearing the field leaves it unset rather than setting it to zero.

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

## Source <!-- casebook:sources -->

[Avalonia 12.2.1: NumericUpDown.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)
