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

## Verification and limits <!-- casebook:verification -->

The headless check covers clicking, updating from the view model, clicking the selected option again, and named and unnamed groups. Native keyboard behavior and screen readers require separate tests. The sample is MIT-licensed and adds no packages or assets.

## Sources <!-- casebook:sources -->

- [RadioButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButton.cs)
- [RadioButtonGroupManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButtonGroupManager.cs)
- [Avalonia: RadioButton](https://docs.avaloniaui.net/controls/input/buttons/radiobutton)
