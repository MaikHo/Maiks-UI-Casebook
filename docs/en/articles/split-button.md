# SplitButton: A primary action and additional options

Use a SplitButton when one action takes priority and related alternatives belong in a menu. Here the primary action previews PDF and the alternative previews text. Both are simulated; no files are written.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **SplitButton**. Click **Preview PDF**: the status reads **Preview pdf: 1**. Open the menu with the arrow: the status does not change. Click **Preview text**: the status now reads **Preview txt: 2**.

## How the files fit together <!-- casebook:example -->

`ExportFormat` holds an ID and a display label. The ViewModel provides the two formats and two commands. Both commands call the same preview method with different objects. The status shows the format selected by the last command.

{{code path="ExportActionsViewModel.cs" region="export-actions"}}

The view creates the ViewModel and sets its `DataContext`. The bindings use it to find the format labels, commands, and status.

{{code path="ExportActionsView.axaml.cs" region="wire-export-actions"}}

The `Command` belongs to the primary action. The arrow opens the `Flyout`; the button inside runs the alternate command. In the 12.2.1 reference source, the primary command's `CanExecute` contributes to the enabled state of the whole SplitButton. Use separate controls if the alternative needs to remain available while the main action is disabled.

{{code path="ExportActionsView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Checks and boundaries <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless test separates the initial state, primary click, flyout opening, and text preview selection. It also checks F4 and the disabled state when the primary command is unavailable. It does not check native popup windows or screen readers.

For a persistent Boolean primary state instead of a pure primary action, see [ToggleSplitButton](https://maikho.github.io/Maiks-UI-Casebook/en/controls/toggle-split-button/).

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: SplitButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitButton/SplitButton.cs)
- [Official SplitButton documentation](https://docs.avaloniaui.net/controls/input/buttons/splitbutton)
