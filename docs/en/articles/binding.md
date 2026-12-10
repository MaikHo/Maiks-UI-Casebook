# Binding: from a text field to the ViewModel and back

Typing a name should change a greeting. This example shows where Avalonia finds the name, when the ViewModel receives it, and why the second text changes too.

## Which side reads or writes? <!-- casebook:source-target -->

The text field is the binding target, and Name on the ViewModel is the source. TwoWay propagates changes in both directions. The greeting reads Greeting through OneWay because it does not write back.

## DataContext and x:DataType are different <!-- casebook:data-context -->

DataContext is the runtime object. NameView.axaml.cs creates the NameViewModel and assigns it to the view. x:DataType tells the compiler which type to check for property names; it does not create that object.

## Why the second text changes <!-- casebook:notify -->

With PropertyChanged as UpdateSourceTrigger, changing the text field writes to Name without waiting for focus to leave. The setter raises separate notifications for Name and Greeting. Without the second notification, the greeting would not know its derived text needs to be read again.

## Separate update timing from the UI thread <!-- casebook:update-thread -->

UpdateSourceTrigger controls when the source is written, not which thread is used. BindingExpression handles PropertyChanged and LostFocus separately. This example writes Name as the user types. Run computation in the background if needed, but return to Dispatcher.UIThread before accessing controls directly. Post schedules the action without waiting for it to run. This does not imply a thread-safety guarantee for arbitrary events or binding variants.

## Expected result <!-- casebook:expected-result -->

The Binding tab starts with Guest in the field and Hello, Guest! below it. Replace Guest with Ada: while the field keeps focus, the label reads Hello, Ada!. An empty field shows Enter a name. Nothing is saved.

## Example: wire the text field and greeting <!-- casebook:example -->

ViewModel: Name is editable state and Greeting is derived from it. The setter notifies both bindings. This example does not need a separate data model.

{{code path="NameViewModel.cs"}}

View code: Loads the XAML and creates the object that the controls bind to.

{{code path="NameView.axaml.cs"}}

View: The text field edits Name and the greeting reads Greeting. The two binding modes are deliberately explicit.

{{code path="NameView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification <!-- casebook:verification -->

Checked with Avalonia 12.2.1: .NET build and Linux headless input without losing focus, ViewModel update, and empty input. A separate headless check rejects direct control access on a worker and applies a dispatched update on the UI thread. No native window test.

## Sources <!-- casebook:sources -->

- [Avalonia: Data binding syntax](<https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax>)
- [Avalonia: Compiled bindings](<https://docs.avaloniaui.net/docs/data-binding/compiled-bindings>)
- [BindingExpression: UpdateSourceTrigger](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L378-L426>)
- [AvaloniaObject: thread access](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L114-L148>)
- [Dispatcher.CheckAccess and VerifyAccess](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.cs#L60-L87>)
- [Dispatcher.Post](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs#L606-L625>)
