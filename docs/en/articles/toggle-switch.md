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

## Check logical state and knob position separately <!-- casebook:reentrant-ischecked -->

A switch may be logically off while its moving knob still appears on. Distinguish:

- the ViewModel's `PreviewEnabled` value and the bound `IsChecked`,
- the pseudo-class that selects styles,
- the knob position in the template and any transition still in progress.

In [Avalonia 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToggleSwitch.cs#L28-L46), the `IsChecked` class handler passes the new value of **that change notification** to the knob-position update. An `IsCheckedChanged` handler can change `IsChecked` again during this processing (reentrancy). The [ToggleButton](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ToggleButton.cs#L130-L148) sets pseudo-classes and raises the routed event. For example, a handler may reject the change and revert the value to off before the original notification finishes. The outer class handler in 12.2.1 may still update the knob position using its original on value.

[Starting with 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ToggleSwitch.cs#L28-L46), the class handler instead reads the **current** `IsChecked` value at that point. The [upstream regression checks for #22839](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/ToggleSwitchTests.cs#L12-L72) cover ordinary changes, reverting in either direction and reverting a click with `SetCurrentValue`. They check the moving template part's `Canvas.Left` separately from logical state. This is a specific framework correction, not necessarily a ViewModel bug or a promise for every custom theme.

For a setting that requires explicit confirmation (for example a machine operation), continue to use an explicit button with separate draft and confirmed state. Do not use a recursively reverting UI event handler as the domain validation. If direct two-way binding is appropriate, check the state and notification independently of its appearance. When diagnosing layout, let the transition finish or disable it in the test. The [12.2.1 Fluent template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/ToggleSwitch.xaml) uses a `Canvas.Left` transition; knob geometry belongs to the view, not the ViewModel. The existing preview example is unchanged and does not contain a reverting event handler.

**Actual diagnosis on 12.2.1:** From the repository root run `dotnet run --project tests/control-basics-headless --configuration Release -- --toggle-switch-reentrancy`. This option creates a separate unbound Fluent ToggleSwitch with its transition disabled, sets on, and a conditional handler reverts it to off. On Linux with .NET SDK 10.0.404 we observed `State=False; Unchecked=True; Left=20; Travel=20`. The knob is therefore in the on position although the value and pseudo-class indicate off. This diagnostic does not claim matching rendered pixels for every theme; its assertion is the logical reversion, while geometry is deliberately reported as an observation. Not a production event-handler pattern.

## Verification <!-- casebook:verification -->

The Avalonia 12.2.1 headless check covers the initial state, clicks in both directions, and ViewModel changes reaching the view. With the knob transition disabled in the test, it also checks the pseudo-class and actual `Canvas.Left` position of the Fluent template part for all five steps (off 0, on width of `PART_SwitchKnob`). The Casebook has not independently executed the new 12.2.2 regression checks. It does not cover native windows, animation duration, drag gestures, alternative themes, or screen readers.

## Sources <!-- casebook:sources -->

- [ToggleSwitch.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToggleSwitch.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
