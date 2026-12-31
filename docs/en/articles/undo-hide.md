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

## Equal values are not membership <!-- casebook:owned-row-identity -->

Two independently constructed `UndoRow("B-02", "Review")` records compare equal by value. They are still different objects. A selection received from a stale refresh or another view model must not therefore be accepted merely because its fields match an item.

The previous implementation accepted any selection, then used `_rows.IndexOf(row)`. With a foreign but value-equal record, Hide removed the real collection member while Undo inserted the foreign instance. The displayed IDs and order looked correct, yet the original object was lost. This was reproduced directly on the unmodified view model, without relying on what a ListBox does with foreign selection.

| Attempt | Expected result in this example |
| --- | --- |
| Foreign equal record when nothing is selected | No selection, Hide and Undo remain disabled |
| Foreign equal record after a valid selection | Previous valid selection remains |
| Hide the actual second row | Its instance and index are saved; selection clears |
| Select the hidden instance before Undo | Rejected; it is no longer in the list |
| Undo once | Original instance returns at the same index |
| Select the restored instance | Hide is available again |

The fixed view model checks `ReferenceEquals` against its own current rows when assigning selection and when computing the removal index. The UI command state is useful feedback, but the operation itself still checks membership. This is a fixed-instance, in-memory example, not a general strategy for reloaded data: a reload by ID should first map a stable key to the new collection's canonical object.

## Verification and limits <!-- casebook:verification -->

The headless probe selects the second identically titled item in the rendered window and clicks both buttons. It checks the IDs, order, original instance, and disabled Undo button before and after the operation. Changing the insertion index must make the negative check fail. The additional locked Avalonia 12.2.1 Linux Headless run includes a separate ViewModel test (the original failed at the instance check) and an actual bound-view test of the disabled Hide button after a foreign assignment. This is a synchronous example; no concurrency, durable undo or native input is tested. The example runs in memory only: nothing is deleted or saved, and there is no timer or new dependency. Native interaction and screen readers are untested.

[Command on a row](https://maikho.github.io/Maiks-UI-Casebook/en/examples/row-action/) · [Preserve selection by ID](https://maikho.github.io/Maiks-UI-Casebook/en/examples/stable-selection/) · [Cancel an edit before saving](https://maikho.github.io/Maiks-UI-Casebook/en/examples/dialog-edit/)

## Sources <!-- casebook:sources -->

[Avalonia: ListBox](https://docs.avaloniaui.net/controls/data-display/collections/listbox) · [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)

[Microsoft: C# record equality](https://github.com/dotnet/docs/blob/2090bc3bcd15bfc5be7c54351d68e47468af4a55/docs/csharp/language-reference/builtin-types/record.md#value-equality) · [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
