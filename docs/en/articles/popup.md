# Popup: Anchor a small view to a button

A [flyout](https://maikho.github.io/Maiks-UI-Casebook/en/controls/flyout/) is the simpler starting point when the control should open the extra view for you. This view owns a popup because it sets its anchor and opening action explicitly.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **Popup** tab. Select **Open options**. A small view appears below the button. Close it with **Close options** or click outside it. The preview does not edit a file or store data.

## Files in reading order <!-- casebook:example -->

`PreviewPopupView.axaml` creates a button and a separate popup. The popup holds a `Border` with a close button. `PlacementTarget` uses the XAML name of the first button, not its DataContext. `Placement="Bottom"` sets the preferred side; actual placement depends on available space. `IsLightDismissEnabled` lets a click outside close it. This preview uses the window's overlay layer rather than a separate window.

{{code path="PreviewPopupView.axaml" region="preview-popup-view"}}

`PreviewPopupView.axaml.cs` sets `IsOpen` for opening and closing. The state belongs only to this view, so it needs neither a model nor a ViewModel.

{{code path="PreviewPopupView.axaml.cs" region="preview-popup-actions"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check at the [verified revision](https://github.com/MaikHo/Maiks-UI-Casebook/commit/6109843688f4cea4dc185c25ed797e7f7b6687f6) confirms the anchor, opening and explicit closing via the button. Changing `IsLightDismissEnabled` to false made the setting assertion fail as expected; restoring the source made the check pass again. This is not a test of clicking outside the popup. Native placement, clicking outside, touch and screen readers have not been tested.

## When an offset overlay swallows pointer input <!-- casebook:overlay-hit-test -->

In the ordinary extra view above, clicking outside is intended to close it. A menu in a nested UI preview (for example, in a theme editor) has a different requirement: while one menu is open, the pointer should still reach neighbouring menu items.

| Setting | Responsibility |
| --- | --- |
| `PlacementTarget` | Anchors the popup; does not decide which other controls receive pointer input. |
| `IsLightDismissEnabled` | Allows a click outside to close the popup. |
| `OverlayDismissEventPassThrough` | Forwards the dismissing click to the window when an input target can be resolved. |
| `OverlayInputPassThroughElement` | Identifies an area that should receive pointer input even while underneath the overlay. |

The two pass-through options are not interchangeable. Moving the pointer over another menu item is not yet a dismissing click. The [Popup source](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/Popup.cs#L331-L355) describes the two properties separately; the [dismiss handler](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/Popup.cs#L901-L938) looks for the target in window coordinates when event forwarding is enabled.

**Version-specific trap:** In [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/LightDismissOverlayLayer.cs#L62-L75), the light-dismiss layer passes its local point unchanged to a hit test on the visual root. If the layer is offset by 16 DIPs to the right and down, local (10, 10) belongs at root (26, 26). Without conversion the lookup uses (10, 10) in the wrong coordinate system. A flat layout at the origin may hide the issue. These are illustrative coordinates for a pure translation, not measured pixels.

[12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/LightDismissOverlayLayer.cs#L63-L90) translates the point into visual-root coordinates before querying. If the query hits a visual descendant of the pass-through area, the layer does not claim that hit. If there is no valid translation or hit, the layer remains the input target. With nested layers, the fix also excludes layers already doing a hit test until that test returns; translating coordinates alone is insufficient because two layers can otherwise query each other recursively.

### Practical diagnosis

1. First check whether the popup is open and whether `PlacementTarget` refers to the intended control.
2. Separate the desired behaviour: should only the dismissing click pass through, or should the pointer continue reaching a particular control?
3. Compare the same arrangement at the window origin and inside an offset `VisualLayerManager`. For a menu: open File, move to Edit without another click, move back, then click outside.
4. If the discrepancy is reproducible, check the Avalonia version before inventing your own event forwarding. The [upstream fix #22832](https://github.com/AvaloniaUI/Avalonia/pull/22832) addresses this path. Its [original tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Primitives/LightDismissOverlayLayerTests.cs) cover both offset and nested layers: a hit on the pass-through child and an outside hit on the layer.

This is source-based diagnosis for the overlay case, not a recommendation to manipulate internal layers. The 12.2.1 example above and its existing tests are unchanged; their headless check does not exercise this diagnosis. No independent 12.2.2 runtime or native pointer/menu test was performed.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: Popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/Popup.cs) · [Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)
