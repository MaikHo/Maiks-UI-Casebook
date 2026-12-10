# ComboBox: Select a profile and show its details

Each output profile has an ID, a name, and a description. The list only needs to display the name, but the ComboBox should give the ViewModel the entire selected object.

## Expected result <!-- casebook:expected-result -->

Open the **Output Profile** tab in the sample app. The box initially shows “Choose a profile”, with “No output profile selected.” below it. Select **Print**. The box shows “Print” and the line below reads “print: Full-resolution output for printing.” The sample does not print anything.

## Where the state lives <!-- casebook:state -->

`Profiles` holds the available objects. `SelectedProfile` holds the selected object or `null`. `Detail` derives the display text from that selection, so the setter raises notifications for both `SelectedProfile` and `Detail`.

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

## Provenance and verification <!-- casebook:verification -->

Original MIT sample code, no copied assets and no new packages. Avalonia 12.2.1 and .NET 10. The headless program checks the unselected state, keyboard selection from the open list, the visible name and details, and clearing the selection from the ViewModel. A native window and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [ComboBox source for keyboard input and presentation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ComboBox.cs)
- [Avalonia Docs: ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox)
