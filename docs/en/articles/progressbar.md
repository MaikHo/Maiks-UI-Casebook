# ProgressBar: progress with a known or unknown total

A ProgressBar displays progress. Unlike a Slider, it does not let the user change the value by dragging or pressing a key.

## Type and properties <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `ProgressBar` inherits from `RangeBase`. Set `Minimum` and `Maximum` to define the range. `Value` uses the same unit: in this example, a value of 1 in the range from 0 to 4 means one item finished, not one percent.

Set `IsIndeterminate` when you do not know the total. It means neither 0% nor two minutes remaining. Once the total is known, switch to determinate mode and show the actual count. `ShowProgressText` enables the built-in caption, which uses a percentage by default for determinate progress. A separate status line can explain what is happening.

## Try it <!-- casebook:expected-result -->

From the repository root, run `dotnet run --project examples/control-basics` and open **ProgressBar**. The first state searches for items without knowing their number. Click **Next demo step** once to see one of four items processed and again to complete the demo. This button advances the example by hand. It uses no timer, file, or network access.

## The three files in reading order <!-- casebook:example -->

**View model:** This is where the state is created. The `phase` field determines the mode, completed count, and status text. The view model raises change notifications. These three demo states do not need a separate model.

{{code path="ProgressViewModel.cs"}}

**View and invocation:** The view creates the view model, assigns the `DataContext`, and forwards a click to `Advance`. In a real application, let the operation drive that state; follow the UI-thread rules for background work.

{{code path="ProgressView.axaml.cs"}}

**XAML:** The control reads the count and mode from the view model. The `Value` binding is explicitly `OneWay`. `x:DataType` helps validate the bindings; it does not create the view model.

{{code path="ProgressView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Practical probe: a full bar does not confirm completed work <!-- casebook:range-versus-work -->

When an estimated total changes, the view model still owns the count of completed work. The existing example explicitly binds `Value` OneWay. After the second click this diagnosis changes only the initialized control's display bounds and mode, not the domain state. The status remains `Finished: 4 of 4 items.` in all six cases; the artificial bounds simulate inconsistent inputs.

| Step | Model (completed) | Minimum / Maximum | Value | Percentage | IsIndeterminate |
| --- | ---: | --- | ---: | ---: | --- |
| Demo completed | 4 | 0 / 4 | 4 | 100 | false |
| Reduced upper bound | 4 | 0 / 2 | 2 | 100 | false |
| Expanded upper bound | 4 | 0 / 8 | 4 | 50 | false |
| Equal bounds | 4 | 8 / 8 | 8 | 100 | false |
| Unknown total | 4 | 0 / 16 | 4 | 100 (previous value) | true |
| Determinate again | 4 | 0 / 16 | 4 | 25 | false |

`RangeBase` re-coerces the effective value when bounds change. The visible value can therefore be smaller or larger than the count of completed work; expanding the bounds can reveal the original bound number again. In determinate mode, `ProgressBar.UpdateIndicator` computes the fraction as `(Value - Minimum) / (Maximum - Minimum)`, treats an empty span as 100%, and does not update `Percentage` in the indeterminate branch. The previous value is not a reliable measure of progress in that mode.

For real work, keep the completed count, known or unknown total, and completion/failure state explicitly in the view model. Validate inconsistent numbers at their source, use OneWay for the display, and never infer task completion from `Value == Maximum` or `Percentage == 100`. The status displayed here is only the demo's state, not evidence that an external operation completed.

The [reproducible probe](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) runs with the locked Avalonia 12.2.1 package, Fluent, Linux Headless. [Verification issue #428](https://github.com/MaikHo/Maiks-UI-Casebook/issues/428) records the additional evidence. The probe measures actual control values after dispatcher processing and layout, not pixels or native animation. Both cited original files are byte-identical to [ProgressBar in 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ProgressBar.cs) and [RangeBase in 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/RangeBase.cs); this is not a 12.2.2 runtime test.

## What the test covers <!-- casebook:verification -->

The headless test clicks the button on the actual view and checks the mode, value, and readable status before work, during progress, and at completion. It does not measure animation or check a native window or screen reader. Original MIT example; no new dependencies or assets.

## Sources <!-- casebook:sources -->

- [ProgressBar.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ProgressBar.cs)
- [RangeBase.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/RangeBase.cs)
