# Preserve a list selection after reloading

Two rows can look the same. In this list both are called **Review**. Reloading changes both the order and the objects. The stable item ID tells the view which **new** object should be selected, if it is still present.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/stable-selection` and select the second row. The detail says **Original export**. Click **Reload both**: that row moves to the top, stays selected, and displays **Updated export**. Click **Reload without export**: the row disappears and both the selection and detail are cleared.

## Read the files in order <!-- casebook:example -->

**Model:** `SelectionItem` keeps the stable ID separate from the display name and detail text. IDs must be unique within the list; display names may repeat.

{{code path="SelectionItem.cs"}}

**ViewModel:** It saves the selected ID before replacing the list. After announcing `Items`, it looks for that ID in the new objects and assigns `Selected`. If the ID is missing, `Selected` becomes `null`. The old position and the old object would both be unreliable.

{{code path="SelectionViewModel.cs"}}

**View code:** The window assigns the ViewModel to the `DataContext`. The two buttons invoke the same reload logic with different fixture data.

{{code path="MainWindow.axaml.cs"}}

**XAML:** `ItemsSource` supplies the list. `SelectedItem` carries a user's selection to the ViewModel and the restored selection back to the control.

{{code path="MainWindow.axaml"}}

[Complete project and run command](../../../examples/stable-selection/README.md)

## Verification and limits <!-- casebook:verification -->

[Compare: deliberately reset selection when filtering](https://maikho.github.io/Maiks-UI-Casebook/en/examples/work-queue/#filter-checks)

The Headless probe checks both reload outcomes and the selection and detail bindings. The data is synthetic and in memory. No network, database, native interaction or screen reader testing.

## Source <!-- casebook:sources -->

[Avalonia 12.2.1: SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
