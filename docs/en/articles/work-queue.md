# Work queue: Filter a list without leaving stale details on screen

A list can filter correctly while the details panel still shows a hidden item. This example makes the transition between list, selection and details explicit and testable.

## Where the state lives <!-- casebook:state -->

The view model owns the two sample items, the filter and the selection. The details text is derived from the selection. The view consists of a check box, a list and a details panel. There is no database, network call or user-supplied work data.

## What happens when the filter changes <!-- casebook:filter-order -->

When the open-items filter changes, the view model deliberately clears the old selection and then notifies the view of the new list. That leaves no stale description. This example resets on **every** filter change. If an app should preserve selection, keep it by stable ID only when the item also belongs to the new list.

## Expected result <!-- casebook:expected-result -->

Open the Work Queue tab of the sample app. Select Inventory files to see its completed status. Enable Open items only to show open items only. The completed item disappears and the details panel reads No item selected. Review export remains visible and shows its own details when selected.

## Example: Connect the filter and details <!-- casebook:example -->

View model and model: This file holds the small dataset, the visible list and Selected. The OnlyOpen setter clears selection. The Selected setter also notifies the view of a Detail change.

{{code path="WorkQueueViewModel.cs"}}

View code: This file creates WorkQueueViewModel and assigns it as the DataContext. XAML does not create that object.

{{code path="WorkQueueView.axaml.cs"}}

View: Use TwoWay for the check box and list selection so that the view model receives both changes. The item template renders a single QueueItem; the details panel binds to the view model.

{{code path="WorkQueueView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## When the list and details disagree <!-- casebook:filter-checks -->

| What you see | Where to look first |
| --- | --- |
| The check box changes, but the list does not. | Check `OnlyOpen` in the view model first. If the value arrives, check the `VisibleItems` notification and the `ItemsSource` binding. Notifying only `OnlyOpen` does not tell this ListBox that the list changed. |
| The completed item disappears, but its details remain. | Check that the `OnlyOpen` setter resets the selection with `Selected = null`. The `Selected` setter must also notify the view that `Detail` changed. |
| The same item should remain selected after filtering. | That is a different rule from the one in this example. Look up the old item’s stable ID in the new list. Select the corresponding object only if it is still visible. The old list position may now refer to a different item. |

To see the difference in the existing sample, select **Inventory files**, enable the filter, select **Review export**, and disable the filter. The existing headless test checks cleared selection **and** cleared details when enabling the filter, then checks the restored list and cleared selection when disabling it. This example does not preserve selection by stable ID. The [ListBox reference](https://maikho.github.io/Maiks-UI-Casebook/en/controls/listbox/#items-and-selection) explains why the two bindings are separate.

## Origin and verification <!-- casebook:verification -->

An original implementation. RelayDesk inspired only the list-and-details idea; no source, styling or assets were copied. The project pins Avalonia 12.2.1 and .NET 10. The headless test project covers selection, changing details and toggling the filter in both directions. No native desktop test or published runnable preview.

## Sources <!-- casebook:sources -->

- [One-Shot gallery: RelayDesk](<https://github.com/AvaloniaUI/avalonia.oneshots/blob/3145e6fb6ddc148ce7ac2f0e690b5f3a179a403f/samples/api-client-webhook-inspector/README.md>)
- [Avalonia: ListBox](<https://docs.avaloniaui.net/controls/data-display/collections/listbox>)
- [License and source review](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/oneshot-quellenpruefung.md)
