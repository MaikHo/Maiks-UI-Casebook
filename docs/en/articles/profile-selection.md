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

## Separate SelectedItem, SelectedValue, and presentation <!-- casebook:selection-value-display -->

When loading saved settings, you may know only a profile ID. That is different from displaying its name or selecting a particular model object. The example above still binds the entire object through `SelectedItem`. The **separate headless diagnosis** below uses the same `OutputProfile` model with three synthetic objects and `SelectedValueBinding = new Binding(nameof(OutputProfile.Id))`.

- `SelectedItem` is the selected object; `SelectedIndex` is its position in the current list.
- `SelectedValueBinding` reads the `Id` key from that object. `SelectedValue` is the resulting value or an explicitly requested key. Without that binding, the selected value is the object itself.
- `ItemTemplate` presents the choices. `SelectionBoxItemTemplate` separately presents the closed, noneditable box and falls back to the effective item template without an override. `SelectionBoxItem` is presentation content, not the domain selection; a `ContentControl` is unwrapped to its content, and a direct control without a template can produce a rectangle with a VisualBrush.

| Action performed (Avalonia 12.2.1) | Actual state in the diagnosis |
| --- | --- |
| `SelectedValue = "shared"` with two objects sharing that ID | First object, index 0; closed box displays “ID: shared”. |
| `SelectedIndex = 1` | Second object, but the value remains “shared”. |
| Assign the unchanged value “shared” again | Second object stays selected; there is no new value change. |
| `SelectedValue = "unique"` | Third object, index 2. |
| `SelectedValue = "missing"` | Index -1, `SelectedItem` and `SelectionBoxItem` null; requested value remains “missing”. |
| Set “shared” again, then `SelectionBoxItemTemplate = null` | First object; closed box displays “First profile” using the item template. |
| `SelectedValue = null` | Index -1, object, value and presentation content null. |

**Diagnosis:** A nonempty value does not prove that an item is selected, and two rows with the same ID are ambiguous. Persist unique keys and verify the actual selected object (or index) after loading before performing an action. If only the closed-box label is wrong, inspect the two templates before changing the data source. A programmatic `FuncDataTemplate` must also tolerate null; the diagnosis hit the template callback on opening with no selection. That does not justify adding an artificial placeholder object to the model.

[Runnable test code in the existing headless project](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) (output “ComboBox value key, duplicate/missing match and selection-box presentation”). The seven steps were actually exercised using Avalonia 12.2.1 and the Fluent theme on Linux Headless. No claim about later framework versions, native input, editable ComboBox text, or screen-reader output.

## Restore a saved profile ID <!-- casebook:restore-profile-id -->

When startup settings contain only the ID, do not construct another profile object. `RestoreProfile(savedId)` looks for the exact key (`StringComparison.Ordinal`) in the fixed set of unique profiles and assigns the existing list instance to `SelectedProfile`. An unknown or empty ID clears the selection to `null`; no placeholder object or implicit first choice is introduced. With a dynamic data source, the application must ensure unique IDs and restore at the appropriate loading stage.

In the **Output Profile** tab, **Saved ID** is only a simulated setting. Clicking **Restore ID** forwards the text from the View to the ViewModel; file access and settings formats remain outside this example. The existing TwoWay `SelectedItem` binding displays the resolved object and `Detail`. The result is directly observable:

| ID in the field, then Restore ID | Selection index and detail display | Cumulative SelectedProfile changes |
| --- | --- | --- |
| print | 1, print: Full-resolution output for printing. | 1 |
| print (again) | 1, unchanged | 1 |
| missing | -1, No output profile selected. | 2 |
| preview | 0, preview: Quick preview at reduced resolution. | 3 |
| Preview | -1, No output profile selected. | 4 |
| print | 1, print: Full-resolution output for printing. | 5 |
| empty | -1, No output profile selected. | 6 |

The [runnable headless test](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) actually clicks the button and checks list identity, index, details and distinct change notifications. The name still comes from the item template. The original ComboBox and SelectingItemsControl files at tags 12.2.1 and 12.2.2 are byte-identical; only locked 12.2.1 Linux Fluent Headless was executed. No actual settings persistence, dynamic-list, native, 12.2.2 runtime or screen-reader verification.

## Provenance and verification <!-- casebook:verification -->

Original MIT sample code, no copied assets and no new packages. Avalonia 12.2.1 and .NET 10. The headless program checks the unselected state, keyboard selection from the open list, the visible name and details, and clearing the selection from the ViewModel. A native window and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [ComboBox source for keyboard input and presentation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ComboBox.cs)
- [Avalonia Docs: ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox)
- [Avalonia Docs: Compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)

- [SelectingItemsControl: value projection, first match and selection change](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Original SelectedValue tests](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/tests/Avalonia.Controls.UnitTests/Primitives/SelectingItemsControlTests_SelectedValue.cs)
- [Original ComboBox presentation tests](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/tests/Avalonia.Controls.UnitTests/ComboBoxTests.cs)

- [ComboBox 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ComboBox.cs)
- [SelectingItemsControl 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
