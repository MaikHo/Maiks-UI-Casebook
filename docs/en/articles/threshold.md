# Edit a threshold and apply it explicitly

Changing an input should not immediately change the threshold in use. In the Threshold tab, the view model validates a draft before the button applies it. The percentage is fictional: the sample writes no file and controls no device.

## Expected result <!-- casebook:expected-result -->

The tab starts at 40%. Type 65 and press Enter to confirm the input. The Applied line stays at 40% until you click Apply. At 95%, the applied value stays at 65%, the hint explains the allowed range and the button is disabled. An empty draft is also rejected. The application allows 10% to 90%, inclusive.

## Where the state lives <!-- casebook:state -->

`Draft` is the editable draft. It can be empty, so its type is `decimal?`. `Applied` is the confirmed value. The input allows editing across 0 to 100; the narrower application rule belongs in the view model. The setter notifies the view when the hint and command availability change. The command also checks the rule when invoked without the button.

## Example: Connect XAML, view and view model <!-- casebook:example -->

**View model:** The draft, confirmed value and command are kept together. Only `Apply` changes `Applied`.

{{code path="ThresholdViewModel.cs"}}

**View code:** The constructor creates the object and sets the `DataContext`. In XAML, `x:DataType` declares the expected type; it does not create the object.

{{code path="ThresholdView.axaml.cs"}}

**XAML:** `Value` and `Draft` are linked with TwoWay binding. The display reads `Hint` and `AppliedText`. The button binds to `ApplyCommand`; it does not need a Click handler.

{{code path="ThresholdView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Origin and verification <!-- casebook:verification -->

Original MIT sample code, no copied assets and no new packages. Project: Avalonia 12.2.1 and .NET 10. The headless test exercises typed input with Enter, the Value property and the real Apply button. It also checks an empty draft and an invalid direct command invocation. Decimal separator parsing and a native window were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: NumericUpDown and nullable Value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)
- [Avalonia 12.2.1: Button combines IsEnabled and CanExecute](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L203-L206). The test checks `IsEffectivelyEnabled`, not just the local `IsEnabled` value.
