# StackPanel: Arrange controls in a row or a column

The example uses three cards that are each 40 DIP wide. The horizontal area is just 88 DIP wide: A and B fit exactly, while C lies beyond the right edge. The panel does not wrap. In the vertical panel, the second card also has its own top margin.

## What Orientation, Spacing and Margin change <!-- casebook:type-and-api -->

`Orientation` selects the stacking direction. `Spacing` sets the same gap between visible children; `Margin` belongs to one child. With a 20 DIP card height, 8 DIP spacing and a 4 DIP top margin on the second card, the second vertical card starts at y = 32 and the third at y = 60. The horizontal panel asks for each child's desired width without an upper bound in the stacking direction. Final width and clipping are separate: `ClipToBounds="True"` clips C here instead of moving it to a new line.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **StackPanel**. Remove the clipping to check that C remains in the same row. Use [WrapPanel](https://maikho.github.io/Maiks-UI-Casebook/en/controls/wrap-panel/) if cards should wrap when space runs out. Use a Grid when labels and inputs in different rows must line up in the same columns. See [layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/).

## Which file does what? <!-- casebook:example -->

`StackCardsView.axaml` declares both panels and their cards as direct children. This is purely visual layout: no ViewModel or DataContext is needed.

{{code path="StackCardsView.axaml" region="horizontal-cards"}}

In the second panel, the top margin on B shows how a child margin differs from Spacing.

{{code path="StackCardsView.axaml" region="vertical-cards"}}

`StackCardsView.axaml.cs` loads the XAML, and `Program.cs` creates the view in the sample tab.

{{code path="StackCardsView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless test checks card positions in both directions and checks that the horizontal row overflows. It does not cover native rendering, touch or screen readers.

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [measurement and arrangement](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/StackPanel.cs#L233-L356).
