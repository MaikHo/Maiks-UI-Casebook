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

## Verification and limits <!-- casebook:verification -->

The headless test sends the Avalonia context request and checks menu state, cancelled opening, and both routes to the preview. The pinned source shows that the context request goes through `Opening`, while `ContextMenu.Open(owner)` does not. A display rule is no substitute for checks within the action. Native mouse, keyboard, touch and screen reader behavior are outside the headless test.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ContextRequested](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L419-L432) · [Open](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L248-L265) · [MenuItem](https://maikho.github.io/Maiks-UI-Casebook/en/controls/menu-item/)
