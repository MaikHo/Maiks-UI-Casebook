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
