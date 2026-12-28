# ContextMenu: Opening is not an action

The context menu belongs to the purple card. Opening it does not change the counter. Only the **Preview** item or the visible **Open preview** button increments it.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ContextMenu**. Right-click the card to open the menu without starting a preview. Choose **Preview**. Clear **Offer the context menu** to prevent the next right-click from opening it. The visible button still works.

## Files in reading order <!-- casebook:example -->

`ContextPreviewView.axaml` attaches the menu to the `Border`. The menu item and visible button use the same click handler. There is no selection or separate data object.

{{code path="ContextPreviewView.axaml" region="context-preview-view"}}

`ContextPreviewView.axaml.cs` holds a temporary counter in the view. `Opening` governs whether a context request can display the menu. `OnPreview` is the separate action. A view model is not needed.

{{code path="ContextPreviewView.axaml.cs" region="context-preview-events"}}

[Complete example project](../../../examples/control-basics/README.md)

## Context menus through AutomationPeer: distinguish version and opening <!-- casebook:automation-show-menu -->

With assistive software, requesting a menu is not always a right-click. The public `AutomationPeer.ShowContextMenu()` delegates to the peer implementation. The actual `ControlAutomationPeer` path changed between 12.2.1 and 12.2.2:

| Version | Peer's opening path |
| --- | --- |
| 12.2.1 | Looks for a `ContextMenu` on the owner and its Control ancestors and calls `Open` directly. This path bypasses the `Opening` cancellation shown above. |
| 12.2.2 | Raises a `ContextRequested` routed event on the owner and returns its `Handled` value. The ordinary ContextMenu path honours opening cancellation again; the event path can also reach a ContextFlyout or an ancestor handler. |

Here `Handled` does not necessarily mean a menu is visible: a custom handler can mark the event handled without showing anything. In 12.2.2 the internal `HasContextMenu` only checks for a handler on the event route. It guarantees neither an existing menu nor that `Opening` currently permits it.

- **macOS 12.2.2:** `accessibilityPerformShowMenu` refuses execution for a disabled peer. An Expand/Collapse provider that offers a menu opens its dropdown first; otherwise the peer's `ShowContextMenu()` is called. In 12.2.1 the native selector was restricted to the Expand/Collapse menu path.
- **Linux (AT-SPI) 12.2.2:** A suitable control peer can offer the extra `show menu` action, which calls `ShowContextMenu()`. Given a valid action index, the AT-SPI action reports success after the call, regardless of the peer's boolean result. A successful accessibility action therefore does not prove that the opening rule allowed the menu to appear.

For the purple card, when manually testing a corresponding 12.2.2 application on the platform, request the menu using assistive software, verify that the counter is unchanged, and repeat with the offer disabled. Only choosing **Preview** should start the preview. A visible alternative action remains useful. Recognition of the peer and availability of the action depend on the accessibility tree and actual platform backend. The existing demo remains pinned to 12.2.1; this comparison is source analysis, not a native 12.2.2 test. The upstream regression tests demonstrate a menu, flyout, ancestor and custom handler; they were read here, not executed.

## Verification and limits <!-- casebook:verification -->

The headless test sends the Avalonia context request and checks menu state, cancelled opening, and both routes to the preview. The pinned source shows that the context request goes through `Opening`, while `ContextMenu.Open(owner)` does not. A display rule is no substitute for checks within the action. Native mouse, keyboard, touch and screen reader behavior are outside the headless test.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ContextRequested](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L419-L432) · [Open](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L248-L265) · [MenuItem](https://maikho.github.io/Maiks-UI-Casebook/en/controls/menu-item/)

[12.2.1 ControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L187-L203) · [12.2.2 ControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L188-L202) · [12.2.2 ContextMenu](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ContextMenu.cs#L419-L434) · [12.2.1 macOS](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/native/Avalonia.Native/src/OSX/automation.mm#L463-L468) · [12.2.2 macOS](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/native/Avalonia.Native/src/OSX/automation.mm#L487-L499) · [12.2.2 macOS selector](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/native/Avalonia.Native/src/OSX/automation.mm#L544-L548) · [12.2.2 AT-SPI action registration](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.cs#L91-L99) · [12.2.2 AT-SPI Action](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/Handlers/AtSpiActionHandler.cs#L76-L129) · [12.2.2 AT-SPI action list](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/Handlers/AtSpiActionHandler.cs#L162-L171) · [12.2.2 ControlAutomationPeerTests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/ControlAutomationPeerTests.cs#L345-L461)
