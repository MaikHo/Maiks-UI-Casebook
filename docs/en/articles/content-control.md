# ContentControl: Display a data object or an existing control

A `ContentControl` presents one content value through its control template. In this example the top note switches between **Draft note** and **Reviewed note**. The **Local example** border beneath it stays unchanged. A `DataTemplate` describes how to display the object at the top. The content at the bottom is already a visible control.

## Which property does what? <!-- casebook:type-and-api -->

`Content` holds the object or the control. `ContentTemplate` describes how to display the bound object. Inside the note template, the `DataContext` is the current `ContentNote`, not the view model of the whole view. The directly nested `Border` has no `ContentTemplate` in this example. There is no need to invent a data class just to display it.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **ContentControl**. Press **Next note** twice. The top line changes and returns to the draft. The bottom border stays unchanged.

## Where each snippet belongs <!-- casebook:example -->

`ContentChoiceViewModel.cs` holds the two data objects. The view model notifies the view when `Current` changes.

{{code path="ContentChoiceViewModel.cs" region="content-model"}}

`ContentChoiceView.axaml.cs` creates the view model, sets the `DataContext`, and forwards the click. It does not construct the note display in code.

{{code path="ContentChoiceView.axaml.cs" region="view-connection"}}

`ContentChoiceView.axaml` binds `Current` to `Content`. Inside the template, the `TextBlock` reads the note's `Message`.

{{code path="ContentChoiceView.axaml" region="bound-content"}}

The second snippet puts the existing `Border` directly into the control as its content.

{{code path="ContentChoiceView.axaml" region="direct-content"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check reads the visible text before and after the click and checks the identity of the directly embedded control. The negative control temporarily freezes the binding with `OneTime`: the view model changes but the expected display assertion must fail. No native rendering or screen-reader check.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [ContentControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs) and [ContentPresenter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Presenters/ContentPresenter.cs).
