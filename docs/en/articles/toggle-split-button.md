# ToggleSplitButton: separate state from an additional action

A ToggleSplitButton combines a Boolean toggle with an arrow for additional options. The primary part turns a fictional preview on or off. The flyout changes the preview mode independently. No preview image is rendered or saved.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ToggleSplitButton**. It initially shows **Preview off · Standard · commands: 0**. Click **Preview**: The state becomes On and the primary command runs once. Open the arrow: The state does not change. Select **Detail mode**: The status reads **Preview on · Detail · commands: 1**. Click the primary part again: The preview becomes Off, while the mode remains Detail.

## API and event order <!-- casebook:type-and-api -->

| API | Meaning in 12.2.1 |
| --- | --- |
| `IsChecked` | `StyledProperty<bool>`, default false, TwoWay default |
| `IsCheckedChanged` | Routed bubbling event for a state change on an attached control |
| `Command` / `Click` | Primary action after toggling; if a Click handler marks the event Handled, the base implementation does not execute the command |
| `Flyout` | Secondary part opens content; an option may invoke its own command |
| `:checked` | Pseudoclass for the active state; same default style as SplitButton |

ToggleSplitButton derives from SplitButton. `OnClickPrimary` first changes `IsChecked` with `SetCurrentValue`, then calls the base implementation, which raises Click and invokes an executable command if the event was not handled. `Click.Handled` is **not a veto** against the state change that has already occurred. When a business action must be confirmed or rejected, do not equate the UI state with a committed save operation. Use the command's enabled state or an explicit confirmation workflow where appropriate. In the verified version, disabling the primary command affects both parts.

## How the files connect <!-- casebook:example -->

The ViewModel keeps the Boolean preview state and mode separate. The primary command observes the state already written by binding and counts executions. It does not toggle the property a second time. The additional command only selects Detail mode. The text is derived presentation state; no separate domain model is needed for this example.

{{code path="PreviewToggleViewModel.cs" region="preview-toggle-model"}}

The View creates the ViewModel; the actual object reaches the typed bindings as the DataContext. On startup, the View appears in its own tab.

{{code path="PreviewToggleView.axaml.cs" region="wire-preview-toggle"}}

The XAML explicitly binds `IsChecked` TwoWay. The primary action and the button in the flyout bind separate commands. The TextBlock displays the shared status.

{{code path="PreviewToggleView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The actual Fluent Headless example test with Avalonia 12.2.1 verifies state and event behavior:

| Action | Observation |
| --- | --- |
| Start | Off, Standard, no command |
| Click primary part | On, ViewModel true, `:checked`, IsCheckedChanged before Click; command observes true |
| Open arrow and select Detail mode | Preview stays On, Detail mode changes, primary command unchanged |
| Set ViewModel to false | Control Off, no Click or extra command |
| Mark Click as Handled and click primary | State and bound source On; no additional command execution |
| Another unhandled primary click | Off, command observes false |
| Disable primary command | Both parts effectively disabled |

The specific ToggleSplitButton and SplitButton source files are byte-identical in 12.2.1 and 12.2.2. Runtime checks cover only the existing 12.2.1 package baseline. No native, screen reader or cross-platform input verification or additional delivery dependency. Related: [SplitButton](https://maikho.github.io/Maiks-UI-Casebook/en/controls/split-button/) for a primary action without persistent toggle state; [ToggleButton](https://maikho.github.io/Maiks-UI-Casebook/en/controls/toggle-button/) without a distinct flyout.

## Sources <!-- casebook:sources -->

- [ToggleSplitButton 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitButton/ToggleSplitButton.cs#L18-L116)
- [SplitButton primary action 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitButton/SplitButton.cs#L405-L456)
- [ToggleSplitButton 12.2.2 comparison](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/SplitButton/ToggleSplitButton.cs)
- [SplitButton 12.2.2 comparison](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/SplitButton/SplitButton.cs)
