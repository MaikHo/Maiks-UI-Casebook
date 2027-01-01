# RadioButton: One choice per group

Use radio buttons for a short visible list where at most one option can be selected. Use [CheckBox](https://maikho.github.io/Maiks-UI-Casebook/en/controls/checkbox/) for independent choices.

## What defines a group? <!-- casebook:type-and-api -->

In Avalonia 12.2.1, a nonempty `GroupName` applies within the same presentation source, such as a window. Separate containers do not separate that named group. Without a name, Avalonia compares logical siblings under the same parent. A group can start without a selection. Clicking the selected option again does not clear it.

If you want to understand how the selection reaches the view model and comes back to the control, see [Binding: DataContext and TwoWay](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/).

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **RadioButton**. Select **Detailed** on the right to deselect **Compact** on the left. Click **Detailed** again and it stays selected. **Export preview** is independent. The two A/B rows work independently without a group name.

## Read these three files in order <!-- casebook:example -->

**View model:** The `PreviewDensity` enum stores one preview choice. `IsCompact` and `IsDetailed` project that choice as Boolean values. Only `true` means “select this option,” so automatically unchecking the old option does not erase the new choice.

{{code path="RadioChoiceViewModel.cs"}}

**View and DataContext:** The view creates the view model and assigns it to the `DataContext`. The `x:DataType` does not instantiate it.

{{code path="RadioChoiceView.axaml.cs"}}

**XAML:** The two bound options share a name even though they are in separate columns. The other named group and the A/B rows have no bindings; they demonstrate grouping only.

{{code path="RadioChoiceView.axaml"}}

[Project and run command](../../../examples/control-basics/README.md)

## Moving groups does not reconcile selections <!-- casebook:dynamic-group-selection -->

A `GroupName` describes membership, but changing it does not automatically normalize existing checked states. This matters when a dynamic interface combines options from separate groups. In the reviewed original sources, `RadioButton.OnGroupNameChanged` registers the member, while `RadioButtonGroupManager.Add` does not reset selections. Only an effective change of `IsChecked` to `true` initiates mutual deselection. Both files are byte-identical in 12.2.1 and 12.2.2.

| Action in the actual 12.2.1 headless test | A | B | C |
| --- | --- | --- | --- |
| Click A and B in separate groups | true | true | false |
| Move B to the group containing A and C | true | true | false |
| Click B again (already checked) | true | true | false |
| Click C (new checked transition) | false | false | true |
| Programmatically uncheck C | false | false | false |
| Click A | true | false | false |

For a domain-level single choice, store the selected value as an enum or unique ID in the view model, as in the sample above. When groups change dynamically, the application must explicitly decide which option remains valid, or whether no choice is valid. Clicking an already checked radio button does not repair inconsistent state after a group merge. This is not an authorization or database validation check.

The [headless probe](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) uses three separately instantiated radio buttons in one window and actual pointer clicks. The shipped sample and its dependencies are unchanged; native keyboard, screen-reader, 12.2.2 runtime, and dynamic data-binding behavior were not tested.

## Verification and limits <!-- casebook:verification -->

The headless check covers clicking, updating from the view model, clicking the selected option again, and named and unnamed groups. Native keyboard behavior and screen readers require separate tests. The sample is MIT-licensed and adds no packages or assets.

## Sources <!-- casebook:sources -->

- [RadioButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButton.cs)
- [RadioButtonGroupManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButtonGroupManager.cs)
- [Avalonia: RadioButton](https://docs.avaloniaui.net/controls/input/buttons/radiobutton)
- [RadioButton.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/RadioButton.cs)
- [RadioButtonGroupManager.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/RadioButtonGroupManager.cs)
