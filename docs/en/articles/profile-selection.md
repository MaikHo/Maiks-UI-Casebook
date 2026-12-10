# ComboBox: Select a profile and show its details

Each output profile has an ID, a name, and a description. The list only needs to display the name, but the ComboBox should give the ViewModel the entire selected object.

## Expected result <!-- casebook:expected-result -->

Open the **Output Profile** tab in the sample app. The box initially shows “Choose a profile”, with “No output profile selected.” below it. Select **Print**. The box shows “Print” and the line below reads “print: Full-resolution output for printing.” The sample does not print anything.

## Where the state lives <!-- casebook:state -->

`Profiles` holds the available objects. `SelectedProfile` holds the selected object or `null`. `Detail` derives the display text from that selection, so the setter raises notifications for both `SelectedProfile` and `Detail`.

When closed, the ComboBox shows the current selection or the placeholder. If the choices should stay visible, see the [ListBox example](https://maikho.github.io/Maiks-UI-Casebook/en/controls/listbox/#items-and-selection). Both examples bind the list through `ItemsSource` and the selected object through `SelectedItem`. The controls present the choices differently; neither example implements multiple selection.

## Example: Wire up the model, ViewModel and view <!-- casebook:example -->

**Model (`OutputProfile.cs`):** The ID is for the application, the name is for picking an option, and the description is for the details.

{{code path="OutputProfile.cs"}}

**ViewModel (`ProfileSelectionViewModel.cs`):** It creates the sample data and owns the selection.

{{code path="ProfileSelectionViewModel.cs"}}

**View (`ProfileSelectionView.axaml.cs`):** The constructor creates the ViewModel and assigns it as the `DataContext`. The XAML `x:DataType` does not instantiate it.

{{code path="ProfileSelectionView.axaml.cs"}}

**XAML (`ProfileSelectionView.axaml`):** `ItemsSource` supplies the profiles and the TwoWay `SelectedItem` binding carries the whole selected profile. In the outer view `Detail` belongs to the ViewModel; inside the `DataTemplate`, `Name` belongs to a single `OutputProfile`. Binding only the name would lose direct access to the rest of the profile.

{{code path="ProfileSelectionView.axaml"}}

[Full runnable project and start command](../../../examples/control-basics/README.md)

## When the selection or details do not appear <!-- casebook:binding-checks -->

| What you see | Where to look first |
| --- | --- |
| The list is empty. | In `ProfileSelectionView.axaml.cs`, check that the displayed view gets a ViewModel instance as its `DataContext`. Then check `Profiles` in the ViewModel and `ItemsSource` in XAML. `x:DataType` lets the compiler check the binding path; it does not set the `DataContext`. |
| The list has items but their names are missing. | Inside the `DataTemplate`, each item is an `OutputProfile`. Bind `Name` from that model, not `Detail` from the ViewModel. |
| The ComboBox shows “Print”, but the ViewModel gets no matching selection. | In XAML, check the TwoWay binding on `SelectedItem` and set a breakpoint in the `SelectedProfile` setter. It expects an `OutputProfile` from the list or `null`, not a name or ID. |
| `SelectedProfile` changes, but the detail text stays the same. | In the setter, check for the separate `PropertyChanged` notification for `Detail`. The text block binds to `Detail`; notifying only for `SelectedProfile` does not update it here. |

As a quick check, set `SelectedProfile = null` in the ViewModel. In this example the placeholder and “No output profile selected.” should reappear. Check the list, the selected object, and the details separately.

## Provenance and verification <!-- casebook:verification -->

Original MIT sample code, no copied assets and no new packages. Avalonia 12.2.1 and .NET 10. The headless program checks the unselected state, keyboard selection from the open list, the visible name and details, and clearing the selection from the ViewModel. A native window and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [ComboBox source for keyboard input and presentation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ComboBox.cs)
- [Avalonia Docs: ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox)
- [Avalonia Docs: Compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)
