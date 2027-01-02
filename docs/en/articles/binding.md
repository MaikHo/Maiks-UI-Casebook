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

## Logical owner, visual placement and binding source <!-- casebook:logical-visual-context -->

A control can belong to a different element in the logical tree than in the visual tree. A ContentControl adds a third relationship: DataContext inheritance. When diagnosing an unexpected binding source, do not inspect only Parent or the visual hierarchy.

Our Fluent Headless probe on Avalonia 12.2.1 creates a ContentControl with a NameViewModel (Name = Owner) as DataContext and a TextBlock as direct Content. The TextBlock reads Name through a OneWay ReflectionBinding. After showing the window, ContentControl is the logical owner (Parent), but its actual generated ContentPresenter is the visual parent (GetVisualParent). The probe checks all three relationships against the same object instances.

| Probe action | Logical parent | Visual parent | Effective display |
| --- | --- | --- | --- |
| Direct control as Content | ContentControl | ContentPresenter | Owner |
| Presenter.DataContext = separate object | ContentControl | ContentPresenter | Presenter |
| Owner.Name changes | ContentControl | ContentPresenter | Presenter |
| Presenter.ClearValue(DataContextProperty) | ContentControl | ContentPresenter | Owner changed |
| Content = Item with DataTemplate | ContentControl | ContentPresenter | Item |
| Item.Name changes | ContentControl | ContentPresenter | Item changed |

ContentPresenter uses the registered host's logical children for its child, but sets itself as the inheritance parent and adds the child to its own visual children. For direct control content without a ContentTemplate it clears its local DataContext; for data content with a ContentTemplate it sets the context to the displayed object. A binding source can therefore change without changing logical or visual placement. Setting Presenter.DataContext is a diagnostic step here, not a recommendation to manipulate internal theme elements: rebuilding the template or content can replace that context.

