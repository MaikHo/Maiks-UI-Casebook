# ScrollViewer: Show a viewport into longer content

A ScrollViewer shows the portion of its content that currently fits. In this example, two buttons stay visible above four simulated review steps.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ScrollViewer**. You start at **01 — Request received**. **Go to end** brings **04 — Review complete** into view, and **Back to start** returns to the first step. Make the window taller: once everything fits, the scroll position stays at the start.

## How the files fit together <!-- casebook:example -->

The four labels are declared directly in the view. They are not loaded from a data source. The outer Grid reserves one row for the buttons and gives the ScrollViewer the remaining space of the window with `*`. The StackPanel **inside** it arranges the steps. A vertical StackPanel **around** the ScrollViewer can instead offer unlimited height. Without another height constraint, there may be no visible overflow.

{{code path="ScrollAreaView.axaml"}}

After loading the view, the constructor finds the named control. The Click handlers read its layout values: `Extent` is the content size, `Viewport` is the visible area, and `Offset` is the current position. The last valid starting point is the content height minus the viewport height, bounded at zero. No ViewModel or DataContext is needed: the position is view state and is not saved.

{{code path="ScrollAreaView.axaml.cs" region="jump-to-edge"}}

[Example project](../../../examples/control-basics/README.md)

## Checks and boundaries <!-- casebook:verification -->

[Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

The headless test reads the actual layout sizes, clicks both buttons, and checks the position. It also replaces the long content with short content and verifies that the offset stays at zero. It does not check native touch input or screen readers.

## Wheel and touchpad input are not the scroll offset <!-- casebook:wheel-input-offset -->

When handling a wheel or touchpad event, distinguish three values:

| Value | Meaning |
| --- | --- |
| `PointerWheelEventArgs.Delta` | Platform-normalized input movement; not directly the scroll distance in pixels. |
| `ScrollViewer.Offset` | Current scroll position, bounded by content and viewport. This is what the example uses for navigation. |
| `PointerWheelEventArgs.PlatformDeltaInfo` (from 12.2.2) | Original platform value with format and unit, for example Windows `Value120` or macOS `Pixels` or `Lines`. If raw information is unavailable, the unit is `None`. |

The [12.2.2 ScrollContentPresenter](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Presenters/ScrollContentPresenter.cs#L753-L797) uses the normalized value. Physical scrolling uses a factor of 50 in this source revision; for logical scrolling, the control supplies its own step size. As an arithmetic example, vertical `Delta.Y = -1` initially increases the physical offset by 50. Clamping to the overflowing content and optional snap points then determine the final position. This explains the source code, not a fixed contract across all versions or devices.

In 12.2.1 the event already has `Delta`, but neither `PlatformDeltaInfo` nor `IsInertial`. In 12.2.2, `IsInertial` identifies momentum after the user lifts their fingers. For general UI code, use `Delta` as the input value; raw units and even sign conventions can differ across platforms. Never use a Windows raw value of 120 directly as a pixel offset on macOS, for example. The upstream test `Wheel_Event_Has_The_Platform_Delta_Info_Of_The_Raw_Event` demonstrates that these two distinct values survive event forwarding.

**Verification boundary:** The existing example and its headless evidence stay on Avalonia 12.2.1. The 12.2.2 notes come from the upstream source contract and its test, which we inspected but did not run ourselves. No upgrade or own native wheel/touchpad run on Windows, Linux or macOS.

When the thumb jumps during a ScrollBar drag, consult the [Track drag and layout timing](https://maikho.github.io/Maiks-UI-Casebook/en/controls/slider/#track-drag-timing) diagnostic. A drag vector is not the scroll offset or an independent step.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: ScrollViewer.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ScrollViewer.cs)
- [Official ScrollViewer guide](https://docs.avaloniaui.net/docs/how-to/scrollviewer-how-to)
- [Avalonia PointerWheelEventArgs (12.2.1)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelEventArgs.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelPlatformDeltaInfo.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaInfo.cs)
- [Avalonia PointerWheelPlatformDeltaUnit.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaUnit.cs)
- [Avalonia ScrollContentPresenter.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Presenters/ScrollContentPresenter.cs)
- [Avalonia MouseDeviceTests.Gestures.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Input/MouseDeviceTests.Gestures.cs)
