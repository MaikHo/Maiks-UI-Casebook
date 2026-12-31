# Layout: combine Grid and StackPanel

A form should align its columns without spreading out the labels when the window gets wider. This example shows how Grid allocates space and where StackPanel is enough.

## Grid for rows and columns, StackPanel for one direction <!-- casebook:panel-choice -->

Grid puts labels and fields side by side in each row. Two notes in the second right-hand cell just stack vertically. A StackPanel is enough; another Grid would add unnecessary structure.

## Which column grows? <!-- casebook:column-sizing -->

Auto uses the wider of the two labels in this example. The star column gets the remaining space after labels and the column gap. When the window widens, the left column stays the same and the field on the right grows. A very long label can still make an Auto column wider. The Grid does not automatically switch to one column at narrow widths.

## Where does layout belong? <!-- casebook:where-to-put-code -->

Set Grid.Row and Grid.Column on the child in the Grid. Indices start at zero; an element defaults to row and column zero. Layout belongs in the view. A ViewModel would be useful for application state, validation or saving, not for spacing.

## Measuring is not arranging <!-- casebook:measure-arrange -->

Measure gets the available size and computes DesiredSize. Arrange then receives the rectangle for placing the control. InvalidateMeasure marks measurement and arrangement invalid and notifies the attached layout manager, when present. Reading the bounds immediately after a change does not establish the new layout. The test explicitly updates layout before comparing the fields’ bounds.

## Layout bounds, rendered pixels and snapshots are different <!-- casebook:headless-render-snapshot -->

Correct bounds do not establish which pixels have been drawn. A pixel comparison needs the headless environment to render the new state. Keep the captured frame as its own snapshot rather than a reference to a pixel buffer reused by a later render. Dispose of the bitmap after checking it, for example with `using`. A headless image comparison still does not verify a native window.

Avalonia 12.2.1 allocates a new framebuffer for each render. Since 12.2.2, the headless implementation can reuse the previous bitmap if size, DPI and pixel format match. It clears a reused buffer before drawing. The completed frame is published under a lock; capture still creates a separate bitmap under the same lock. This changes internal buffer management, not `Bounds` or ViewModel binding. It also does not remove the need to dispose of the captured bitmap.

