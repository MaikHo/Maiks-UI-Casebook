# ToggleButton: Two states and three states

Both buttons start at `false`. One alternates between on and off, while the other can also be indeterminate.

## What do the properties do? <!-- casebook:type-and-api -->

`IsChecked` is a nullable Boolean: `true`, `false`, or `null`. With `IsThreeState="True"`, interaction cycles from `false` through `true → null → false`. Without three-state mode it cycles from `false` through `true → false`. An indeterminate UI state is not a business decision.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ToggleButton**. Click each button several times. The theme determines how each value is displayed.

## Where do the snippets belong? <!-- casebook:example -->

The initial values and captions live in `ToggleStatesView.axaml`. The controls own their own state here, so there is no ViewModel or DataContext.

{{code path="ToggleStatesView.axaml" region="toggle-states"}}

The constructor in `ToggleStatesView.axaml.cs` loads the XAML. The launcher creates the view when it builds the tabs. If the selection is needed outside the view, bind `IsChecked` to the property that owns it.

{{code path="ToggleStatesView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Linux headless test clicks through both sequences. It does not check the visual treatment of the indeterminate state, native keyboard input, touch, or screen readers.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [ToggleButton](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs).
