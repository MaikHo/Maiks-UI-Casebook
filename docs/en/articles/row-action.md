# Row action: pass the clicked item to the command

Both items are named `Review`. Selection and the action are different: selection highlights a row, but its button must pass the item belonging to **that row**.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Row Action**. Select the first row, then click **Preview** in the second row. The result below the list is `B-02`, not `A-01`. The command only displays an ID; it saves and deletes nothing.

## Files in reading order <!-- casebook:example -->

**Model:** A `ReviewRow` has its own ID and a title. Titles can repeat.

{{code path="ReviewRow.cs"}}

**ViewModel:** It provides the list and one command for all rows. The command expects an actual `ReviewRow` instance belonging to this fixed list and displays its ID. Both `CanExecute` and `Execute` check the same membership rule. A foreign object of the correct type is not sufficient.

{{code path="RowActionViewModel.cs"}}

**View code:** The constructor supplies the view model as the view's `DataContext`.

{{code path="RowActionView.axaml.cs"}}

**XAML:** Inside the `DataTemplate`, the local `DataContext` is a `ReviewRow`. The `Command` binding reaches the ancestor `ListBox` and reads its view model. `CommandParameter="{Binding .}"` instead passes the current row, not `SelectedItem`. `x:DataType` declares the type used to check bindings.

{{code path="RowActionView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## A correctly typed parameter is not automatically a list member <!-- casebook:command-member -->

A command can also be called directly from C#. A disabled button alone is not a business-rule check. This example only permits previewing an object owned by its list. Membership is checked with `ReferenceEquals`; two value-equal C# records are not sufficient.

Another distinction matters: when a button receives a value-equal but different record as its parameter, its effective property can change without an ordinary value-change notification. In the pinned source, `EffectiveValue<T>` compares values using `EqualityComparer<T>.Default.Equals` but stores the new value regardless. The button updates its cached command state on a parameter-change notification or `CanExecuteChanged`. On click it checks the current parameter again.

| Verified parameter | CanExecute | Visible button / business result |
| --- | --- | --- |
| null or wrong type | false | disabled; no preview |
| Foreign ID | false | disabled; no preview |
| Foreign value-equal record after another invalid value | false | disabled; no preview |
| Switch from value-equal invalid record to owned record | true | button remained previously disabled |
| null, then owned record | true | button active again; preview B-02 |
| Switch from owned record to value-equal foreign record | false | button remained previously enabled; click and direct Execute reject |

The last two value-equal replacements are an explicit Headless diagnostic using `SetCurrentValue`, not advice to modify regular item templates that way. In the normal example, the list objects remain stable. Dynamic lists should explicitly refresh command state when membership changes (for instance through `CanExecuteChanged`); persistent business objects may instead need a validated ID/revision model. Do not substitute UI state for access control or authorization.

## Verification and limits <!-- casebook:verification -->

The headless probe selects the first row, checks the second button's command and parameter, then clicks that button. Binding the parameter to the selection must fail before the click even if clicking would change the selection. The new regression assertions failed with the original command for both CanExecute and direct Execute. With the membership guard, four invalid types/instances, both value-equal replacements, re-enabling, valid pointer clicks and direct calls were verified in locked Fluent Headless 12.2.1. Four pinned original files (Button, EffectiveValue and ValueStore) in 12.2.1/12.2.2 are byte-identical; 12.2.2 runtime, native interaction, touch and screen readers are untested. No new delivered dependency. [Verification issue #422](https://github.com/MaikHo/Maiks-UI-Casebook/issues/422).

[List selection by ID](https://maikho.github.io/Maiks-UI-Casebook/en/examples/stable-selection/) · [Binding fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## Sources <!-- casebook:sources -->

[Avalonia: Commands on ListBox items](https://docs.avaloniaui.net/docs/how-to/listbox-how-to#commands-on-listbox-items) · [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)

- [Avalonia 12.2.1: EffectiveValue.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue.cs)
- [Avalonia 12.2.1: EffectiveValue`1.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.1: ValueStore.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs)
- [Avalonia 12.2.2: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Button.cs)
- [Avalonia 12.2.2: EffectiveValue.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue.cs)
- [Avalonia 12.2.2: EffectiveValue`1.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.2: ValueStore.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/ValueStore.cs)
