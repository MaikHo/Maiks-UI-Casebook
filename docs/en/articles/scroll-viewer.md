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

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: ScrollViewer.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ScrollViewer.cs)
- [Official ScrollViewer guide](https://docs.avaloniaui.net/docs/how-to/scrollviewer-how-to)
