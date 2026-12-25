# TextBox: Separate line breaks, wrapping, and read-only input

Use **Title** for one line, **Notes** for multiple lines, and **Reference** for text people can read but cannot edit.

## Which property does what? <!-- casebook:type-and-api -->

Pressing Enter changes the stored text only when `AcceptsReturn` permits a line break. `TextWrapping` controls how long text is displayed; it does not insert line breaks into `Text`. `IsReadOnly` prevents editing in this control. It does not validate the data or authorize a write elsewhere.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **TextBox**. Type A, press Enter, then type B in both editable fields. Title contains AB; Notes contains A and B on different lines. Trying to type in Reference leaves its value unchanged.

## Where each snippet belongs <!-- casebook:example -->

The three fields and their labels are in `TextEntryView.axaml`. Text stays in each control for this small comparison. The view constructor loads the XAML, so no ViewModel or DataContext is needed. Use a binding when the value must live outside this view.

{{code path="TextEntryView.axaml" region="text-entry-fields"}}

The constructor in `TextEntryView.axaml.cs` loads those fields from XAML. The existing Control Basics launcher creates the view when it builds its tabs.

{{code path="TextEntryView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check sends keyboard input and validates the stored newline and unchanged read-only value. It does not measure rendered wrapping, native IME behaviour, touch or screen readers.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## When Undo disappears after a delayed binding <!-- casebook:delayed-binding-undo -->

With a `TwoWay` binding using `Delay`, the TextBox may already display the edit while the ViewModel property is updated later. When that property echoes the same text back, this is not a new edit. In Avalonia 12.2.1, however, this delayed echo could be treated as an external replacement and clear the undo/redo history.

Avalonia 12.2.2 now distinguishes identical text using an exact comparison: an identical echo does not clear the history, while a genuinely different external replacement retains its prior behaviour. The [regression test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/TextBoxTests.cs#L1475-L1512) binds the text to a property with a 300 ms delay, performs edits, fires the timer, and checks that Undo still returns to the previous editing state.

When investigating, first distinguish an echoed value from an actual change (for example, normalization in a property setter). This fix covers identical echoes only; it does not promise to preserve history across arbitrary external replacements. The Casebook example remains on 12.2.1 and does not demonstrate this binding. This is a versioned source finding backed by an upstream test, not a test independently executed here.

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [TextBox](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs).

Avalonia 12.2.2: [TextBox validator](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs#L678-L689) · [PR #22518](https://github.com/AvaloniaUI/Avalonia/pull/22518).
