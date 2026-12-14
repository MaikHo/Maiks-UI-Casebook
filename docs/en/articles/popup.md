# Popup: Anchor a small view to a button

A flyout is the simpler starting point when the control should open the extra view for you. This view owns a popup because it sets its anchor and opening action explicitly.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **Popup** tab. Select **Open options**. A small view appears below the button. Close it with **Close options** or click outside it. The preview does not edit a file or store data.

## Files in reading order <!-- casebook:example -->

`PreviewPopupView.axaml` creates a button and a separate popup. The popup holds a `Border` with a close button. `PlacementTarget` uses the XAML name of the first button, not its DataContext. `Placement="Bottom"` sets the preferred side; actual placement depends on available space. `IsLightDismissEnabled` lets a click outside close it. This preview uses the window's overlay layer rather than a separate window.

{{code path="PreviewPopupView.axaml" region="preview-popup-view"}}

`PreviewPopupView.axaml.cs` sets `IsOpen` for opening and closing. The state belongs only to this view, so it needs neither a model nor a ViewModel.

{{code path="PreviewPopupView.axaml.cs" region="preview-popup-actions"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check is intended to cover opening, the anchor and explicit closing. Native placement, clicking outside, touch and screen readers are separate and have not been verified.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: Popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/Popup.cs) · [Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)
