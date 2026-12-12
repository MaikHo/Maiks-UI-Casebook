# SplitView: Open a tools pane beside a preview

A collapsible tools pane and a preview have different jobs. A `SplitView` keeps them in one layout without replacing the main content when the pane opens.

## Properties and state <!-- casebook:type-and-api -->

`Pane` holds the side pane; the regular content is the preview. `PanePlacement` chooses the side, and `OpenPaneLength` sets its open size. In `Inline` mode the open pane takes space beside the content. In `Overlay` it sits on top. The example verifies only `Inline`. The guide lists `IsPaneOpen=true` as the default, but the pinned Avalonia 12.2.1 source registers `false`. The example sets the starting state explicitly through the view model.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **SplitView**. **Preview abc-017** is visible immediately. **Tools** opens and closes the **Preview tools** pane without changing the preview text.

## Where each excerpt belongs <!-- casebook:example -->

**View model:** `ToolsOpen` stores presentation state and notifies the view when it changes. This example does not need a domain model.

{{code path="ToolPaneViewModel.cs" region="pane-state"}}

**View and DataContext:** The constructor supplies the actual view-model instance. XAML's `x:DataType` checks the binding type without constructing that instance.

{{code path="ToolPaneView.axaml.cs" region="create-viewmodel"}}

**XAML:** The toggle sits outside the pane so it remains available when the pane closes. Both `IsChecked` and `IsPaneOpen` bind explicitly in both directions. The preview is outside `SplitView.Pane`.

{{code path="ToolPaneView.axaml" region="split-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

[Binding fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

Linux headless checks the closed start, actual toggle action, preserved preview text and how a change to `IsPaneOpen` reaches the view model and toggle. Native input, touch, screen readers and overlay mode were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia guide: SplitView](https://docs.avaloniaui.net/controls/layout/containers/splitview)
- [Avalonia 12.2.1: SplitView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitView/SplitView.cs)
