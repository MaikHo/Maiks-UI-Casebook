# Canvas: Fixed coordinates and distances from the edge

Two equally tall panels are 160 and 200 DIP wide. In both, the purple marker sits at the top left. The gold marker stays in the same position. The green marker moves to the right in the wider panel because its distance from the right edge stays the same.

## What does the position mean? <!-- casebook:type-and-api -->

Coordinates are relative to the `Canvas`, not the window. `Canvas.Left` and `Canvas.Top` set the distance from the left or top edge. Avalonia uses `Canvas.Right` or `Canvas.Bottom` only if the corresponding leading value is absent. If neither value is set on an axis, the child starts at 0 on that axis. Canvas measures its children without constraining their size, but does not request space based on their content. This example therefore specifies the panel’s width and height. For forms with automatically aligned fields, consider a [Grid](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/).

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Canvas**. The gold marker starts at (28, 16) even though its opposite anchors are also set. The green marker is 24 DIP wide and 16 DIP tall, 12 DIP from the right and 10 DIP from the bottom. It starts at (124, 70) with a 160 DIP panel and (164, 70) with a 200 DIP panel.

## What goes in each file? <!-- casebook:example -->

The three markers are direct `Border` children of the panel. `CanvasAnchorsView.axaml` sets their sizes and offsets. There is no view model or binding.

{{code path="CanvasAnchorsView.axaml" region="canvas-anchors"}}

`CanvasAnchorsView.axaml.cs` loads the view. `Program.cs` places it in the example tab.

{{code path="CanvasAnchorsView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless test checks the actual position and size of all six markers. See the pull request for its CI results. Native rendering, touch and screen readers are not covered by this test.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: Canvas measure and arrange](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Canvas.cs#L145-L199).
