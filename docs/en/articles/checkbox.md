# CheckBox: yes, no, or not decided yet

A CheckBox lets someone make a choice. Add a third state only if “not decided yet” has a different meaning from “no”.

## Type and properties <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `CheckBox` inherits from `ToggleButton`. The type of `IsChecked` is `bool?`: `true` is checked, `false` is unchecked, and `null` is indeterminate. With `IsThreeState="True"`, clicks from unchecked go **no → yes → not decided → no** in this version. That is the order in the pinned `ToggleButton.Toggle()` implementation, even though the general guide describes the states in a different order. The default click cycle is binary when `IsThreeState` is false. Use a [ToggleSwitch](https://maikho.github.io/Maiks-UI-Casebook/en/controls/toggle-switch/) for an immediate on/off setting, not a pending decision.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` from the repository root and open **CheckBox**. The first check box starts at “No: leave the draft out.” Click three times and follow the text below it. The second check box toggles between checked and unchecked; it does not filter any real data.

## The three files in reading order <!-- casebook:example -->

**ViewModel:** `IncludeDraft` holds the decision. The separate `DecisionText` says what it means rather than relying on a check mark alone. Both properties raise notifications when the decision changes. There is no separate model because the example stores only this decision within the view.

{{code path="ReviewChoiceViewModel.cs"}}

**View and DataContext:** The view creates the ViewModel instance and sets it as the `DataContext`. The bindings look up properties on that instance.

{{code path="ReviewChoiceView.axaml.cs"}}

**XAML:** `TwoWay` sends clicks to the ViewModel and shows changes from it. `x:DataType` tells the binding compiler what to check; it does not create the instance. The other CheckBox deliberately has no binding.

{{code path="ReviewChoiceView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification <!-- casebook:verification -->

The headless test clicks both controls in the actual view and checks the states, the ViewModel update, and the return path to the view. It does not check the appearance of a native window or screen reader announcements. Original MIT example; no new dependencies or assets.

## Sources <!-- casebook:sources -->

- [CheckBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CheckBox.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
- [Avalonia guide: CheckBox](https://docs.avaloniaui.net/controls/input/selectors/checkbox)
