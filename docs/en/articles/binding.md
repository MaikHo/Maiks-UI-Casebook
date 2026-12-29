# Binding: from a text field to the ViewModel and back

Typing a name should change a greeting. This example shows where Avalonia finds the name, when the ViewModel receives it, and why the second text changes too.

## Which side reads or writes? <!-- casebook:source-target -->

The text field is the binding target, and Name on the ViewModel is the source. TwoWay propagates changes in both directions. The greeting reads Greeting through OneWay because it does not write back.

## DataContext and x:DataType are different <!-- casebook:data-context -->

DataContext is the runtime object. NameView.axaml.cs creates the NameViewModel and assigns it to the view. x:DataType tells the compiler which type to check for property names; it does not create that object.

## DataContext: assign null or restore inheritance <!-- casebook:context-null-clear -->

A child without its own DataContext normally inherits the object from its inheritance parent. A **local** `DataContext = null`, however, is an effective value. It does not tell the control to look up its parent's object again. Replacing the parent's DataContext later does not remove that local override. Only `ClearValue(StyledElement.DataContextProperty)` removes the override; in the simple parent-child tree, the **current** inherited value applies again. Styles or other remaining value sources can also influence the effective value.

Distinguish two reasons for an apparently empty display: does a source object exist whose property is null, or can the binding path not be evaluated at all? The existing NameViewModel has a nullable Name property. The original OneWay headless probe binds a TextBlock inside a Border to Name. The StackPanel parent supplies the first object; the Border may set its own context. The binding deliberately configures both replacement texts.

| Action in the probe | Actual display |
| --- | --- |
| No local Border context, parent's Name = First | First |
| Border has its own NameViewModel, Name = null | No name (TargetNullValue) |
| This local Name changes to Local | Local |
| Border.DataContext = null | No source (FallbackValue) |
| Parent replaces its object with Name = Second | No source |
| Border.ClearValue(StyledElement.DataContextProperty) | Second |
| The new parent's Name changes | Current changed |

`FallbackValue` is used here because the Name path has no source object and produces no value. `TargetNullValue` replaces an actual null read from the source. Assigning null to DataContext can therefore be intentional. If a UserControl accidentally overrides its parent binding, first inspect the effective source instance instead of adding replacement text blindly. A missing property or conversion failure can also trigger FallbackValue; replacement texts alone are not complete diagnostic evidence. The OneWay probe does not write model values and makes no claim about explicit Source bindings, TwoWay source updates, or other inheritance trees.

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

The additional Linux headless test on Avalonia 12.2.1 uses the existing NameViewModel and controlled parent/child controls; the seven displayed states above and the detachment of old sources are actually tested. [Test program and complete assertions](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs). No change to the delivered example and no native window test.

## Sources <!-- casebook:sources -->

- [Avalonia: Data binding syntax](<https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax>)
- [Avalonia: Compiled bindings](<https://docs.avaloniaui.net/docs/data-binding/compiled-bindings>)
- [BindingExpression: UpdateSourceTrigger](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L378-L426>)
- [AvaloniaObject: thread access](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L114-L148>)
- [Dispatcher.CheckAccess and VerifyAccess](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.cs#L60-L87>)
- [Dispatcher.Post](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs#L606-L625>)

- [StyledElement: inheritable DataContext](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs#L43-L52>)
- [StyledElement: local setter](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs#L193-L200>)
- [ValueStore: ClearValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L192-L200>)
- [ValueStore: effective, inherited, default values](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L292-L309>)
- [DataContextNode](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/ExpressionNodes/DataContextNode.cs#L7-L33>)
- [BindingExpression: TargetNullValue and FallbackValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L449-L497>)
