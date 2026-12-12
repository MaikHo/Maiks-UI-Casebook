# GridSplitter: Resize two columns

A source list and a preview do not always need the same amount of space. A `GridSplitter` lets users move space from one column to the other without enlarging the window.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **GridSplitter**. Drag the blue divider to the right: **Sources** gets wider and **Preview** gets narrower. Focus the divider and use the arrow keys. Neither panel becomes narrower than its configured minimum.

## How the files fit together <!-- casebook:example -->

`Program.cs` puts `SplitPaneView` on a tab. `SplitPaneView.axaml.cs` loads the view; `SplitPaneView.axaml` defines two flexible star columns and a fixed divider column. `ResizeDirection="Columns"` selects columns; `PreviousAndNext` changes the neighbors and leaves the divider column alone. Set `MinWidth` on each content **ColumnDefinition**, not on the divider. `KeyboardIncrement` sets the keyboard step; `DragIncrement` applies to dragging. The widths are layout state. This example does not need a model or view model and does not persist the widths across restarts.

{{code path="SplitPaneView.axaml" region="split-pane"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

[Layout fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

In the headless test a pointer drag changes the content widths by 32 units, and an arrow key changes them by 10. The divider remains 12 units wide. The right column reaches 120 units; another press cannot shrink it further. Native touch, screen readers and a window narrower than the sum of the minimum widths are outside this test.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: GridSplitter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/GridSplitter.cs)
- [Official GridSplitter documentation](https://docs.avaloniaui.net/controls/layout/panels/gridsplitter)
