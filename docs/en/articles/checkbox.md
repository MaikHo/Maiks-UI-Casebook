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

## A binary click cycle is not value validation <!-- casebook:binary-null -->

In 12.2.1, `IsThreeState` controls the transition on click. It is not a rule that automatically coerces a previously set or bound `bool?` value to `false`. The two original files `CheckBox.cs` and `ToggleButton.cs` are byte-identical between 12.2.1 and 12.2.2. The runtime probe below uses 12.2.1 only.

| Action in the headless test | Control and ViewModel value | Pseudoclass / change |
| --- | --- | --- |
| Initial undecided state | `null` | `:indeterminate` |
| `IsThreeState = false` | `null` | No new `IsCheckedChanged` |
| First click | `false` | `:unchecked`, 1 change |
| Second click | `true` | `:checked`, 2 changes |
| Third click | `false` | 3 changes |
| ViewModel sets `null` again | `null` | `:indeterminate`, 4 changes |
| `IsThreeState = true` | `null` | No further change |

If an indeterminate value is invalid in your domain, use a suitable non-nullable ViewModel property or explicit validation or state conversion. Do not rely on the control setting. The test counts the routed `IsCheckedChanged` event at the control, not persistence operations or native accessibility events.

## Verification <!-- casebook:verification -->

The headless test clicks both controls in the actual view and checks the states, the ViewModel update, and the return path to the view. It does not check the appearance of a native window or screen reader announcements. Original MIT example; no new dependencies or assets.

## Sources <!-- casebook:sources -->

- [CheckBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CheckBox.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
- [CheckBox.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/CheckBox.cs)
- [ToggleButton.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ToggleButton.cs)
- [Avalonia guide: CheckBox](https://docs.avaloniaui.net/controls/input/selectors/checkbox)
