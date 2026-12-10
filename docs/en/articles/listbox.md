# ListBox: display and select items

Choose a ListBox when displaying items is not enough and the user also needs to select them.

## Type and API <!-- casebook:type-and-api -->

ListBox derives from SelectingItemsControl. ItemsSource supplies the items. In single-select mode, SelectedItem binds the chosen item to the ViewModel; SelectionMode controls the permitted selection.

## Data item, container and appearance <!-- casebook:containers -->

ListBox inherits from SelectingItemsControl, then ItemsControl and TemplatedControl. An option object is the data value; ListBoxItem is the selection container. The `:selected` and `:pressed` pseudoclasses belong to the ListBoxItem, not the model. The DataTemplate renders the content; a ListBoxItem style renders the container. Selection in the view model remains independent of the selected item’s color.

## Choose where to customize <!-- casebook:customize -->

Change ItemTemplate for content, the container style for selection or focus, and ItemsPanel only when the arrangement needs to change. A custom ControlTemplate replaces the outer list. When ListBox applies it, it looks for an IScrollable named PART_ScrollViewer. Without it, the public Scroll reference is null. That does not prove that no scrolling is possible. Replacing the default panel does not automatically preserve its virtualization.

## Keep data and selection separate <!-- casebook:items-and-selection -->

ItemsSource is the list, not the chosen item. Bind that choice separately. For multiple selection, plan for multiple selected values rather than a single SelectedItem property.

Use a ListBox when the choices should stay visible. If the list should appear only when opened, see the [ComboBox example](https://maikho.github.io/Maiks-UI-Casebook/en/examples/profile-selection/#state). For single selection, the binding pattern still uses `ItemsSource` and `SelectedItem`. For multiple selections, the ViewModel needs a collection rather than just a `SelectedItem` property.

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

The standalone sample pins Avalonia 12.2.1. The build and Linux headless test check the initial state, selection in both directions, and clearing the selection. The tests also check the realized ListBoxItem and its IsSelected and :selected state when selecting, switching and clearing. Large lists, alternate themes and native windows are not covered.

## Sources <!-- casebook:sources -->

- [ListBox.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L20-L72>)
- [ListBox template lookup](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L155-L164>)
- [Avalonia ListBox reference](<https://docs.avaloniaui.net/controls/data-display/collections/listbox>)
- [ListBoxItem: container, IsSelected and pseudoclasses](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBoxItem.cs#L12-L43>)
- [SelectingItemsControl](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs#L25-L53>)
- [ItemsControl](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs>)
- [ListBox: PART_ScrollViewer](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L159-L164>)
- [SelectableMixin](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Mixins/SelectableMixin.cs#L28-L54>)
