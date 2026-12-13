# Border: a frame, padding, and one child

A note has a visible frame with two lines inside it. The frame still has just one direct child: the StackPanel that holds both text blocks.

## Where does each kind of spacing go? <!-- casebook:type-and-api -->

`Margin` sits outside the frame. `BorderThickness` is the thickness of the frame, and `Padding` separates the frame from its child. Four values are ordered left, top, right, bottom. When arranging its child, `Border` accounts for both its thickness and padding.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Border**. The blue frame is thicker at the right and bottom. Both labels sit inside the framed area. Change only `Padding` to move the content without changing the frame thickness or outer margin.

## Where does each snippet go? <!-- casebook:example -->

The frame and its direct child live in `BorderSpacingView.axaml`. Both text blocks belong to the same StackPanel. The note is static sample text, so no data model, ViewModel, or binding is required.

{{code path="BorderSpacingView.axaml" region="framed-note"}}

The constructor in `BorderSpacingView.axaml.cs` loads the XAML. The launcher in `Program.cs` creates the view as the content of the **Border** tab.

{{code path="BorderSpacingView.axaml.cs" region="load-view"}}

[Complete runnable project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Linux headless test checks the frame position in its outer grid and the child's rectangle inside the frame. This checks layout, not appearance on a native desktop. Keyboard, touch, and screen reader behavior were not tested.

[Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [Border: measure and arrange](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Border.cs#L193-L210) · [Decorator: Child and Padding](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Decorator.cs#L11-L25).
