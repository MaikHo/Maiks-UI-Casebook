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

## Editing and applying are separate steps <!-- casebook:state-trace -->

In this example, Enter commits the text in the numeric field. The resulting `Value` reaches `Draft` through the TwoWay binding. Only running `ApplyCommand` changes `Applied`. Read the table from top to bottom:

| Action | `Draft` | `Applied` | Can apply? |
| --- | ---: | ---: | --- |
| Open the example | 40 | 40 | Yes |
| Enter 65 and press Enter | 65 | 40 | Yes |
| Click Apply | 65 | 65 | Yes |
| Set the value to 95 | 95 | 65 | No, outside the application range |
| Clear the draft | `null` | 65 | No, value missing |
| Set the value to 10 | 10 | 65 | Yes, the lower bound is allowed |
| Click Apply | 10 | 10 | Yes |

If `Draft` updates but Apply stays disabled, first check `ApplyCommand.CanExecute` and the `CanExecuteChanged` notification. If only the displayed text is stale, check the notification for `AppliedText`. See [Button: when the command does not run](https://maikho.github.io/Maiks-UI-Casebook/en/controls/button/#command-checks).

## Invalid input text does not mean an invalid Value <!-- casebook:raw-text-draft -->

The view model's application rule only examines the parsed number. A `NumericUpDown` also has its own editing text. During real typing in Avalonia 12.2.1 a valid value can reach the view model before Enter. A failed parse retains the last valid number. The inner spinner may be disabled while the external Apply command remains executable.

| Action in the existing tab | Visible input text | `Draft` | `Applied` | Apply enabled? |
| --- | --- | ---: | ---: | --- |
| Confirm 10 | 10 | 10 | 10 | Yes |
| Type 72 without Enter | 72 | 72 | 10 | Yes |
| Select all and type “not a number” | not a number | 72 | 10 | Yes |
| Enter (parse fails) | not a number | 72 | 10 | Yes |
| Actually click Apply | 72 | 72 | 72 | Yes |

Losing focus calls `CommitInput(true)` in the pinned [implementation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs#L453-L459). Forced text synchronization formats the existing value back into the editor; see [SyncTextAndValueProperties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs#L1089-L1150). The button applies the last parsable draft here, **not** the invalid text. This is the observed teaching-demo behavior, not a suitable confirmation guarantee for machine control.

If a product must validate the user's latest visible input, keep a separate raw string draft in the view model instead (for example, a TwoWay-bound TextBox). Parse with an explicitly chosen culture and range rule at the application commit; invalid text must leave the confirmed value unchanged. Both `CanExecute` and the commit must enforce the same rule. Do not rely solely on `NumericUpDown.Value` or focus-loss and click ordering for this guarantee. That stricter design is a recommendation, not an implementation or tested property of this sample.

## Origin and verification <!-- casebook:verification -->

Original MIT sample code, no copied assets and no new packages. Project: Avalonia 12.2.1 and .NET 10. The headless test exercises typed input with Enter, the Value property and the real Apply button. It also checks an empty draft and an invalid direct command invocation. The additional real keyboard/pointer probe reproduces all five table states in Fluent Headless 12.2.1. Decimal separators, other themes/versions and native windows were not tested in this probe.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: NumericUpDown and nullable Value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)
- [Avalonia 12.2.1: Button combines IsEnabled and CanExecute](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L203-L206). The test checks `IsEffectivelyEnabled`, not just the local `IsEnabled` value.
- [Avalonia: Enter commits the input text](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs#L494-L503)
