# Label: Connect a caption to its input field

Click **Ticket** or press Alt+T to focus the ticket field. The other label, **Group**, uses G. A `TextBlock` could display the same text, but would not itself move focus to the field.

## Which property does what? <!-- casebook:type-and-api -->

`Content` is the visible text; an underscore before a letter defines the access key. `Target` points to the input's `x:Name`. `Label` defaults to `IsTabStop=false`: Tab should reach the input without a separate stop on its caption.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Label**. Start in the Group field and press Alt+T. Then click the **Group** label. Focus moves to the corresponding field each time.

## Where each snippet belongs <!-- casebook:example -->

`TicketFormView.axaml` connects each label to its field. The name in `Target` must match the input's `x:Name`. The two text fields are Avalonia controls, not objects supplied by a view model. The transparent background makes the label area clickable in this example without adding a fill colour.

{{code path="TicketFormView.axaml" region="form-labels"}}

`TicketFormView.axaml.cs` loads the view. There is no command or placeholder view model: the association belongs to the view itself.

{{code path="TicketFormView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check inspects focus after the access key and the click, and verifies the default `IsTabStop` value. Removing `Target` must make the access-key assertion fail. No native platform or screen-reader check.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [Label](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Label.cs).
