# Button: Click or Command?

Use Click for behaviour local to the view. Use Command when the action belongs to a ViewModel and the interface should reflect whether it can run.

## Type and API <!-- casebook:type-and-api -->

Avalonia.Controls.Button derives from ContentControl and implements ICommandSource and IClickableControl. Command and CommandParameter are styled properties. IsPressed is a read-only direct property; it reports state rather than firing an action.

## Change appearance without changing behavior <!-- casebook:appearance -->

The inheritance chain starts at Button → ContentControl → TemplatedControl → Control. Put a label, icon or other content in Content and let the theme decide how to render it. Button sets `:pressed` from IsPressed and `:flyout-open` from its flyout state. Use these pseudoclasses for visual feedback, not to invoke a command.

## When to make a subclass <!-- casebook:extension -->

A style, Content or Command is usually enough for a different appearance, label or action. Consider a subclass with OnClick only when the behavior of every button of that type changes. An override that does not call base.OnClick deliberately takes responsibility for the omitted default behavior, including the Click event, command, flyout and platform feedback.

## Click before Command <!-- casebook:event-order -->

Click bubbles to parent controls. In Avalonia 12.2.1, the button raises Click first. If a handler marks it handled, the command is skipped. Otherwise the button checks CanExecute with the supplied parameter before Execute. A false CanExecute also affects the button’s effective enabled state.

## Put the action in one place <!-- casebook:one-action -->

The sample command is always available. If a real action can become unavailable, express that in CanExecute and signal changes through CanExecuteChanged. Do not execute the same action again in a Click handler.

## Expected result <!-- casebook:expected-result -->

Open the Button tab. It starts with “Not saved”. Click Save once and the text changes to “Saved 1 time(s)”. The example counts clicks and does not save a file. It needs no separate model.

## Example: follow SaveCommand from the ViewModel to the button <!-- casebook:example -->

ViewModel: SaveCommand is the public object that the button binds to. Its Execute invokes Save, which increments the count and reports that Status changed.

{{code path="SaveViewModel.cs"}}

View code: Create the SaveViewModel and assign it to DataContext. The XAML x:DataType checks bindings; it does not create the object.

{{code path="SaveView.axaml.cs"}}

View: Command binds to SaveCommand and the TextBlock binds to Status. No extra Click handler is needed because the button invokes the command.

{{code path="SaveView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## When the button does nothing <!-- casebook:command-checks -->

| What you see | Where to look first |
| --- | --- |
| The button responds, but `Save` is never called. | In `SaveView.axaml.cs`, check that the displayed view gets the right ViewModel as its `DataContext`. In `SaveView.axaml`, `Command` must bind to `SaveCommand`. `x:DataType` alone does not create a ViewModel. |
| The button is disabled or stays disabled after an input change. | First check whether the button or a parent control is disabled. Then check `CanExecute` with the actual bound `CommandParameter`. If the condition changes, the command must raise `CanExecuteChanged`. The Save example takes no parameter and always returns `true`. |
| A `Click` handler runs, but the command does not. | Check whether a handler on the button or a parent sets `e.Handled = true`. A handled event skips the command in this Avalonia version. Do not duplicate the action in the handler. |
| `Save` runs, but “Not saved” remains on screen. | Check that `Save` increments the count and raises `PropertyChanged` for `Status`. The TextBlock binds to `Status`, not the private counter. |

## Pointer capture and hover are different states <!-- casebook:pointer-capture -->

A pressed Button can continue to receive pointer events after the pointer leaves its area. `e.Pointer.Captured` identifies the element holding capture. Hit testing instead identifies the visual element at the pointer position. `IsPointerOver` is the derived state; `IsPressed` and an executed command are separate again.

In 12.2.1 the pointer-over logic clears the state during capture as soon as the hit-test element and the captured element are not the exact same object. On a Button with several template parts, this can happen without the mouse leaving the Button.

Starting with 12.2.2 (fix #22657), the closest shared **visual** ancestor of the hit and captured elements, along with its input ancestors, remains pointer-over. Without capture, normal hit testing still applies. Consider a hypothetical visual tree: a common Panel contains captured Border A with text A, and another Border B. While A has capture:

| Hit-test element | Effective pointer-over element in 12.2.2 |
| --- | --- |
| A itself or a child of A | A; the child is not additionally marked pointer-over. |
| Common Panel | Panel; A is no longer pointer-over. |
| B in the other branch | Panel; neither A nor B reacts as pointer-over. |
| No hit or an element in another visual root | No pointer-over element. |

This does not transfer capture. During capture, the cursor still follows the captured element; on release it follows the current pointer-over element, even if that element remains the same. A change in visual style does not prove that a command executed or was cancelled.

When implementing your own drag behavior, track the captured pointer and finish or discard the draft as appropriate on `PointerReleased` or `PointerCaptureLost`. `PointerExited` or a false `IsPointerOver` alone does not establish that the drag ended. Validate the domain conditions before applying a change. See [Slider: pointer capture during dragging](https://maikho.github.io/Maiks-UI-Casebook/en/controls/slider/#pointer-drag).

For a button that automatically opens an external address, see [HyperlinkButton: distinguish Click and the launcher](https://maikho.github.io/Maiks-UI-Casebook/en/controls/hyperlink-button/#click-vs-launch).

## Verification <!-- casebook:verification -->

Avalonia 12.2.1: Linux headless tests exercise the normal command and show that a handled Click does not execute it again. Flyouts, focus, themes and native windows are not covered.

Additional version finding: compared 12.2.1 and 12.2.2 upstream source and original tests for #22657. These pointer-capture cases were not independently run on 12.2.2 or on native platforms. They are separate from the existing 12.2.1 example test.

## Sources <!-- casebook:sources -->

- [Button.cs: declaration and properties](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L36-L96>)
- [Effective enabled state](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L192-L207>)
- [OnClick: event and command](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L352-L379>)
- [Avalonia documentation: Button](<https://docs.avaloniaui.net/controls/input/buttons/button>)
- [Button: pseudoclasses](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L32-L52>)
- [Button: UpdatePseudoClasses](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L723-L729>)
- [ContentControl: default template](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs#L18-L59>)
- [Avalonia: command state on CanExecuteChanged](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L606-L631)

- [12.2.1 pointer-over logic](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L121-L124)
- [12.2.2 pointer-over logic](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L122-L136)
- [Upstream headless tests: Button and Slider](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/InputTests.cs#L72-L171)
- [Original ancestor and separate-root tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Input/PointerOverTests.cs#L122-L272)
- [Cursor update on capture release](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/PresentationSourceTests.cs#L276-L331)
- [IPointer: Capture and Captured](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/IPointer.cs#L21-L39)
- [InputElement: PointerReleased and PointerCaptureLost](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/InputElement.cs#L389-L413)
