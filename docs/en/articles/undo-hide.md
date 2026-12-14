# Hide a list item and restore it once

A Cancel button is too late when an action is already visible. This example hides an item from the list only. **Undo** restores the last hidden item at its original position.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Undo Hide**. Both buttons start disabled. Select **B-02 Review**, not **A-01 Review**, and click **Hide selected**. Only A-01 and C-03 remain. Click **Undo hide**: B-02 returns between them and Undo is disabled again.

## Files in reading order <!-- casebook:example -->

**Data object:** The ID distinguishes the two entries titled `Review`. The title is for display, not identity.

{{code path="UndoRow.cs"}}

**View model:** The first command saves the selected object and its index before hiding it. The second reinserts the same instance and consumes the undo step. `CanExecuteChanged` tells the view to recheck whether the buttons are available. Hiding two rows in succession makes only the last change undoable.

{{code path="UndoHideViewModel.cs"}}

**View code:** The constructor creates the view model and supplies it as the `DataContext`.

{{code path="UndoHideView.axaml.cs"}}

**XAML:** The list displays `Rows`. The two-way `SelectedItem` binding reports selection to the view model and can clear it when an item is hidden. The `DataTemplate` renders one row. The buttons use commands from the view model, not the row.

{{code path="UndoHideView.axaml"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless probe selects the second identically titled item in the rendered window and clicks both buttons. It checks the IDs, order, original instance, and disabled Undo button before and after the operation. Changing the insertion index must make the negative check fail. The example runs in memory only: nothing is deleted or saved, and there is no timer or new dependency. Native interaction and screen readers are untested.

[Command on a row](https://maikho.github.io/Maiks-UI-Casebook/en/examples/row-action/) · [Preserve selection by ID](https://maikho.github.io/Maiks-UI-Casebook/en/examples/stable-selection/) · [Cancel an edit before saving](https://maikho.github.io/Maiks-UI-Casebook/en/examples/dialog-edit/)

## Sources <!-- casebook:sources -->

[Avalonia: ListBox](https://docs.avaloniaui.net/controls/data-display/collections/listbox) · [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
