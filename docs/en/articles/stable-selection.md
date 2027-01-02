# Preserve a list selection after reloading

Two rows can look the same. In this list both are called **Review**. Reloading changes both the order and the objects. The stable item ID tells the view which **new** object should be selected, if it is still present.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/stable-selection` and select the second row. The detail says **Original export**. Click **Reload both**: that row moves to the top, stays selected, and displays **Updated export**. Click **Reload without export**: the row disappears and both the selection and detail are cleared.

## Read the files in order <!-- casebook:example -->

**Model:** `SelectionItem` keeps the stable ID separate from the display name and detail text. IDs must be unique within the list; display names may repeat.

{{code path="SelectionItem.cs"}}

**ViewModel:** It saves the selected ID before replacing the list. It looks for that ID in the new objects and assigns the matching list and selection state before the first notification. It reasserts the selection after `Items` because a bound view may send feedback during that notification. If the ID is missing, `Selected` becomes `null`. The old position and the old object would both be unreliable.

{{code path="SelectionViewModel.cs"}}

**View code:** The window assigns the ViewModel to the `DataContext`. The two buttons invoke the same reload logic with different fixture data.

{{code path="MainWindow.axaml.cs"}}

**XAML:** `ItemsSource` supplies the list. `SelectedItem` carries a user's selection to the ViewModel and the restored selection back to the control.

{{code path="MainWindow.axaml"}}

[Complete project and run command](../../../examples/stable-selection/README.md)

## Value equality is not object identity <!-- casebook:record-identity -->

After **Reload both**, click the same button again. The detail remains **Updated export** because the values are equal. Yet Reload creates new SelectionItem records. The stable item ID identifies *which row* should be selected. Equals asks *whether the record values are equal*. ReferenceEquals asks *whether the references identify the same object*.

| Step | Selection and object in the tested sample |
| --- | --- |
| First Reload both | New export instance; new detail text. |
| Second Reload both | Equal record values, but a new instance in Items, Selected and ListBox.SelectedItem. |
| Reload without export | No selection and no stale detail. |
| Reload both afterwards | Export returns, but is not selected automatically. |

The Selected setter deliberately uses ReferenceEquals rather than Equals. Otherwise, a value-equal replacement can skip the actual assignment even though the old object no longer belongs to Items. This matters when using or testing a ViewModel without a view. Reasserting notifications after ItemsSource changes addresses binding order; it cannot replace a correct assignment.

The original Avalonia 12.2.1 Headless probe checks all four reload actions via the buttons and two reloads of an independent ViewModel. In a local counterexample, changing only its setter to Equals made the independent ViewModel assertion fail while the preceding UI assertions passed. TwoWay feedback from the view can therefore conceal a ViewModel defect in this observed sequence. The unchanged ReferenceEquals setter remains responsible for ordinary selection assignments. The later reload revision sets the matching model state before the first notification (see below). This does not guarantee equivalent behavior for all selection models, delayed bindings or platforms.

[C# verification program](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/stable-selection-headless/Program.cs)

## Consistent state during the first Items notification <!-- casebook:reload-notification -->

A correct final list selection is insufficient if another synchronous observer handles `PropertyChanged(nameof(Items))` and immediately computes details or available actions. Before the correction, the ViewModel replaced and announced the list while `Selected` still referred to the old record. The new test failed at exactly that notification, after the existing UI checks had passed.

| Observation during the Items event without a view | Current selection | Detail |
| --- | --- | --- |
| First Reload both | New export instance from Items[0] | Updated export |
| Second Reload both | Another new, value-equal export instance from Items[0] | Updated export |
| Reload without export | null | No item selected. |

The current `Reload` calculates the restored selection and assigns its field before announcing `Items`. The independent observer can now read the matching values immediately. The selection is then reasserted through the normal setter and the final notifications are raised. The four existing bound UI sequences continue to pass.

This is not an atomic transaction across all Avalonia bindings: for example, a view may synchronously feed back selection changes during an ItemsSource change. In a larger application, external actions should wait for an explicitly defined reload completion. This test checks the three synchronous model observations without a view and the four existing UI final states separately. Concurrent or reentrant reloads, persistence and native interaction have not been tested.

## Verification and limits <!-- casebook:verification -->

[Compare: deliberately reset selection when filtering](https://maikho.github.io/Maiks-UI-Casebook/en/examples/work-queue/#filter-checks)

The Headless probe checks both reload outcomes and the selection and detail bindings. The data is synthetic and in memory. No network, database, native interaction or screen reader testing.

## Source <!-- casebook:sources -->

[Avalonia 12.2.1: SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)

[Avalonia 12.2.2: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
