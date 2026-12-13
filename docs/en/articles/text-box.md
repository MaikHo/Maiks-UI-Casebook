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

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [TextBox](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs).
