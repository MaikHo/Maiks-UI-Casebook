# MenuFlyout: Offer menu actions from a button

Clicking **Preview actions** opens the menu without performing an action. Unlike a [Flyout](https://maikho.github.io/Maiks-UI-Casebook/en/controls/flyout/) for arbitrary content, a `MenuFlyout` displays menu items. A [ContextMenu](https://maikho.github.io/Maiks-UI-Casebook/en/controls/context-menu/) fits when the view handles a context request, such as a right-click.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **MenuFlyout** tab. Select **Preview actions** to see two choices. The text below does not change until you choose one. **Show detailed preview** changes it to **Detailed preview**.

## Files in reading order <!-- casebook:example -->

The view assigns the menu to `Button.Flyout`. The two declared `MenuItem` elements go into `Items`. For a data-driven list use `ItemsSource` instead, with an `ItemTemplate` where needed. The example does not mix those two input paths.

{{code path="PreviewMenuFlyoutView.axaml" region="preview-menu-flyout-view"}}

Each `Click` attribute names a method in the same view's code-behind. The method only updates the local preview text. This presentation state does not require a separate model or view model.

{{code path="PreviewMenuFlyoutView.axaml.cs" region="preview-menu-flyout-actions"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check opens the menu with a click, then raises the selected item's routed event. It does not show a native click on the overlay, keyboard navigation, touch, or screen-reader behavior.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: MenuFlyout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Flyouts/MenuFlyout.cs) · [Button](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
