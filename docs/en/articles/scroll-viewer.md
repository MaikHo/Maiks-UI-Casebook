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

In 12.2.1 the event already has `Delta`, but neither `PlatformDeltaInfo` nor `IsInertial`. In 12.2.2, `IsInertial` identifies momentum after the user lifts their fingers. For general UI code, use `Delta` as the input value; raw units and even sign conventions can differ across platforms. Never use a Windows raw value of 120 directly as a pixel offset on macOS, for example. The upstream test `Wheel_Event_Has_The_Platform_Delta_Info_Of_The_Raw_Event` demonstrates that the two distinct values survive the transition from the raw event to the pointer event.

**Verification boundary:** The existing example and its headless evidence stay on Avalonia 12.2.1. The 12.2.2 notes come from the upstream source contract and its test, which we inspected but did not run ourselves. No upgrade or own native wheel/touchpad run on Windows, Linux or macOS.

When the thumb jumps during a ScrollBar drag, consult the [Track drag and layout timing](https://maikho.github.io/Maiks-UI-Casebook/en/controls/slider/#track-drag-timing) diagnostic. A drag vector is not the scroll offset or an independent step.

## Forwarding a wheel event over the ScrollBar <!-- casebook:scrollbar-wheel-forwarding -->

A wheel event can originate over the ScrollBar template part rather than the content. In [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ScrollBar.cs#L291-L309) and [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ScrollBar.cs#L291-L313), when its template owner is a ScrollViewer with a presenter and the ScrollBar has a visual root, the ScrollBar marks the original unhandled event as `Handled`. It then creates a **new** `PointerWheelEventArgs` and raises it on the presenter. The pointer, root-relative position, timestamp, modifiers and `Delta` are passed on; 12.2.2 also passes `PlatformDeltaInfo` and `IsInertial`. `PointerPointProperties` are constructed anew. This is not forwarding the identical event object unchanged.

| Observation | Avalonia 12.2.1 | Avalonia 12.2.2 |
| --- | --- | --- |
| Original event handled | yes | yes |
| Same event object at presenter | no | no |
| `Delta.Y` → physical `Offset.Y` in the probe | −1 → 50 | −1 → 50 |
| Supplied raw metadata at presenter | API unavailable | `MacOS`, `Pixels`, −8, `IsInertial = true` |
| Second pre-handled event | no additional presenter call | no additional presenter call |

The [optional headless diagnostic](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/scrollbar-wheel-forwarding/README.md) runs two actual locked package versions. The C# code builds a small ScrollViewer template from a presenter and a ScrollBar, with content 500 layout units high inside a 100-unit viewport, and checks the newly created event. The raw values are explicitly synthetic, not a macOS touchpad measurement. No ViewModel is needed: the focus is on the control event and layout state. In application code, use `Delta` for general movement, inspect raw metadata only for platform-specific diagnosis, and do not add the same scroll distance a second time in a ViewModel. Ordinary event handlers may skip already-handled events, and `Handled` alone is not proof that the content moved.

**Verification boundary:** Both packages actually ran on Linux x64 with .NET 10. No native wheel/touchpad input or OS measurement, and no claim about logical scrolling or the horizontal Shift path. The regular example remains on 12.2.1; no new delivered dependency.

## ScrollBar thumb: drawn strip versus hit area <!-- casebook:thumb-hit-area -->

A thin collapsed ScrollBar can have enough layout space for dragging while its drawn strip occupies only part of that space. `Thumb.Bounds` describes the layout rectangle, not necessarily the transformed area that takes pointer input. Shrinking the entire Thumb with `RenderTransform` can shrink its hit area too.

- **Fluent2 in 12.2.1:** The [vertical and horizontal template parts](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent2/Controls/ScrollBar.axaml#L316-L322) apply the collapse transform to the Thumb itself (vertical scale X, horizontal scale Y).
- **Fluent2 in 12.2.2:** The [template](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent2/Controls/ScrollBar.axaml#L152-L185) instead leaves a transparent Panel full-sized and scales only its child Border. The expanded state removes the drawing's transform. The invisible surface can accept the press; the drawn strip need not cover that point. This is a theme correction, not a change to all ScrollBar implementations. The [upstream regression](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Themes.UnitTests/Fluent2ScrollBarTests.cs) verifies both directions and checks 40 layout units of actual Thumb movement starting outside the drawn strip.

Our [standalone developer diagnostic](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/thumb-hit-area/README.md) demonstrates the principle on actual Avalonia 12.2.1 Headless. It does **not** run the Fluent2 theme. The Thumb is created directly in C# with its own template. `Bounds` stays 18×90 (vertical) or 90×18 (horizontal); the drawn thickness is one third. For each orientation a single 30-unit drag gives:

| Press location and template | DragStarted calls | DragDelta on the drag axis |
| --- | ---: | ---: |
| Unscaled center, entire Thumb transformed | 0 | 0 |
| Visible strip, entire Thumb transformed | 1 | 30 |
| Unscaled center, only the drawing transformed | 1 | 30 |

If a custom scrollbar looks correct but misses presses, inspect the input geometry and nested transforms before changing the ViewModel or scrolling calculations. On the existing example, scroll position remains view state. A Thumb drag event is not the actual ScrollViewer offset; see the [Track diagnostic](https://maikho.github.io/Maiks-UI-Casebook/en/controls/slider/#track-drag-timing). The optional test has no ScrollViewer, animation, theme switch or native input; no 12.2.2 runtime or Fluent2 package test is claimed. No new delivered dependencies.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: ScrollViewer.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ScrollViewer.cs)
- [Official ScrollViewer guide](https://docs.avaloniaui.net/docs/how-to/scrollviewer-how-to)
- [Avalonia PointerWheelEventArgs (12.2.1)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelEventArgs.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelPlatformDeltaInfo.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaInfo.cs)
- [Avalonia PointerWheelPlatformDeltaUnit.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaUnit.cs)
- [Avalonia ScrollContentPresenter.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Presenters/ScrollContentPresenter.cs)
- [Avalonia MouseDeviceTests.Gestures.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Input/MouseDeviceTests.Gestures.cs)
- [Avalonia ScrollBar.cs (12.2.1)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ScrollBar.cs)
- [Avalonia ScrollBar.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ScrollBar.cs)
