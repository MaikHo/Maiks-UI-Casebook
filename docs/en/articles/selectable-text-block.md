# SelectableTextBlock: Select and copy diagnostic text

People should be able to copy a diagnostic line without accidentally editing it. A `SelectableTextBlock` supports text selection, unlike a regular `TextBlock`, but does not behave like an editable `TextBox`.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **SelectableTextBlock**. Select just `abc-017` in “Preview abc-017: Ready”. The line below shows “Selected: abc-017”. Use the platform's copy shortcut. With no selection there is nothing to copy, and the original diagnostic stays unchanged.

## How the two elements fit together <!-- casebook:example -->

`Program.cs` exposes `DiagnosticTextView` in a tab. `DiagnosticTextView.axaml.cs` loads the view; the sample diagnostic text is defined in XAML. The first excerpt shows the diagnostic. The control tracks the selection and exposes the current selection as read-only `SelectedText`.

{{code path="DiagnosticTextView.axaml" region="diagnostic-text"}}

The second excerpt belongs in the same `StackPanel`. Its binding reads `SelectedText` directly from `DiagnosticLine`. It never writes back and needs no model or view model. Keep the element name consistent across both excerpts. See [Binding](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/) for the basics.

{{code path="DiagnosticTextView.axaml" region="selected-text"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

Linux headless checks focus, Ctrl+A, visible feedback for a partial selection, exactly one copy request with selected text, and no new request with an empty selection. The original line remains unchanged. The test intercepts the copy event, so it does not exercise the native clipboard. Native pointer selection, platform-specific shortcuts, and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: SelectableTextBlock.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SelectableTextBlock.cs)
- [Official guide](https://docs.avaloniaui.net/controls/data-display/text-display/selectabletextblock)
