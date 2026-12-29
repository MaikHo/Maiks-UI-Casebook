# Slider: range, step size and snapping

Use a Slider when a person should be able to adjust a preview quickly. Ticks help with input. If your application must save only specific values, enforce that rule separately in the view model or domain logic.

## Type and properties <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `Slider` inherits from `RangeBase`. `Minimum` and `Maximum` bound the range; `Value` is the current value. `SmallChange` is the requested arrow-key step. With `IsSnapToTickEnabled` enabled, the Slider snaps during interaction. If `Ticks` is not set explicitly, `TickFrequency` sets the spacing. When the arrow step would snap back to the same tick, the keyboard handler finds the next tick in that direction. `RangeBase.Value` also clamps values received through a binding to the range. Snapping does not round those values to a tick.

## Expected result <!-- casebook:expected-result -->

From the repository root, run `dotnet run --project examples/control-basics` and open **Slider**. It starts at 20%. Focus the control. Right moves the preview to 30%, and Left goes back to 20%. The headless test then sets the view model directly to 23%. The control and readout accept 23% even though it is between ticks.

## Example: bind the preview value to the view <!-- casebook:example -->

**View model:** `PreviewValue` holds one `double` and notifies the view when it changes. This sample needs no separate model object and does not save anything.

{{code path="SliderPreviewViewModel.cs"}}

**View code:** The constructor creates the view model and assigns it to the `DataContext`. The XAML's `x:DataType` checks the bindings at build time; it does not create a view model.

{{code path="SliderPreviewView.axaml.cs"}}

**XAML:** Two-way binding connects `Value` and `PreviewValue`. Arrow keys act on the focused Slider. The readout reads the same value and adds the unit.

{{code path="SliderPreviewView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Common mistakes <!-- casebook:diagnosis -->

Does an arrow key move by 10 instead of 2? `SmallChange` is the requested step and `TickFrequency` is the tick spacing. A value loaded from application state may fall between ticks. That is not a contradiction: snapping is an input behavior. Define a separate rule if those values are invalid for your application.

## Pointer capture during dragging <!-- casebook:pointer-drag -->

The Slider preview value comes from `Value`, not the hover state of its `Thumb`. A drag can continue receiving input while the pointer lies over the track instead of the thumb. In 12.2.1 this can incorrectly make `Slider.IsPointerOver` false. The fix starting in 12.2.2 considers the shared visual ancestors of capture and hit testing. In the upstream snapped-slider test, the Slider remains pointer-over while dragging over the track, but the Thumb does not; dragging outside the Slider leaves the parent Panel pointer-over rather than the Slider.

For diagnosis and custom HMI behavior, observe separately which element `e.Pointer.Captured` identifies, whether the pointer is geometrically over the Slider, which value reaches the view model through the TwoWay binding, and when release or loss of capture actually occurs. A visual change does not necessarily mean the binding broke. Do not use hover as a completion or authorization condition for a domain action. The existing example remains a preview value and does not save anything. [Button: pointer capture and hover are different states](https://maikho.github.io/Maiks-UI-Casebook/en/controls/button/#pointer-capture) explains the rule, including sibling and different-root cases.

## Verification <!-- casebook:verification -->

The headless check covers the initial value and readout, Right and Left on the focused standard Slider, and a view-model update to 23%. Pointer gestures, native windows, alternative themes and screen-reader behavior are outside the test. Original MIT example; no new dependencies or assets.

Additional version finding: compared 12.2.1 and 12.2.2 upstream source and original tests for #22657. These pointer-capture cases were not independently run on 12.2.2 or on native platforms. They are separate from the existing 12.2.1 example test.

## Sources <!-- casebook:sources -->

- [Slider.cs: keyboard and snapping](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Slider.cs)
- [RangeBase.cs: range and current value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/RangeBase.cs)

- [12.2.1 pointer-over logic](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L121-L124)
- [12.2.2 pointer-over logic](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L122-L136)
- [Upstream headless tests: Button and Slider](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/InputTests.cs#L72-L171)
