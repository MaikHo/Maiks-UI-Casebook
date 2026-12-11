# Expander: Show and hide details

Use an Expander for supplementary information that should not always occupy space. The header stays visible when the content is collapsed.

## Properties and state <!-- casebook:type-and-api -->

`Header` labels the section. `IsExpanded` opens or closes it and uses two-way binding by default in Avalonia 12.2.1. The example declares `Mode=TwoWay` explicitly. `ExpandDirection` sets the opening direction; `Down` is the default. Styles can target the open state with `:expanded`.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **Expander** tab. **Connection details** is visible, but **Mode: offline** is initially hidden. Click the header to open the section. Focus the header and press Space to toggle it again.

## Where each snippet belongs <!-- casebook:example -->

**ViewModel:** The Boolean `ShowDetails` holds UI state only. `PropertyChanged` tells the binding about changes. This example does not need a separate domain model.

{{code path="DetailsViewModel.cs" region="expanded-state"}}

**View and DataContext:** The constructor creates the ViewModel for the XAML's `DataContext`. `x:DataType` only identifies the type for compiled binding.

{{code path="DetailsView.axaml.cs" region="create-viewmodel"}}

**XAML:** The text is the Expander's content. Clicking changes `IsExpanded` and writes it back through the binding; changing the ViewModel updates the same Expander.

{{code path="DetailsView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless test covers the initial state, header, ViewModel updates, Space and content visibility. Headless results do not replace native keyboard or screen-reader checks. Expanding saves nothing; collapsing is not access control.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: Expander.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Expander.cs)
- [Avalonia: Expander](https://docs.avaloniaui.net/controls/layout/containers/expander)
