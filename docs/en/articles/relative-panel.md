# RelativePanel: Place a control next to a named sibling

The three direct children form a small status panel: a heading at the top left, a status below it, and an action to the right of that status.

## What defines the relationship? <!-- casebook:type-and-api -->

`RelativePanel.Below="HeaderBlock"` belongs to the status, not to the heading. The value identifies the heading by its `x:Name`. `RightOf` puts the action's left edge against the status's right edge. `AlignTopWith` makes both start on the same row. The children are siblings in this panel; a control nested inside a sibling is not a replacement for that relationship. Use a Grid instead when rows and columns should be explicit. A child cannot be positioned relative to itself, and a chain of requirements must not form a circle.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **RelativePanel**. The status starts 30 device-independent pixels below the top; the action starts 100 pixels to its right from the panel's left edge. The action is a layout example, not a wired command.

## Where do the files go? <!-- casebook:example -->

`RelativeStatusView.axaml` sets the panel and named children. There is no data binding, so no ViewModel is needed.

{{code path="RelativeStatusView.axaml" region="relative-status"}}

`RelativeStatusView.axaml.cs` loads the XAML, and `Program.cs` instantiates the view in the demo tab.

{{code path="RelativeStatusView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless test is designed to check the bounds of all three controls. Removing `RightOf` should fail the action position assertion. See the linked pull request for actual checks. Native rendering, touch, and screen readers are not covered by this test.

[Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

## Source <!-- casebook:sources -->

Avalonia 12.2.1: [RelativePanel layout graph](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RelativePanel.cs#L33-L85), [control documentation](https://docs.avaloniaui.net/controls/layout/panels/relativepanel).