When investigating your own view, check the actual binding source instance, the DataContext value source and each parent relationship separately. The existing binding sample and the [ContentControl article](https://maikho.github.io/Maiks-UI-Casebook/en/controls/content-control/) show normal usage. This probe covers this specific Fluent template, a direct TextBlock and a TextBlock generated through FuncDataTemplate; it does not prove a universal relationship between the trees, any particular RelativeSource evaluation or native layout/rendering.

[Our complete verification program](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)

## RelativeSource: which tree is searched? <!-- casebook:relative-source-tree -->

A binding using `RelativeSource` and `FindAncestor` locates a control relative to the target, not a view model directly. The path `DataContext.Name` then reads the model and its Name from the found control. This is useful when a control inside a template has its own DataContext but needs a specific ancestor's context.

The preceding headless probe adds two simultaneous ReflectionBindings to the direct TextBlock: `Tag` explicitly searches for `ContentControl` using `Tree = TreeType.Logical`; `ToolTip.Tip` searches for the `ContentPresenter` using the default tree (Visual). Both read `DataContext.Name`. A third binding deliberately searches for the presenter in the logical tree.

| State | Inherited text binding | Logical owner (Tag) | Visual presenter (Tip) |
| --- | --- | --- | --- |
| Initial | Owner | Owner | Owner |
| Presenter.DataContext = Presenter | Presenter | Owner | Presenter |
| Owner.Name = Owner changed | Presenter | Owner changed | Presenter |
| Tip searches for presenter in logical tree | Presenter | Owner changed | Missing presenter (FallbackValue) |

`TreeType.Visual` is the RelativeSource default. Explicit `TreeType.Logical` selects a different ancestor tracker. The requested AncestorType is therefore not automatically present in both trees. Here the ContentPresenter is only the visual parent. The missing result yields the configured FallbackValue rather than searching the other tree. The explicit logical ContentControl binding stays with the intended owner despite the presenter's local context. Tag and Tip serve solely as separately observable target properties, not as tooltip design advice.

This is an actual ReflectionBinding check on Fluent 12.2.1; the four referenced original files are byte-identical in 12.2.2. No independent 12.2.2 runtime, compiled binding, XAML parser, native tooltip or screen reader check. The existing sample is unchanged. [Probe program](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs).

## Converters: DoNothing, UnsetValue and null <!-- casebook:converter-return-values -->

A converter sits between the source value (Name on the existing NameViewModel here) and the target property. Convert runs towards the display; ConvertBack runs when a TwoWay binding writes back. Do not confuse three different outcomes: an actual null value, no usable value, and an explicit instruction to skip this update.

The original headless probe binds a TextBlock to one NameViewModel through ReflectionBinding with two deliberately distinct replacement texts. A separate TextBox probe binds a second NameViewModel with TwoWay and UpdateSourceTrigger.PropertyChanged. Both use a small test converter; the published NameView example itself remains unchanged.

| Return value or action | Observed result in Avalonia 12.2.1 |
| --- | --- |
| Convert: valid value Ready | TextBlock displays Ready |
| Convert: BindingOperations.DoNothing | Display remains Ready, source contains hold |
| Convert: AvaloniaProperty.UnsetValue | Display becomes Unavailable (FallbackValue) |
| Convert: null | Display becomes No name (TargetNullValue) |
| Convert: later valid value | Display becomes Recovered |
| ConvertBack: DoNothing for draft | TextBox displays draft; Name remains Accepted |
| ConvertBack: BindingNotification with DataValidationError | Name remains Accepted |
| ConvertBack: UnsetValue for missing | MissingMethodException; Name remains Accepted |
| ConvertBack: later valid value Next | Name becomes Next |

Direction matters. On the forward path, BindingExpression first checks DoNothing (no new publication), then actual null, and finally UnsetValue (FallbackValue if configured). On the reverse path, DoNothing can return before type conversion without replacing the source or the current input draft. It is not a validation error message. For invalid input, a converter can return an error BindingNotification under the IValueConverter contract; the probe verifies only that the source is not written, not the presentation of a validation message.

**Beware of ReflectionBinding:** UnsetValue on the reverse path is not a synonym for DoNothing. In the tested version, ReflectionConverter calls Activator.CreateInstance(type) for UnsetValue. For a string property this throws MissingMethodException before reaching the fallback or setter path. The probe first reproduced this exception uncaught, then explicitly catches the expected exception as a negative regression case. The pinned 12.2.2 source contains the same path; this probe was not run on 12.2.2. Other source types, CompiledBinding and native input are outside this evidence.

For an intentionally pending draft, use DoNothing in ConvertBack when the write itself should simply be skipped. For domain errors, plan separate validation and visible feedback. FallbackValue is not a universal safeguard against overwriting the ViewModel. Test both directions with the actual property type; an unchanged display alone does not prove that the source stayed unchanged.

[Complete original test program](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)

## Why the second text changes <!-- casebook:notify -->

With PropertyChanged as UpdateSourceTrigger, changing the text field writes to Name without waiting for focus to leave. The setter raises separate notifications for Name and Greeting. Without the second notification, the greeting would not know its derived text needs to be read again.

## Separate update timing from the UI thread <!-- casebook:update-thread -->

UpdateSourceTrigger controls when the source is written, not which thread is used. BindingExpression handles PropertyChanged and LostFocus separately. This example writes Name as the user types. Run computation in the background if needed, but return to Dispatcher.UIThread before accessing controls directly. Post schedules the action without waiting for it to run. This does not imply a thread-safety guarantee for arbitrary events or binding variants.

## LostFocus and Explicit do not protect a detached input draft <!-- casebook:delayed-binding-draft -->

A TwoWay binding with `UpdateSourceTrigger=LostFocus` writes the current target property back when focus is lost. With `Explicit`, an explicit `UpdateSource()` call is required. The reviewed `BindingExpression` has distinct reverse-write paths, but model-to-target updates remain active in both cases. `BindingOperations.GetBindingExpressionBase(control, property)` retrieves the active expression; `UpdateTarget()` reads the source again. The trigger is neither a separate draft copy nor a domain save or cancel rule.

The separate headless diagnosis uses the existing `NameViewModel`, two TextBoxes wired with `ReflectionBinding`, and a button as another focus target. Changing the context assigns a new, separately created ViewModel.

| Action performed | Visible target text | Domain source value |
| --- | --- | --- |
| LostFocus field: replace Original with Draft, keep focus | Draft | Original |
| Move focus to the button | Draft | Draft; Explicit field also shows Draft |
| LostFocus field: type Unsaved, set source to External | External despite retained focus | External |
| Type Pending old, change DataContext to New context, then move focus | New context | Old model External, new model New context |
| Explicit field: type Explicit draft, move focus | Explicit draft | New context |
| Active expression: UpdateTarget() | New context | New context |
| Type Commit, call UpdateSource() | Commit; LostFocus field also shows Commit | Commit |

Visible text can therefore remain uncommitted yet still disappear when an external change arrives. To preserve drafts across context changes or support Cancel with restoration, model the draft and the confirmed value separately and define the conflict policy explicitly. `UpdateSource()` is a binding write-back, not a database commit.

[Runnable check](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs): seven state groups in the actual Fluent Headless 12.2.1 path, programmatic ReflectionBinding. Three original files in 12.2.1/12.2.2 are byte-identical. No native focus, IME, CompiledBinding, 12.2.2 runtime or database test.

## Object errors are not automatically field errors <!-- casebook:validation-scope -->

With `INotifyDataErrorInfo`, `HasErrors` may indicate an error on the entire object. The Avalonia component responsible for an individual binding instead requests `GetErrors(propertyName)` for that particular source property. An `ErrorsChanged` event with an empty or null name makes an individual binding request its errors again; it does not automatically copy object-level errors into every input field.

The separate Headless diagnostic uses a small fixture with unchanged text `Draft`, an object error list and a separate property error list. The real TextBox ReflectionBinding is TwoWay. Error collections and notifications are independently controlled.

| Action | Model HasErrors | TextBox binding errors |
| --- | --- | --- |
| Initially no errors | false | none |
| Object error only, ErrorsChanged(null) | true | none |
| Add property error, notify unrelated name | true | none |
| ErrorsChanged("") | true | Field conflict |
| Clear both errors, notify correct property | false | none |
| Property error with deliberately incorrect HasErrors=false, ErrorsChanged(null) | false | New field conflict |

The text stays exactly `Draft` in all six states. The deliberately inconsistent final row is a negative control: field feedback depends on the property error list and does not replace the business contract of `HasErrors`. Keep both signals consistent in the ViewModel, display object errors separately, and check all business rules when applying a draft rather than testing only a red field indicator. See also the [form example](https://maikho.github.io/Maiks-UI-Casebook/en/examples/display-name-validation/).

[Executable checks](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) with Avalonia 12.2.1/Fluent Linux Headless; three original source files are byte-identical in 12.2.1 and 12.2.2. No general form, native, concurrency, CompiledBinding or persistence verification.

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

Additional Linux Headless case: logical owner, visual placement and actual DataContext inheritance in six steps on ContentControl, Avalonia 12.2.1. No additional native test.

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

- [BindingExpression: forward signals](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L449-L497>)
- [BindingExpression: reverse write](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L310-L365>)
- [BindingExpression: reverse error notification](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L606-L639>)
- [ReflectionConverter: specific UnsetValue path](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/TargetTypeConverter.cs#L147-L174>)
- [IValueConverter contract](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Converters/IValueConverter.cs#L19-L39>)
- [12.2.2 source comparison: reverse write](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/BindingExpression.cs#L310-L365>)
- [12.2.2 source comparison: ReflectionConverter](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/TargetTypeConverter.cs#L147-L174>)

- [ContentControl: logical children and registered presenter](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs#L140-L163>)
- [ContentPresenter: inheritance parent, visual/logical children and DataContext](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Presenters/ContentPresenter.cs#L525-L588>)
- [StyledElement: explicit inheritance parent](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs#L509-L512>)

- [RelativeSource 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/RelativeSource.cs)
- [RelativeSource 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/RelativeSource.cs)
- [ReflectionBinding 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/ReflectionBinding.cs)
- [ReflectionBinding 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/ReflectionBinding.cs)
- [LogicalAncestorElementNode 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/ExpressionNodes/LogicalAncestorElementNode.cs)
- [LogicalAncestorElementNode 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/ExpressionNodes/LogicalAncestorElementNode.cs)
- [VisualAncestorElementNode 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/ExpressionNodes/VisualAncestorElementNode.cs)
- [VisualAncestorElementNode 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/ExpressionNodes/VisualAncestorElementNode.cs)

- [Avalonia 12.2.1: BindingExpression](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.2: BindingExpression](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.1: BindingOperations](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/Data/BindingOperations.cs)
- [Avalonia 12.2.2: BindingOperations](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Base/Data/BindingOperations.cs)
- [Avalonia 12.2.1: BindingExpressionBase](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/Data/BindingExpressionBase.cs)
- [Avalonia 12.2.2: BindingExpressionBase](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Base/Data/BindingExpressionBase.cs)

- [Avalonia 12.2.1: IndeiValidationPlugin.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia 12.2.1: BindingExpression.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.1: DataValidationErrors.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DataValidationErrors.cs)
- [Avalonia 12.2.2: IndeiValidationPlugin.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia 12.2.2: BindingExpression.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.2: DataValidationErrors.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DataValidationErrors.cs)
