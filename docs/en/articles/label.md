# Label: Connect a caption to its input field

Click **Ticket** or press Alt+T to focus the ticket field. The other label, **Group**, uses G. A `TextBlock` could display the same text, but would not itself move focus to the field.

## Which property does what? <!-- casebook:type-and-api -->

`Content` is the visible text; an underscore before a letter defines the access key. `Target` points to the input's `x:Name`. `Label` defaults to `IsTabStop=false`: Tab should reach the input without a separate stop on its caption.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Label**. Start in the Group field and press Alt+T. Then click the **Group** label. Focus moves to the corresponding field each time.

## Why clicking beside the text sometimes fails <!-- casebook:label-padding-hit-test -->

A correctly assigned `Target` is not enough if the pointer in the empty `Padding` does not hit the label at all. `Label` reacts to a left pointer press and calls `Target.Focus()`. Receiving the pointer event and moving focus are separate steps.

- **Avalonia 12.2.1:** The built-in Fluent, Fluent2 and Simple templates forward `Background` to the `ContentPresenter` but do not set a background themselves. Without a background, a click in the empty padding may miss the label handler. That is why the example explicitly sets `Background="Transparent"`. Transparent means a present, invisibly painted area, not the same as `null`.
- **Avalonia 12.2.2:** All three built-in themes set `Background` to `Transparent`. The setter belongs to the theme, not the `Label` constructor. A local value, custom ControlTheme or different template can change that behaviour again. The `Target` association and default `IsTabStop=false` remain unchanged.

If the access key works but a click in the padding does not, first check whether the label area participates in hit testing (background, template and overlapping controls). Then check the target association and whether the field can accept focus. No extra command or artificial view model is needed for this association.

## Where each snippet belongs <!-- casebook:example -->

`TicketFormView.axaml` connects each label to its field. The name in `Target` must match the input's `x:Name`. The two text fields are Avalonia controls, not objects supplied by a view model. The transparent background makes the label area clickable in this example without adding a fill colour.

{{code path="TicketFormView.axaml" region="form-labels"}}

`TicketFormView.axaml.cs` loads the view. There is no command or placeholder view model: the association belongs to the view itself.

{{code path="TicketFormView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check inspects focus after the access key and the click, and verifies the default `IsTabStop` value. Removing `Target` must make the access-key assertion fail. An additional Avalonia 12.2.1/Fluent probe enlarges the ticket label padding to 20 DIP and clicks local point (5, 5), outside the text: explicit Transparent focuses the ticket field, local null does not, and restoring Transparent does again. Before each click the Group field receives focus. This exercises the actual existing example path, rather than only the event handler. The upstream 12.2.2 tests check a click in the padding for Fluent, Fluent2 and Simple; those tests were read as source, not executed here. No independent 12.2.2 runtime, native platform or screen-reader check.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [Label](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Label.cs).

Pinned theme comparison:

- Fluent: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/Label.xaml), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent/Controls/Label.xaml).
- Fluent2: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent2/Controls/Label.axaml), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent2/Controls/Label.axaml).
- Simple: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Simple/Controls/Label.xaml), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Simple/Controls/Label.xaml).
- [Label 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Label.cs), [#22911](https://github.com/AvaloniaUI/Avalonia/pull/22911), [upstream tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Themes.UnitTests/LabelTests.cs).
