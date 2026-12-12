# ItemsControl: Display a collection without selection

Display two status cards: **Build / Passed** and **Review / Pending**. The cards can wrap in a narrower window. They are for display only. Choose a **ListBox** when the user needs to select an item.

## Which property does what? <!-- casebook:type-and-api -->

`ItemsSource` supplies the objects. `ItemTemplate` describes one card. `ItemsPanel` arranges the rendered cards. In this example a `WrapPanel` places them side by side and starts a new row when space runs out.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ItemsControl**. The two cards show different titles and details. The view model has no selection state.

## Where each snippet belongs <!-- casebook:example -->

`NoticeListViewModel.cs` supplies the collection and its two sample objects. Each object holds a title and a detail.

{{code path="NoticeListViewModel.cs" region="notice-data"}}

`NoticeListView.axaml.cs` sets the view's `DataContext`. Without it, the `Notices` binding used here would have no source.

{{code path="NoticeListView.axaml.cs" region="view-context"}}

`NoticeListView.axaml` binds the collection on the control. **Inside** the `DataTemplate`, the context is one `Notice`, not the overall view model. The bindings there use `Title` and `Detail` directly.

{{code path="NoticeListView.axaml" region="items-template"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check reads all four rendered texts from the visual tree. Replacing both bound titles with the same literal in the template must make the assertion fail. This check says nothing about native rendering, screen readers, wrap width, or virtualisation.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/) · [ListBox with selection](https://maikho.github.io/Maiks-UI-Casebook/en/controls/listbox/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [ItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs) · [SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs).
