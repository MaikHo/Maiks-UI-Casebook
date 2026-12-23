# TabControl: Tab header, selected object, and page content

The sample has two settings tabs: **General** and **Display**. A header names the tab, while the page shows its details. Both come from the same data object, but they are not the same text.

## Properties and selection <!-- casebook:type-and-api -->

`ItemsSource` supplies the data objects. `ItemTemplate` renders the headers; `ContentTemplate` renders the active page. With this binding, `SelectedItem` is the chosen `SettingsPage`, not the generated `TabItem` container. Avalonia 12.2.1 defaults to `AlwaysSelected` for `TabControl`. This example does not rely on an empty starting selection: its ViewModel explicitly selects **General**.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **TabControl** sample tab. Inside, **General** is selected and shows **Default workspace: Demo**. Switch to **Display** to see **Theme: System**, then back to **General** to see the first detail again. The example does not save settings.

## Where each snippet goes <!-- casebook:example -->

**Data object and ViewModel:** `SettingsPage` holds a tab title and detail. The ViewModel owns the list and notifies the view when `SelectedPage` changes. Bind the object rather than hard-coding tab positions in XAML.

{{code path="SettingsTabsViewModel.cs" region="page-state"}}

**View and DataContext:** The view creates the ViewModel for this example. This is how the outer XAML finds `Pages` and `SelectedPage`.

{{code path="SettingsTabsView.axaml.cs" region="wire-tabs"}}

**XAML:** Both templates receive a `SettingsPage` as their data context and read different properties. `Mode=TwoWay` sends header selections back to the ViewModel and applies selections made there.

{{code path="SettingsTabsView.axaml"}}

[Full sample project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

Headless checks covered the initial object and visible detail, a click on the second header that updates the ViewModel, and switching back from the ViewModel. The unselected page detail is not visible. Native windows, keyboard navigation, and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: TabControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TabControl.cs)

- Historical context, not a template to copy: [TabHeaderExample (Avalonia 0.10.7, 2021)](https://github.com/grokys/TabHeaderExample/blob/5604972ead91962ef05811ae9a9ef3723b4a2dba/MainWindow.axaml.cs) creates an explicit `TabItem` with a header object containing a title and image; the [application-level DataTemplate](https://github.com/grokys/TabHeaderExample/blob/5604972ead91962ef05811ae9a9ef3723b4a2dba/App.axaml) renders the header. This differs from the current `ItemsSource` sample above. No root license file or image rights verified; link only, no code or asset adopted.
