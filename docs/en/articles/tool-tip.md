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

## Distinguish cancellation, Closing and the popup host <!-- casebook:tooltip-lifecycle -->

`ToolTip.Tip` contains the hint. `ToolTip.IsOpen` represents its requested open state. `ToolTipOpening` and `ToolTipClosing` are direct routed events on the control carrying the hint, not on the ViewModel. To cancel opening, the handler sets `CancelRoutedEventArgs.Cancel = true`; `Handled = true` alone is not a cancellation signal. Activating the button still belongs to its own Click or Command.

When diagnosing an event log, check the package version:

| Observation | Avalonia 12.2.1 | Avalonia 12.2.2 |
| --- | --- | --- |
| `ToolTipClosing` immediately after `ToolTipOpening` | Can occur during the internal `Close()` before opening: it still checks the requested `IsOpen` value. | `Close()` checks whether the internal popup is already open. |
| Explicit close with `ToolTip.SetIsOpen(control, false)` | The control reference is cleared before `Close()`; the Closing event can be missing. | The reference is retained until after `Close()`. The new upstream test expects Closing only when closing. |
| `ToolTip.ShouldUseOverlayLayer` is unset | A local binding of the internal popup to the ToolTip default can override the popup style. | If the property is set, its effective value is used; otherwise the local popup value is cleared. Its style can take effect again. |

`ToolTipClosing` is a notification, not a cancellable confirmation dialog. Important business actions (such as saving or confirming) should therefore not depend on this event sequence. Diagnose `Opening`, `Closing`, the `IsOpen` value and actual visibility separately. In an overlay, the hint is inside the parent window; `ShouldUseOverlayLayer = false` does not guarantee a separate native window: `Popup` chooses its host according to the platform. A change in host selection is evidenced for the next opening, not for switching an already open popup.

The 12.2.2 upstream tests distinguish event timing, popup styles, explicitly assigned attached properties and clearing those properties between openings. The local example stays on 12.2.1; here we test `Cancel` versus `Handled`, not the 12.2.2 correction or native overlay rendering.

## Verification and limits <!-- casebook:verification -->

The headless example checks opening and closing through `ToolTip.IsOpen`, the hint text, the visible status, `Cancel` versus `Handled` on opening, and the separate button click. This does not test hover delay, native placement, touch, or screen readers. Essential information therefore stays in normal view content. `ToolTip.ShowOnDisabled` defaults to false in 12.2.1; the example does not change it.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ToolTip properties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L20-L82) · [Opening and closing the popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L377-L489) · [Property system](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/property-system/)

Further upstream evidence: [12.2.1: cancellation, Open and Close](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L377-L483) · [12.2.2: IsOpenChanged](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ToolTip.cs#L378-L417) · [12.2.2: Open, overlay and Close](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ToolTip.cs#L430-L497) · [Upstream Closing and Cancel tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/ToolTipTests.cs#L662-L704) · [Upstream overlay and style tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/ToolTipTests.cs#L81-L184) · [Popup host selection](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/OverlayPopupHost.cs#L169-L183).
