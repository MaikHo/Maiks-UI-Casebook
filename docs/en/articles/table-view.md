# TableView: connect data rows and columns

When each row needs several fixed fields, `TableView` offers a read-only table with row selection. A plain [ListBox](https://maikho.github.io/Maiks-UI-Casebook/en/controls/listbox/#items-and-selection) is usually enough when each item needs only one label.

## Properties <!-- casebook:type-and-api -->

`ItemsSource` supplies whole row objects. `TableViewColumn.Binding` picks the value for one column; `CellTemplate` defines what its cell contains. Avalonia's implementation does not use the inherited `DisplayMemberBinding` or `ItemTemplate` for table cells. Selecting a row does not edit its values.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **TableView**. The two routes appear alongside their stages. Select the second row to see `South` below the table.

## Files in reading order <!-- casebook:example -->

**Model:** `ShippingRow` is a row with a route name and stage.

{{code path="ShippingRow.cs"}}

**ViewModel:** It creates the rows and stores the selection as a `ShippingRow`, not as text or a row number.

{{code path="ShippingTableViewModel.cs"}}

**View code:** The constructor supplies the view model as `DataContext`. `x:DataType` checks bindings; it does not instantiate the view model.

{{code path="ShippingTableView.axaml.cs"}}

**XAML:** The first column binds `Label` directly. The second renders `Stage` through a `CellTemplate`. `SelectedItem` passes the whole row to the view model.

{{code path="ShippingTableView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless probe checks both rows, the bound cell values and the selected typed object. It does not cover native interaction, touch, screen readers, sorting or inline editing. Original MIT example, no new packages.

## Source <!-- casebook:sources -->

[Avalonia 12.2.1: TableView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TableView.cs)
