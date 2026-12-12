# RepeatButton: Repeat an action while held

A normal [Button](https://maikho.github.io/Maiks-UI-Casebook/en/controls/button/) invokes an action once. A `RepeatButton` can invoke it repeatedly while held. This is useful for advancing a preview, but not for operations that should only happen once.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **RepeatButton**. A short press advances one step. Hold to continue after a short pause; release to stop repeating. The preview cannot advance beyond step 8. Reopen the app to start again from zero.

## How the files fit together <!-- casebook:example -->

`Program.cs` hosts `PreviewStepView` in a tab. `PreviewStepView.axaml` connects the Click event to `Advance`. `ClickMode="Press"` advances on the initial press, `Delay` waits 450 ms before repetition, and `Interval` sets 125 ms between subsequent repeats. These are settings, not measured timing guarantees.

{{code path="PreviewStepView.axaml" region="step-view"}}

`PreviewStepView.axaml.cs` loads the view. `Advance` keeps the current step locally and caps it at 8. The limit belongs to the action, not the timer. The preview needs no model or view model and does not persist its state.

{{code path="PreviewStepView.axaml.cs" region="step-action"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

Linux headless uses actual pointer input. It checks that pressing advances one step, that release clears pressed state without another step, and that multiple inputs respect the cap. Stopping the repeat timer on release was checked in the pinned source. Timing while held, native keyboard and screen-reader behavior, and touch were not measured.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: RepeatButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RepeatButton.cs)
- [Official RepeatButton documentation](https://docs.avaloniaui.net/controls/input/buttons/repeatbutton)
