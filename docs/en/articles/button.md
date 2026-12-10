# Button: Click or Command?

Use Click for behaviour local to the view. Use Command when the action belongs to a ViewModel and the interface should reflect whether it can run.

## Type and API <!-- casebook:type-and-api -->

Avalonia.Controls.Button derives from ContentControl and implements ICommandSource and IClickableControl. Command and CommandParameter are styled properties. IsPressed is a read-only direct property; it reports state rather than firing an action.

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

## Verification <!-- casebook:verification -->

Avalonia 12.2.1: .NET build and Linux headless test. No native window test.

## Sources <!-- casebook:sources -->

- [Button.cs: declaration and properties](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L36-L96>)
- [Effective enabled state](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L192-L207>)
- [OnClick: event and command](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L352-L379>)
- [Avalonia documentation: Button](<https://docs.avaloniaui.net/controls/input/buttons/button>)
