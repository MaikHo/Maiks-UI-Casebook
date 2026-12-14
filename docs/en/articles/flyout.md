# Flyout: Attach extra content directly to a button

When a button only needs to open a small preview, you do not have to set `Popup.IsOpen` yourself. The button opens the flyout you assign to it in XAML.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **Flyout** tab. Select **Show preview**. The flyout shows a short note without leaving the view or saving anything.

## Files in reading order <!-- casebook:example -->

In `PreviewFlyoutView.axaml`, the `Flyout` is assigned to `Button.Flyout`. The `TextBlock` is the flyout content, not the button content, so the button still reads **Show preview**. When clicked, Avalonia opens the flyout at that button. There is no separate click handler, model, or view model in this example.

{{code path="PreviewFlyoutView.axaml" region="preview-flyout-view"}}

A [Popup](https://maikho.github.io/Maiks-UI-Casebook/en/controls/popup/) fits when the view should control the open state and target itself. Use a `MenuFlyout` for menu items rather than arbitrary content.

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check covers the assigned content, the initially closed state, opening through a click, and closing with `Hide()`. It does not test an outside click, native placement, touch, or screen readers.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: Flyout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Flyouts/Flyout.cs) · [Button](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
