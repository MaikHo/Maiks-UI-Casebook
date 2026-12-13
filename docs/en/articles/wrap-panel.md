# WrapPanel: Wrap cards when they no longer fit

Two panels show the same three cards. At 145 DIP the third card moves to the second row. At 216 DIP all three fit on one row.

## What makes a row wrap? <!-- casebook:type-and-api -->

Three 64 DIP cards and two 8 DIP gaps need 208 DIP. `ItemSpacing` separates cards on the same row; `LineSpacing` separates rows. `ItemWidth` and `ItemHeight` reserve space per card here. With `Orientation="Vertical"`, the items flow from top to bottom and wrap to new columns. If the parent offers unlimited horizontal space, the horizontal WrapPanel has no width limit at which to wrap.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **WrapPanel**. Compare the third card: it begins on the left of the second row in the narrow panel and to the right of the second card in the wide panel.

## Where do the files go? <!-- casebook:example -->

`WrapCardsView.axaml` contains both panels and their cards. The cards are direct children, with no data binding or view model.

{{code path="WrapCardsView.axaml" region="wrap-cards"}}

`WrapCardsView.axaml.cs` loads the XAML. `Program.cs` creates this view for the example tab.

{{code path="WrapCardsView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless test checks the intended positions of the second and third cards in both panels. The pull request records actual results. The test does not cover native rendering, touch, or screen readers.

[Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [source code](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/WrapPanel.cs#L217-L278), [control documentation](https://docs.avaloniaui.net/controls/layout/panels/wrappanel).
