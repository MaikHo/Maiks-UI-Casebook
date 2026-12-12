# TabStrip: select a tab and show its content separately

`TabStrip` shows tab headers but does not show the page below them. The [TabControl](https://maikho.github.io/Maiks-UI-Casebook/en/controls/tab-control/) handles both. Use `TabStrip` when you want to position the tab headers and the content area separately.

## Properties and selection <!-- casebook:type-and-api -->

The control lives in `Avalonia.Controls.Primitives`. `ItemsSource` supplies the list; `ItemTemplate` shows just the title of each data object. Selection refers to that object, not its generated `TabStripItem` container. Avalonia 12.2.1 defaults to `AlwaysSelected`. This example sets the starting selection explicitly and leaves content display to a separate `ContentControl`.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **TabStrip**. Under **Overview**, expect **Workspace: Demo**. Choosing **Checks** replaces it with **Pending checks: 2**. Both headers remain in place; only the text below them changes.

## Where each snippet goes <!-- casebook:example -->

**Data object and view model:** `StripSection` holds a title and summary. The view model holds the list and one shared selection, `ActiveSection`.

{{code path="SectionStripViewModel.cs" region="section-selection"}}

**View and DataContext:** The view creates the view model for this example. The strip and the content area can then bind to the same property.

{{code path="SectionStripView.axaml.cs" region="strip-context"}}

**XAML:** Clicking a tab sets `SelectedItem`. `Mode=TwoWay` writes the selected object back to the view model. The `ContentControl` reads that object and shows its `Summary` through its own template. Without the second binding, selection can work while the page remains empty.

{{code path="SectionStripView.axaml" region="strip-and-content"}}

[Complete example project](../../../examples/control-basics/README.md)

## Checks and limits <!-- casebook:verification -->

[Binding fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless test checks the initial selection, a click on **Checks**, the resulting visible content and a switch back from the view model. It does not cover native rendering, keyboard navigation or screen readers.

## Sources <!-- casebook:sources -->

Avalonia 12.2.1 sources: [TabStrip](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TabStrip.cs) and [Fluent template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/TabStrip.xaml).
