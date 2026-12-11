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

## What the test covers <!-- casebook:verification -->

The headless test clicks the button on the actual view and checks the mode, value, and readable status before work, during progress, and at completion. It does not measure animation or check a native window or screen reader. Original MIT example; no new dependencies or assets.

## Sources <!-- casebook:sources -->

- [ProgressBar.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ProgressBar.cs)
- [RangeBase.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/RangeBase.cs)
