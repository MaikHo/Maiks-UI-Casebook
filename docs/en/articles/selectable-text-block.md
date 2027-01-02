# SelectableTextBlock: Select and copy diagnostic text

People should be able to copy a diagnostic line without accidentally editing it. A `SelectableTextBlock` supports text selection, unlike a regular `TextBlock`, but does not behave like an editable `TextBox`.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **SelectableTextBlock**. Select just `abc-017` in “Preview abc-017: Ready”. The line below shows “Selected: abc-017”. Use the platform's copy shortcut. With no selection there is nothing to copy, and the original diagnostic stays unchanged.

## How the two elements fit together <!-- casebook:example -->

`Program.cs` exposes `DiagnosticTextView` in a tab. `DiagnosticTextView.axaml.cs` loads the view; the sample diagnostic text is defined in XAML. The first excerpt shows the diagnostic. The control tracks the selection and exposes the current selection as read-only `SelectedText`.

{{code path="DiagnosticTextView.axaml" region="diagnostic-text"}}

The second excerpt belongs in the same `StackPanel`. Its binding reads `SelectedText` directly from `DiagnosticLine`. It never writes back and needs no model or view model. Keep the element name consistent across both excerpts.

{{code path="DiagnosticTextView.axaml" region="selected-text"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

[Binding fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

Linux headless checks focus, Ctrl+A, visible feedback for a partial selection, exactly one copy request with selected text, and no new request with an empty selection. The original line remains unchanged. The test intercepts the copy event, so it does not exercise the native clipboard. Native pointer selection, platform-specific shortcuts, and screen readers were not tested.

## Selection positions after text replacement <!-- casebook:selection-after-text-change -->

A selection is a pair of numerical UTF-16 positions, not an identifier for the originally selected diagnostic record. Reversed endpoints select the same range. Replacing the text can select a different identifier without another user selection.

The actual test extends the existing view and also reads the bound feedback below the diagnostic. The intercepted copy-request count is cumulative, starting at one after the original example.

| Step | Start/end | SelectedText | CanCopy | Copy requests |
| --- | --- | --- | --- | --- |
| Reverse selection | 15/8 | abc-017 | true | 2 |
| Same-length replacement | 15/8 | xyz-999 | true | 3 |
| Text “Short” | 5/5 | empty | false | 3 |
| Original text | 15/8 | abc-017 | true | 4 |
| Set both endpoints to 0 | 0/0 | empty | false | 4 |
| New text after reset | 0/0 | empty | false | 4 |

In the tested version, a text change coerces both endpoints again. Shorter text clamps the effective values; a longer text can make the original base values effective again. A copy event alone does not confirm a clipboard write. When the domain diagnostic record changes, explicitly reset the selection or compute a new range from the new data. The example verifies both endpoints explicitly set to zero before another text change; it makes no promise of atomic updates for all possible bindings.

[Reproducible headless assertions](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs). Locked Fluent Headless with Avalonia 12.2.1; the original SelectableTextBlock.cs is byte-identical in 12.2.2; the TextBox file differs, but the CoerceCaretIndex method used here is identical. No native clipboard, IME, pixel, Unicode grapheme or 12.2.2 runtime verification.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: SelectableTextBlock.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SelectableTextBlock.cs)
- [Official guide](https://docs.avaloniaui.net/controls/data-display/text-display/selectabletextblock)
- [Avalonia 12.2.2: SelectableTextBlock.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/SelectableTextBlock.cs)
- [Avalonia 12.2.1: TextBox.cs (CoerceCaretIndex)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs)
- [Avalonia 12.2.2: TextBox.cs (CoerceCaretIndex)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs)
