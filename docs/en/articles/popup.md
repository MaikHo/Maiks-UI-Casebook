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

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: Popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/Popup.cs) · [Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)
