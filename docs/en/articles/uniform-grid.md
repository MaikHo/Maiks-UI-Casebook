# UniformGrid: Equal-sized tiles without row assignments

UniformGrid places tiles in order. This example leaves the top-left cell empty. The three visible tiles, A, B, and C, are the same size.

## Which property controls what? <!-- casebook:type-and-api -->

`Columns="2"` fixes two equal-width columns. `Rows="0"` lets the panel calculate the row count from the starting column and visible children. `FirstColumn="1"` starts in the second column because counting starts at zero. Set an appropriate fixed column count when using this offset. Hidden children take no slot; the next visible child moves up. `ColumnSpacing` and `RowSpacing` add gaps between cells, not around the outside.

Use `Grid` for different cell sizes or children that span columns. Use `DockPanel` for edge regions and one remaining area rather than equal cells.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **UniformGrid**. A is at the top right, B at the bottom left, and C at the bottom right. With `FirstColumn="0"`, A and B move to the top row and C goes to the bottom left.

## Where do the XAML and C# go? <!-- casebook:example -->

`UniformTilesView.axaml` defines the panel and four direct `Border` children. The labels are static, so this layout example does not need a ViewModel.

{{code path="UniformTilesView.axaml" region="uniform-tiles"}}

`UniformTilesView.axaml.cs` loads the view. `Program.cs` creates it for the **UniformGrid** tab.

{{code path="UniformTilesView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Linux headless test checks each visible tile's position and size, including that the hidden child takes no slot. It does not cover native rendering, touch, or screen readers.

[Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

## Source <!-- casebook:sources -->

Avalonia 12.2.1: [UniformGrid.cs: row calculation and arrangement](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/UniformGrid.cs).
