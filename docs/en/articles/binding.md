# Binding: from a text field to the ViewModel and back

Typing a name should change a greeting. This example shows where Avalonia finds the name, when the ViewModel receives it, and why the second text changes too.

## Which side reads or writes? <!-- casebook:source-target -->

The text field is the binding target, and Name on the ViewModel is the source. TwoWay propagates changes in both directions. The greeting reads Greeting through OneWay because it does not write back.

## DataContext and x:DataType are different <!-- casebook:data-context -->

DataContext is the runtime object. NameView.axaml.cs creates the NameViewModel and assigns it to the view. x:DataType tells the compiler which type to check for property names; it does not create that object.

## Why the second text changes <!-- casebook:notify -->

With PropertyChanged as UpdateSourceTrigger, changing the text field writes to Name without waiting for focus to leave. The setter raises separate notifications for Name and Greeting. Without the second notification, the greeting would not know its derived text needs to be read again.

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

Checked with Avalonia 12.2.1: .NET build and Linux headless input without losing focus, ViewModel update, and empty input. No native window test.

## Sources <!-- casebook:sources -->

- [Avalonia: Data binding syntax](<https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax>)
- [Avalonia: Compiled bindings](<https://docs.avaloniaui.net/docs/data-binding/compiled-bindings>)
