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


## Dynamic frame colors: Color.TryParse is not range validation <!-- casebook:border-color-parse -->

An HMI display might read a frame color from a configuration string. The view then uses a `SolidColorBrush` as its `BorderBrush`. Alpha determines opacity. In `rgba(r,g,b,a)`, alpha is normalized from 0 to 1 (or a percentage), not a byte from 0 to 255. In `#AARRGGBB`, the alpha byte comes first.

The following comma-separated forms were checked through actual color and brush values on Linux x64 with .NET 10.0.15. The table shows hexadecimal ARGB values:

| Input | Avalonia 12.2.1 | Avalonia 12.2.2 |
|---|---|---|
| `#80FF0000` | `80FF0000` | `80FF0000` |
| `rgba(255,0,0,0.5)` | `80FF0000` | `80FF0000` |
| `rgba(255,0,0,255)` | `01FF0000` | `FFFF0000` |
| `rgba(0,0,0,-0.5)` | `80000000` | `00000000` |
| `rgb(150%,0,0)` | `FF7E0000` | `FFFF0000` |
| `rgb(-50%,0,0)` | `FF800000` | `FF000000` |
| `rgb(256,0,0)` | rejected | rejected |

**Why this matters:** A mistaken alpha byte can give an almost transparent rather than opaque alarm frame in 12.2.1. In 12.2.2, normalized alpha and RGB percentage components are clamped to 0..1 before byte conversion. Numeric RGB components without a percentage sign are still parsed as bytes. The old values are observations on this runtime, not a cross-version conversion contract.

Validate permitted values explicitly in the model or configuration loader for application settings. `Color.TryParse` only tells you whether Avalonia could produce a color. A valid color is not evidence of sufficient contrast; important states also need understandable labels.

[Reproducible developer diagnostic with ten cases per package](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/color-parse/README.md) · [12.2.1 Color.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Color.cs#L371-L435) · [12.2.2 Color.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Color.cs#L371-L442) · [12.2.2 upstream tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Media/ColorTests.cs#L340-L361). No independent window, rendering, native or complete CSS test.

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [Border: measure and arrange](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Border.cs#L193-L210) · [Decorator: Child and Padding](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Decorator.cs#L11-L25).
