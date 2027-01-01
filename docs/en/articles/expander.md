# Expander: Show and hide details

Use an Expander for supplementary information that should not always occupy space. The header stays visible when the content is collapsed.

## Properties and state <!-- casebook:type-and-api -->

`Header` labels the section. `IsExpanded` opens or closes it and uses two-way binding by default in Avalonia 12.2.1. The example declares `Mode=TwoWay` explicitly. `ExpandDirection` sets the opening direction; `Down` is the default. Styles can target the open state with `:expanded`.

## Vetoed changes and delayed events <!-- casebook:expander-event-order -->

A vetoed Expander change is not a completed action. Expanding and Collapsing are raised during coercion, when Avalonia validates the requested property value. If a handler sets `e.Cancel = true`, Expander returns the opposite value and raises a corrective property notification. The Fluent template binds its internal ToggleButton `ExpanderHeader.IsChecked` two-way to IsExpanded. After a veto, inspect the header and the ViewModel too; the existence of the binding does not guarantee all three values agree after every path.

In the existing example, all three values initially indicate expansion after successful keyboard input. For this diagnostic, we explicitly disable ContentTransition, register four event handlers and veto a collapse initiated by clicking the header. Our initial expectation that all three states would agree failed in the real test: IsExpanded and ShowDetails remained true, while the header's IsChecked was false. We then allow a collapse via SetCurrentValue, veto a programmatic expansion, and subsequently allow expansion. Finally, we set IsExpanded to false and then true without running Dispatcher jobs between them.

| Action | IsExpanded / ShowDetails / Header.IsChecked | Actual event trace |
| --- | --- | --- |
| Header click, collapse vetoed | true / true / false | Collapsing |
| SetCurrentValue(false), allowed | false / false / false | Collapsing ×3, Collapsed |
| SetCurrentValue(true), vetoed | false / false / false | Expanding |
| SetCurrentValue(true), allowed | true / true / true | Expanding ×4, Expanded |
| Rapid false → true, before Dispatcher | true / true / true | Collapsing ×4, Expanding ×4 |
| After Dispatcher | true / true / true | additionally Expanded ×2, no Collapsed |

Repeated coercion in this bound example is not a general event-count guarantee. Even without animation, Avalonia queues the completion events using Dispatcher.UIThread.Post; each callback reads the effective IsExpanded value when it runs. The rapid two-step change therefore produces two Expanded events, although the first request was a collapse.

Observe the effective IsExpanded value for UI state and inspect the binding endpoints after a veto. For domain approvals, use an explicit command with its own validation. In particular, do not attach saving or irreversible domain operations to the number of Expanded/Collapsed events. A custom synchronizing header or animation handling is outside this diagnostic. [Routed Events](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/routed-events/) also explains Handled and event routing.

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

The headless test covers the initial state, header, ViewModel updates, Space and content visibility. The existing Fluent 12.2.1 headless test additionally verifies the six states above with ContentTransition disabled. The original implementation and Fluent template are unchanged between 12.2.1 and 12.2.2; the latter was reviewed from source only here. No new delivered dependency. Headless results do not replace native keyboard, animation or screen-reader checks. Expanding saves nothing; collapsing is not access control.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: Expander.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Expander.cs)
- [Avalonia: Expander](https://docs.avaloniaui.net/controls/layout/containers/expander)

- [Expander 12.2.1: coercion, transitions, Dispatcher](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Expander.cs#L221-L339)
- [Fluent Expander 12.2.1: TemplateBinding](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/Expander.xaml#L230-L239)

- [Expander 12.2.2: coercion, transitions, Dispatcher](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Expander.cs#L221-L339)
- [Fluent Expander 12.2.2: TemplateBinding](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent/Controls/Expander.xaml#L230-L239)
