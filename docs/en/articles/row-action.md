# Row action: pass the clicked item to the command

Both items are named `Review`. Selection and the action are different: selection highlights a row, but its button must pass the item belonging to **that row**.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Row Action**. Select the first row, then click **Preview** in the second row. The result below the list is `B-02`, not `A-01`. The command only displays an ID; it saves and deletes nothing.

## Files in reading order <!-- casebook:example -->

**Model:** A `ReviewRow` has its own ID and a title. Titles can repeat.

{{code path="ReviewRow.cs"}}

**ViewModel:** It provides the list and one command for all rows. The command expects a `ReviewRow` object and displays its ID.

{{code path="RowActionViewModel.cs"}}

**View code:** The constructor supplies the view model as the view's `DataContext`.

{{code path="RowActionView.axaml.cs"}}

**XAML:** Inside the `DataTemplate`, the local `DataContext` is a `ReviewRow`. The `Command` binding reaches the ancestor `ListBox` and reads its view model. `CommandParameter="{Binding .}"` instead passes the current row, not `SelectedItem`. `x:DataType` declares the type used to check bindings.

{{code path="RowActionView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless probe selects the first row, checks the second button's command and parameter, then clicks that button. Binding the parameter to the selection must fail before the click even if clicking would change the selection. Native interaction, touch and screen readers are untested.

[List selection by ID](https://maikho.github.io/Maiks-UI-Casebook/en/examples/stable-selection/) · [Binding fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## Sources <!-- casebook:sources -->

[Avalonia: Commands on ListBox items](https://docs.avaloniaui.net/docs/how-to/listbox-how-to#commands-on-listbox-items) · [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
