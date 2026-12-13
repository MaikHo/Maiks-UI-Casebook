# ToolTip: Keep essential information visible without hovering

The tab always displays **Preview format: text only**. The tooltip only adds that no file is written. Opening the hint does not run the preview; clicking the button does.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **ToolTip** tab. Hover over **Open preview**, pause, then move the pointer away. The hint disappears, but the preview format remains visible. You can also focus and activate the button with the keyboard.

## Files in reading order <!-- casebook:example -->

`PreviewTipView.axaml` attaches `ToolTip.Tip` to the button. The object assigned to it is a `TextBlock` that becomes popup content when the tooltip opens. A separate `TextBlock` in the view displays the preview format. `Placement` is another attached property on the button; `ShowDelay` sets the pointer delay in milliseconds.

{{code path="PreviewTipView.axaml" region="preview-tip-view"}}

`PreviewTipView.axaml.cs` updates the temporary result only on a click. There is no data to persist and no DataContext is needed.

{{code path="PreviewTipView.axaml.cs" region="preview-tip-action"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless example checks opening and closing through `ToolTip.IsOpen`, the hint text, the visible status, and the separate button click. This does not test hover delay, native placement, touch, or screen readers. Essential information therefore stays in normal view content. `ToolTip.ShowOnDisabled` defaults to false in 12.2.1; the example does not change it.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ToolTip properties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L20-L82) · [Opening and closing the popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L377-L489) · [Property system](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/property-system/)