A useful regression check captures a red area, changes it to green and renders again. Check the green pixels in the second snapshot and the original red pixels in the first. Then hide the area and check that stale coloured pixels do not remain. The [upstream regression tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/FramebufferTests.cs#L40-L151) cover these behaviours, including buffer reuse. The [lifetime test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/FramebufferTests.cs#L190-L211) also checks an in-progress frame when a window closes. This does not imply that arbitrary UI access from a background thread is safe.

The form example below stays on 12.2.1; its existing bounds check is not a pixel test. The 12.2.2 findings come from comparing the [previous source](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Headless/Avalonia.Headless/HeadlessWindowImpl.cs#L232-L260) and the [updated implementation](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Headless/Avalonia.Headless/HeadlessWindowImpl.cs#L240-L311) with the upstream tests above. These new runtime tests were not independently executed in the Casebook.

## Headless: pausing the timer is not ending the render thread <!-- casebook:render-timer-lifetime -->

When testing a view, a confirmed frame, the end of a test session and the actual end of a render thread are separate pieces of evidence. In both Avalonia 12.2.1 and 12.2.2, Headless renders on the UI thread by default (`ShouldRenderOnUIThread = true`). A test that explicitly sets this option to `false` uses a dedicated render-timer thread internally. This is not a recommendation to change the option for ordinary UI tests.

| Version finding | Timer pause and terminal shutdown |
| --- | --- |
| 12.2.1 | With no Tick callback, the background loop waits for the next activation. It has no terminal Dispose state. An absence of rendering does not prove that the thread ended. |
| 12.2.2 | Pause and resume still work. The new Dispose state clears the callback and wakes the loop, which exits at its next state check. Headless with dedicated rendering calls Dispose on Dispatcher.ShutdownFinished. Dispose itself does not join. |

**Independent bounded diagnostic:** Actual NuGet packages 12.2.1/12.2.2, Linux x64 and .NET 10.0.404/10.0.15, two initial and two final locked-project executions per version. In both versions the actual callback thread remains alive after removing the Tick callback (a 250 ms join returns false); resuming uses the same thread instance. Only 12.2.2 implements IDisposable: after Dispose the thread exits within the five-second join and a later non-null Tick is ignored. In 12.2.1 the test process exits normally despite the remaining background thread. These are observations of the timer implementation, not whole-window performance measurements.

[Optional diagnostic with two locked projects](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/render-timer-lifecycle/README.md). Direct compilation against the 12.2.1 constructor and Tick failed (CS1729/CS0122); this is a marked **PrivateApi**. The diagnostic therefore uses reflection solely to observe the actual internal implementation. Do not build an ordinary UI test or an application on this reflection. The standard examples and their package graph remain unchanged.

A second version finding (#23152): from 12.2.2, ServerCompositor uses the dispatcher bound at construction rather than fetching the global Dispatcher.UIThread again during rendering. The upstream test verifies that a frame tick on another thread does not create a dispatcher for that thread. The adjacent #23153 test captures the actual render thread and expects it to join after app shutdown. Neither establishes that arbitrary UI access from a worker is safe. Both full upstream Headless tests were read, not independently run here. In your own test sessions, start UI operations in the correct session/dispatcher context, end the session properly, and distinguish actual thread termination from a closed window or paused display.

Primary sources: [Headless 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Headless/Avalonia.Headless/AvaloniaHeadlessPlatform.cs#L43-L45), [Headless 12.2.2 shutdown](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Headless/Avalonia.Headless/AvaloniaHeadlessPlatform.cs#L43-L56), [timer 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Rendering/SleepLoopRenderTimer.cs#L33-L80), [timer 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Rendering/SleepLoopRenderTimer.cs#L37-L97), [ServerCompositor 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Rendering/Composition/Server/ServerCompositor.cs#L188-L207), [ServerCompositor 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Rendering/Composition/Server/ServerCompositor.cs#L194-L213), [upstream threading tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/ThreadingTests.cs#L46-L100). No native run or complete session-lifecycle validation.

## LayoutTransformControl: child measurement and pixel rounding <!-- casebook:layout-transform-rounding -->

For a zoomable HMI display, distinguish three cases. A `RenderTransform` changes the rendering, not the space requested during layout. A [Viewbox](https://maikho.github.io/Maiks-UI-Casebook/en/controls/viewbox/) scales its content to fit its frame. A `LayoutTransformControl`, by contrast, accounts for an explicit transformation (such as a `ScaleTransform`) when calculating layout space. It maps the available area back into the child's coordinates, measures the child there, and calculates the transformed space required from the child's desired size.

**Worked calculation:** The outer area is 1000 × 700 logical units; a uniform layout scale of 1.3 initially gives the child 1000 / 1.3 ≈ 769.23 and 700 / 1.3 ≈ 538.46 units. Layout scale and display DPI are separate factors. With layout rounding enabled on the child and a display scaling factor of 1, rounding up to device pixels gives 770 × 539. At a display scaling factor of 1.25, the calculated result is 769.6 × 539.2 logical units instead (per axis: multiply by the DPI factor, round up, then divide back). These are calculated values, not measured window sizes.

| Version | Behaviour in LayoutTransformControl |
| --- | --- |
| 12.2.1 | The inverse-transformed measure size is passed to the child without rounding. The later arrange size may be larger due to layout rounding. |
| 12.2.2 | The measure size is rounded up when rounding is enabled on the **child**. The comparison with `DesiredSize` also uses the rounded available size. Growth caused solely by rounding therefore does not trigger an additional expansion and recentering of the working area. |

The rounding helper uses `child.UseLayoutRounding` and the child's layout-root scale (1.0 without a root); when rounding is disabled the size remains unchanged. Do not blindly impose a fixed pixel size on the outer container or disable rounding across the application. When text wraps, content is clipped unexpectedly or zooming shifts it, first observe the available measure size, `DesiredSize`, arrange size and display scaling separately.

The [original tests for #22718](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/LayoutTransformControlTests.cs#L346-L405) compare the actual measure and arrange sizes passed to a probe at 1.3, 1.15 and 0.85, and also exercise different rounding settings on the container and child. This is not a guarantee of identical rendered pixels or every possible layout. Evidence: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/LayoutTransformControl.cs#L62-L145), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/LayoutTransformControl.cs#L63-L149), [child rounding](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/LayoutTransformControl.cs#L248-L258), [DPI rounding helper](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Layout/LayoutHelper.cs#L138-L163). These version statements come from source review; the form example is unchanged and the Casebook has not independently executed those upstream tests.

## Hit testing: initialize geometry before shared reads <!-- casebook:geometry-path-initialization -->

A circle in an HMI view occupies a rectangular layout area. A click in a corner of that rectangle does not automatically hit the filled circle. Distinguish the control's layout `Bounds`, geometry bounds, the actual filled or stroked area, and the rendered frame. A layout test alone proves neither hit testing nor rendered pixels.

There is another distinction inside the Skia backend: an apparently read-only path operation may initially finish a deferred path builder or initialize a bounds cache. Rendering and hit testing share such paths. The original issue [Avalonia #22391 / fix #22702](https://github.com/AvaloniaUI/Avalonia/pull/22702) concerns SkiaSharp 4.x in particular; the upstream report describes exceptions or native crashes during concurrent initialization. The pinned source versions confirm the following changes:

| Geometry | 12.2.1 | 12.2.2 |
| --- | --- | --- |
| Rectangle and ellipse | The constructed StrokePath is assigned directly. The supplied rectangle provides the geometry bounds. | The existing initialization helper is applied before assignment. |
| Group | The combined StrokePath is assigned directly; a separately required FillPath is already initialized. | The StrokePath is initialized too; both benefit when fill and stroke share a path. |
| Combination | Stroke and fill paths are assigned directly, even if one is empty or null. | Both paths pass through the null-tolerant initialization helper. |
| Transformation | The cloned stroke path is assigned and then transformed; a separate FillPath is already initialized. | Clone and transform first, then initialize and assign the stroke path. |

The [internal CachePathBounds helper](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/GeometryImpl.cs#L39-L46) reads `SKPath.Bounds` to complete pending construction and lazy caching before shared use. `TightBounds`, used to calculate tight curve bounds, remains a separate operation. This is not a new public Avalonia API or a promise that arbitrary geometry mutations or control access from background threads are safe.

**Diagnosis:** For an incorrect hit area, first inspect layout, fill, stroke, transformation and coordinates. For an intermittent crash involving concurrent reads, also capture exact Avalonia and SkiaSharp versions, the backend and stack trace; compare with the pinned upstream fix rather than imposing fixed layout sizes or reproducing an internal Skia helper as a workaround. The [PathIcon example](https://maikho.github.io/Maiks-UI-Casebook/en/controls/path-icon/) shows shared geometry, not proof of universal thread safety.

**Upstream tests:** The [rectangle/ellipse test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/HitTesting.cs#L18-L50) uses 100 × 100 logical units: (10,10) hits only the rectangle, (50,50) both shapes, and (101,50) neither. The [shared test method](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/HitTesting.cs#L298-L324) checks for a pending builder in SkiaSharp 4.x before any path read can complete it, then performs fill hit testing and drawing in parallel and compares the pixel color. The [PathGeometry test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/PathGeometryTests.cs#L9-L38) covers curves, strokes, transforms and groups; the [combination test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/CombinedGeometryImplTests.cs#L8-L33) covers empty or absent strokes and curves.

[Pinned helper in 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/GeometryImpl.cs#L39-L46) · RectangleGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/RectangleGeometryImpl.cs#L12-L22) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/RectangleGeometryImpl.cs#L12-L22) · EllipseGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/EllipseGeometryImpl.cs#L12-L22) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/EllipseGeometryImpl.cs#L12-L22) · GeometryGroupImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/GeometryGroupImpl.cs#L13-L56) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/GeometryGroupImpl.cs#L13-L56) · CombinedGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/CombinedGeometryImpl.cs#L12-L23) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/CombinedGeometryImpl.cs#L12-L23) · TransformedGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/TransformedGeometryImpl.cs#L16-L37) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/TransformedGeometryImpl.cs#L16-L37). Source and upstream tests were read and compared; the Casebook **did not independently execute** these concurrent Skia tests. No independently reproduced native crash, no changes to the example or delivered dependency graph.

## RenderTransform: rotation center and change notification <!-- casebook:rotate-center-changed -->

In a moving HMI display, the pivot of an indicator may need to change dynamically. A freshly calculated matrix, a change notification and the rendered image are three separate things. When application code caches a matrix and reacts only to `Transform.Changed`, that cache can stay stale after a change to `CenterX` or `CenterY` in Avalonia 12.2.1 even though reading `RotateTransform.Value` directly already yields the correct matrix.

A small original diagnostic creates a RotateTransform at 90° and transforms the point (10,0). It stores the initial matrix and updates it only in the Changed handler. Both actual NuGet versions return the same mathematical point coordinates but raise different events:

| Step | Direct value (both) | 12.2.1: Changed count / cache | 12.2.2: Changed count / cache |
| --- | --- | --- | --- |
| Initial | (0,10) | 0 / (0,10) | 0 / (0,10) |
| CenterX = 10 | (10,0) | 0 / (0,10) | 1 / (10,0) |
| CenterY = 5 | (15,5) | 0 / (0,10) | 2 / (15,5) |
| CenterY = 5 again | (15,5) | 0 / (0,10) | 2 / (15,5) |
| Angle = 180 | (10,10) | 1 / (10,10) | 3 / (10,10) |

12.2.1 observes only Angle in the constructor, although both center values contribute to the matrix calculation. Starting with 12.2.2, the property-change path also raises Changed when center values change. Transform.RaiseChanged additionally registers invalidation on all compositors already referencing the resource. The separate MatrixTransform control case reports the first new translation once in both versions, not a second identical assignment. The coordinates here concern the matrix alone, not the additional RenderTransformOrigin specified by a Visual or layout coordinates.

**Diagnosis:** For a stale display, first check the actual property value, matrix and subscribed events, then separately verify a rendered frame. No ViewModel or layout workaround is necessary for this object-level check. [Optional runnable C# diagnostic](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/rotate-center/README.md) with two locked projects; Linux x64, .NET SDK 10.0.404/Runtime 10.0.15. Five rotation states plus a matrix control case per version. No own pixel, render-thread, layout or native window test, and no existing example upgrade.

Sources: RotateTransform [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/RotateTransform.cs#L33-L94) and [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/RotateTransform.cs#L91-L103); MatrixTransform [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/MatrixTransform.cs#L20-L49) and [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/MatrixTransform.cs#L47-L57); [Transform.RaiseChanged 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Transform.cs#L43-L50). Compositor behavior is a source finding, not part of the original object-level test.

## DropShadowDirectionEffect: angle, offset and immutable snapshot <!-- casebook:shadow-direction-snapshot -->

A shadow is a rendering effect, not another layout column. For a control such as Border, choose between `DropShadowEffect` (explicit `OffsetX` and `OffsetY`) and `DropShadowDirectionEffect` (direction in degrees and depth). Do not use the offset values as direction and depth: they are different physical quantities.

The intended convention in Avalonia 12.2.2 measures angles anticlockwise, with the positive mathematical Y axis pointing up. In UI coordinates Y increases downwards, so `x = depth * cos(angle)` and `y = -depth * sin(angle)` (convert degrees to radians first). A positive vertical offset moves down.

**Source check:** [12.2.1 mutable effect](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Effects/DropShadowEffect.cs) uses positive sine for Y and passes the two computed offsets to the direction/depth constructor on `ToImmutable()`. The [12.2.1 immutable type](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Effects/IDropShadowEffect.cs) then interprets those arguments as angle and depth. [12.2.2 mutable effect](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Effects/DropShadowEffect.cs) and [immutable effect](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Effects/IDropShadowEffect.cs) correct the Y sign and preserve direction and depth. The [upstream regression tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Media/EffectTests.cs) verify offsets and snapshot properties. The following separately authored probe exercises actual packages, not copied test code.

| Direction at depth 8 | 12.2.1 mutable X/Y | 12.2.1 immutable X/Y | 12.2.2 both X/Y |
| --- | --- | --- | --- |
| 0° | (8, 0) | (0, 0) | (8, 0) |
| 30° | (6.928, 4) | (3.971, 0.483) | (6.928, −4) |
| 120° | (−4, 6.928) | (6.911, −0.483) | (−4, −6.928) |
| 300° | (4, −6.928) | (−6.911, −0.483) | (4, 6.928) |

Measured numeric properties, rounded to three decimal places. The test also checks the immutable direction/depth pair and preservation of color, opacity and blur radius. The explicit X/Y control preserves offsets (−2.5, 6) in both versions, even after changing the source Y to −7; a directly constructed immutable 45° effect independently shows the Y-sign difference.

**Application:** If you need predictable directions in an Avalonia 12.2.1 sample, calculate the desired screen-space offsets explicitly and use the explicit-offset effect, after confirming the actual package version. If you use angles in 12.2.2, compare the resulting offsets and snapshot rather than reading only the original properties. The underlying effect object is not proof of rendered pixels, hit testing, or layout size; verify actual rendering separately.

[Complete optional probe with both locked package profiles](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/tests/shadow-direction). The two real .NET 10 console profiles check six cases each, without initializing a platform or rendering a frame. No new delivery dependency, native test or pixel measurement.

## Expected result <!-- casebook:expected-result -->

Open the Layout tab. Name and Notes share a column on the left. Widen the window: the text field on the right grows but the left column does not. The notes stay stacked below. You can edit the field, but nothing is saved.

## Example: a form with two columns <!-- casebook:example -->

View code: Loads the XAML. Program.cs creates this view for the Layout tab. The layout needs no DataContext.

{{code path="LayoutView.axaml.cs"}}

View: The outer Grid aligns fields by row and column. Grid.Column=1 places the editor beside the label. The StackPanel in the second right-hand cell stacks the notes; it does not align the whole form.

{{code path="LayoutView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification <!-- casebook:verification -->

Checked with Avalonia 12.2.1: .NET build and Linux headless layout at two window widths. No native window test.

[Canvas: fixed coordinates and edge offsets](https://maikho.github.io/Maiks-UI-Casebook/en/controls/canvas/) is useful when the position deliberately refers to a fixed drawing area.

## Sources <!-- casebook:sources -->

- [Avalonia: Work with Grid layouts](<https://docs.avaloniaui.net/docs/how-to/grid-how-to>)
- [Avalonia: Choose a layout panel](<https://docs.avaloniaui.net/docs/layout/choosing-a-layout-panel>)
- [Layoutable: Measure, Arrange, InvalidateMeasure](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Layout/Layoutable.cs#L359-L456>)
- [Grid: MeasureOverride](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L246-L291>)
- [StackPanel: MeasureOverride](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/StackPanel.cs#L228-L269>)
