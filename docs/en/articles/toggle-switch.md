# ToggleSwitch: turning a setting on and off

Use a ToggleSwitch for a setting that should take effect immediately in the window. If a click should explicitly save or publish something, give that action its own Button.

## Type and states <!-- casebook:type-and-api -->

In Avalonia 12.2.1, ToggleSwitch derives from ToggleButton. Its inherited `IsChecked` property is a `bool?`. With `IsThreeState="False"`, the default click behaviour cycles between off and on. Enable the third state and the inherited click path cycles from off to on, then to indeterminate (`null`) and back to off. Include that state only if it means something in your application.

The `:checked`, `:unchecked`, and `:indeterminate` pseudo-classes expose those states to styles. `OnContent` and `OffContent` label the two positions; they do not supply the state. You do not need a new ControlTemplate to change the labels. The links below refer to the checked source revision; a custom theme can change the appearance.

## Expected result <!-- casebook:expected-result -->

Open the **ToggleSwitch** tab. Turn the preview on and off. The line underneath reports the current state in this window. The example saves neither a file nor a setting, and starts off again after a restart.

## Example: connect state to the display <!-- casebook:example -->

**ViewModel:** `PreviewEnabled` holds the state. When it changes, the ViewModel also notifies the view that `Status` has changed. A separate model is not needed for this single value.

{{code path="PreviewSwitchViewModel.cs"}}

**View code:** This is where the ViewModel is created and assigned to `DataContext`. XAML's `x:DataType` checks the bindings; it does not create an object.

{{code path="PreviewSwitchView.axaml.cs"}}

**View:** The two-way binding reads and writes `PreviewEnabled`. The text below reads only `Status`. Updating the switch label does not save a file.

{{code path="PreviewSwitchView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Common problems <!-- casebook:diagnosis -->

Does the switch snap back after clicking, or does only its appearance change? Check the actual `DataContext`, the setter, and the two-way binding. If the state is right but the text is stale, check whether the ViewModel also notifies the view about `Status`.

## Verification <!-- casebook:verification -->

The headless check covers the initial state, clicks in both directions, and ViewModel changes reaching the view. It does not cover native windows, drag gestures, alternative themes, or screen readers.

## Sources <!-- casebook:sources -->

- [ToggleSwitch.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToggleSwitch.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
