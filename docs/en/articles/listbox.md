# ListBox: display and select items

Choose a ListBox when displaying items is not enough and the user also needs to select them.

## Type and API <!-- casebook:type-and-api -->

ListBox derives from SelectingItemsControl. ItemsSource supplies the items. In single-select mode, SelectedItem binds the chosen item to the ViewModel; SelectionMode controls the permitted selection.

## Keep data and selection separate <!-- casebook:items-and-selection -->

ItemsSource is the list, not the chosen item. Bind that choice separately. For multiple selection, plan for multiple selected values rather than a single SelectedItem property.

## Layout and large lists <!-- casebook:layout -->

Avalonia 12.2.1 uses a VirtualizingStackPanel by default. If replacing ItemsPanel or the control template, recheck scrolling and virtualization with realistic data.

## Expected result <!-- casebook:expected-result -->

The sample shows three sizes: Small, Medium, and Large. Select Medium and the text below the list becomes “Medium”. With no selection, it reads “No selection”.

## Example: bind the selection <!-- casebook:example -->

Model: Each Option object is one row in the list. This sample needs only its Label, for example “Medium”.

{{code path="Option.cs"}}

ViewModel: Options contains three Option objects. SelectedOption holds just the current selection. SelectedLabel returns the name or “No selection”. PropertyChanged updates the text when the selection changes.

{{code path="MainWindowViewModel.cs"}}

View code: Create the ViewModel and assign it to the window’s DataContext. That is where the ListBox reads its bindings. The XAML x:DataType checks types; it doesn't create an object.

{{code path="MainWindow.axaml.cs"}}

View: ItemsSource supplies the list. Each DataTemplate has one Option as its data context, so it binds directly to Label. SelectedItem writes back to the ViewModel. The text below shows the current selection.

{{code path="MainWindow.axaml"}}

[Complete project and run command](../../../examples/listbox-selection/README.md)

## Verification <!-- casebook:verification -->

The standalone sample pins Avalonia 12.2.1. The build and Linux headless test check the initial state, selection in both directions, and clearing the selection. No native window test was run.

## Sources <!-- casebook:sources -->

- [ListBox.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L20-L72>)
- [ListBox template lookup](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L155-L164>)
- [Avalonia ListBox reference](<https://docs.avaloniaui.net/controls/data-display/collections/listbox>)
