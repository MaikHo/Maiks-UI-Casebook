# ItemsControl: Display a collection without selection

Display two status cards: **Build / Passed** and **Review / Pending**. The cards can wrap in a narrower window. The cards are for display only; a separate button updates the review card. Choose a **ListBox** when the user needs to select an item.

## Which property does what? <!-- casebook:type-and-api -->

`ItemsSource` supplies the objects. `ItemTemplate` describes one card. `ItemsPanel` arranges the rendered cards. In this example a `WrapPanel` places them side by side and starts a new row when space runs out.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ItemsControl**. The two cards show different titles and details. Click **Approve review**: only Review changes to Approved. A second click changes nothing. The view model has no selection state.

## Where each snippet belongs <!-- casebook:example -->

`NoticeListViewModel.cs` supplies the collection and its two sample objects. Each immutable record holds a title and a detail. The private ObservableCollection owns the cards; the view binds to a ReadOnlyObservableCollection. The command created by the constructor replaces only the record at the fixed review position.

{{code path="NoticeListViewModel.cs" region="notice-data"}}

`NoticeListView.axaml.cs` sets the view's `DataContext`. Without it, the `Notices` binding used here would have no source.

{{code path="NoticeListView.axaml.cs" region="view-context"}}

`NoticeListView.axaml` binds the collection on the control. **Inside** the `DataTemplate`, the context is one `Notice`, not the overall view model. The bindings there use `Title` and `Detail` directly. The button is outside the ItemsControl and binds to the view model command.

{{code path="NoticeListView.axaml" region="items-template"}}

[Complete example project](../../../examples/control-basics/README.md)

## Practice: A data change is not yet a card update <!-- casebook:notice-replacement -->

An array is suitable for a fixed display. If a card should change after an action, the view also needs to learn about that change. In the original example, `Notices[1] = new Notice("Review", "Approved")` was tested after the cards were visible. The model contained Approved, but the rendered TextBlock detail remained Pending. Writing to the array did not send a CollectionChanged notification.

The corrected variant uses a private `ObservableCollection<Notice>` and exposes a `ReadOnlyObservableCollection<Notice>` that forwards its notifications. The button invokes ApproveReview, which creates a new immutable record using `with`. Replacement raises exactly one CollectionChanged event with action Replace, the old and new object and index 1. The template displays the new record without replacing the collection or requiring selection.

| State | Model detail | Visible review text | Replace events |
| --- | --- | --- | --- |
| Original array after replacement | Approved | Pending | none |
| Corrected initial state | Pending | Pending | 0 |
| First button click | Approved | Approved | 1 |
| Repeated button click | Approved | Approved | 1 |

The Build object remained identical and the old Review object remained Pending. The list still contains two entries. CollectionChanged describes changes to the collection, not arbitrary changes inside a mutable item. For mutable items the affected binding needs an appropriate PropertyChanged notification; alternatively replace the immutable record as shown here. A read-only collection alone does not make its elements immutable.

## Verification and limits <!-- casebook:verification -->

The headless check reads all four rendered texts from the visual tree. Replacing both bound titles with the same literal in the template must make the assertion fail. The red baseline check on the earlier model and corrected Linux Fluent Headless 12.2.1 run also check the actual button, command binding, record identity, Replace arguments, visible texts and the no-op repeat. The three Avalonia source files below are byte-identical between 12.2.1 and 12.2.2. The check does not cover native rendering, screen readers, wrap width, virtualisation, changing list order, background-thread mutation or 12.2.2 runtime.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/) · [ListBox with selection](https://maikho.github.io/Maiks-UI-Casebook/en/controls/listbox/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [ItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs) · [SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs).

- [Avalonia 12.2.1: ItemsSourceView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsSourceView.cs)
- [Avalonia 12.2.1: ItemCollection.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemCollection.cs)
- [Avalonia 12.2.2: ItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ItemsControl.cs)
- [Avalonia 12.2.2: ItemsSourceView.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ItemsSourceView.cs)
- [Avalonia 12.2.2: ItemCollection.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ItemCollection.cs)
- [.NET 10.0.15: ObservableCollection.cs](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.ObjectModel/src/System/Collections/ObjectModel/ObservableCollection.cs)
- [.NET 10.0.15: ReadOnlyObservableCollection.cs](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.ObjectModel/src/System/Collections/ObjectModel/ReadOnlyObservableCollection.cs)
