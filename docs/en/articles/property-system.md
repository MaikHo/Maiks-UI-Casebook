# Styled and direct properties

When a control needs theme or style values, start with a styled property. When it exposes state held in a field, consider a direct property.

## A styled property participates in styling <!-- casebook:styled-properties -->

Register the styled property on its owner type. The CLR wrapper goes through GetValue and SetValue. A normal local setting can outrank style setters, so avoid writing a local value just to supply a default; use registration metadata instead.

## A direct property reads the control’s state <!-- casebook:direct-properties -->

A direct property registers an accessor to a CLR value. SetAndRaise updates a backing field and raises Avalonia’s change notification. The Button class offers a paired example: Command uses the styled value system; IsPressed is registered as a direct, read-only property.

## Which value wins? <!-- casebook:value-precedence -->

A styled property can have several competing values. In Avalonia 12.2.1 the order is Animation, LocalValue, StyleTrigger, Template, Style and Inherited. The metadata default applies when there is no effective value. A local assignment is not a neutral default: it can hide a setter. When ClearValue removes that local value, the still applicable style can take effect again.

## Conditional styles: order instead of CSS specificity <!-- casebook:conditional-style-order -->

An additional class in a selector such as `StatusBadge.warning.urgent` is another matching condition. In the case tested, it does not create a higher priority than `StatusBadge.warning`. When both styles are in the same style host and set the same property, the later registered matching style can win. Do not count selector components as you would with CSS.

The [reproducible developer probe #460](https://github.com/MaikHo/Maiks-UI-Casebook/issues/460) creates another unchanged PropertiesView and adds to its Styles before showing the window. Existing XAML creates the badge and provides the unconditional setter “From style” and its template. The first new style matches both classes and supplies “Specific”; the second matches warning alone and supplies “Later”. In the final step a third style for both classes is appended. The template reads Caption and CaptionLength from the actual control; a ViewModel is unnecessary for this presentation.

| Action | Visible Caption | CaptionLength |
| --- | --- | --- |
| No classes | From style | 10 |
| Add warning | Later | 5 |
| Also add urgent | Later | 5 |
| Set Caption locally to Local | Local | 5 |
| ClearValue(CaptionProperty) | Later | 5 |
| Remove warning | From style | 10 |
| Append third style for both classes, add warning again | Last specific | 13 |

In 12.2.1, `StyleInstance.GetPriority` returns StyleTrigger instead of Style when an activator is present. `StyledElement.ApplyStyles` applies the style list in order; the ValueStore evaluates effective frames in reverse order and distinguishes priorities. At equal conditional priorities in the same host, the more specific selector does not win here. A local value still takes precedence; ClearValue hands selection back to the matching styles. Deliberately order related state styles and test combinations instead of inferring the result from the number of classes.

The [test file](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) checks seven states with actual Caption and DirectProperty values and template text under locked Linux Fluent Headless 12.2.1. The five original files examined are byte-identical between 12.2.1 and 12.2.2. Not tested: XAML parsing of the programmatically created styles, all style host hierarchies, ContainerQuery, ControlTheme, pixel/native rendering or 12.2.2 runtime. The probe changes no delivered dependencies.

## SetCurrentValue retains the value source <!-- casebook:current-value -->

When a control itself must change its visible value, an assignment through the CLR wrapper is not always appropriate: this wrapper calls SetValue and sets a local value. `SetCurrentValue(StatusBadge.CaptionProperty, "Temporary")` instead changes the effective value at its current priority without disconnecting the existing value source. It is neither a new default nor an extra priority level.

The headless check extends the existing StatusBadge example without changing its XAML. A second StatusBadge instance supplies the text “Source” to the displayed badge through a OneWay binding. SetCurrentValue displays “Temporary” and length 9 while the source caption remains “Source”. When the source then changes to “Changed”, that text and length 7 appear. OnPropertyChanged still calculates CaptionLength. This demonstrates that this binding survives; it does not establish TwoWay source-update behavior.

The current value is not a permanent lock against subsequent binding or style changes. SetCurrentValue is not a substitute for saving domain state in a ViewModel. To deliberately remove a local override, use ClearValue.

## Animated value and masked base value <!-- casebook:animation-base-value -->

When a control temporarily displays a different value, its effective value is not necessarily the local base value. `GetValue` (through the Caption CLR wrapper here) reads the effective value; `GetBaseValue` returns an optional excluding animated values. Its API contract also excludes inherited and metadata-default values. `IsAnimating` checks the effective animation priority, not whether a frame has been rendered.

We use the second StatusBadge in the existing PropertiesView: XAML creates it, the style supplies “From style”, and its template binds Caption and CaptionLength. The test deliberately sets a temporary value through the public SetValue overload at BindingPriority.Animation. It does not start a timed animation.

| Action | Caption (effective) | GetBaseValue | CaptionLength |
| --- | --- | --- | --- |
| Local value | Local | Local | 5 |
| SetValue at animation priority | Overlay | Local | 7 |
| Local value changed | Overlay | Changed base | 7 |
| ClearValue during overlay | Overlay | Changed base | 7 |
| Dispose temporary value | Changed base | Changed base | 12 |
| ClearValue afterwards | From style | From style | 10 |

In the tested case, ClearValue does **not** remove the masked local value while animation priority is effective. ValueStore.ClearValue checks the current priority for LocalValue or a SetCurrentValue override. The non-local SetValue overload returns an IDisposable for its own entry. End the temporary value through its handle first; then remove the now-effective local override if you want to restore the style. A new, unattached StatusBadge has the effective metadata default “Ready”, but GetBaseValue.HasValue is false.

The [reproducible developer check](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) tests 12.2.1 with the style, TemplateBinding, displayed text and calculated length. Four relevant original files are byte-identical between 12.2.1 and 12.2.2. This is not a 12.2.2 runtime test or evidence of timed animation or rendering. Use an actual animation's own start/cancellation mechanisms; a visible intermediate value is not confirmed domain state in a ViewModel.

## Thread affinity: TextDecorations are not global immutable values <!-- casebook:text-decoration-affinity -->

`TextDecorations.Underline` returns a collection containing a `TextDecoration` object. That object inherits from `AvaloniaObject` and owns a dispatcher. Avalonia 12.2.1 creates the predefined collection once statically, while 12.2.2 creates it per thread. This matters when an application uses multiple dispatchers or isolated UI tests.

The [optional developer probe](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/tests/text-decoration-affinity) uses two real threads without a window. The first reads the predefined collection; the second reads the same property again, attempts to access an object from the first thread and creates a private decoration.

| Observation | 12.2.1 | 12.2.2 |
| --- | --- | --- |
| Repeated access on one thread | same collection | same collection |
| Access on second thread | same collection | new collection |
| Second thread reads its retrieved Location | InvalidOperationException | Underline |
| Access to foreign AvaloniaObject | rejected | rejected |
| Private decoration on second thread | readable | readable |
| Changing the preset on one thread | visible on further accesses | visible on further accesses |

The thread-specific preset is still **mutable and shared within a thread**. Do not customize it for a single control. Create a private collection and decoration on that control's UI thread:

```csharp
var text = new TextBlock { Text = "Status" };
text.TextDecorations = new TextDecorationCollection
{
    new TextDecoration { Location = TextDecorationLocation.Underline, StrokeThickness = 2 }
};
```

For example, place this code in a View after `InitializeComponent()` or in a control factory invoked on the owning dispatcher. A background task should return plain data such as text and thickness; the View creates Avalonia objects on its dispatcher. This is not permission to pass controls across thread boundaries.

Two locked package profiles verify actual object access, not rendering, XAML parsing, native windows or concurrent changes to a collection. The existing StatusBadge test and its dependencies remain unchanged.

## DynamicResource: lookup, observation and missing values <!-- casebook:dynamic-resource-lifetime -->

A resource lookup using `TryFindResource` returns the value found at that moment. Assigning that string once to a control's Caption does not continue observing the key. A `DynamicResourceExtension`, in contrast, remains active as a binding and reacts to resource changes. A one-time assignment of a mutable resource object does not make the object itself immutable.

The [developer check #430](https://github.com/MaikHo/Maiks-UI-Casebook/issues/430) uses the two existing StatusBadge instances in PropertiesView. The view holds the synthetic ResourceDictionary entry, and the second badge observes it through `local.Bind(StatusBadge.CaptionProperty, new DynamicResourceExtension(captionKey))`. The first badge receives a string from a one-time lookup. No ViewModel is needed; the control wrapper and TemplateBinding remain unchanged. The initial test expected the style value when the key was missing and failed.

| Action | Observing badge | Assigned string snapshot |
| --- | --- | --- |
| Define key on view | Parent (6) | Parent |
| Replace value on view | Changed (7) | Parent |
| Nearer key on badge | Near (4) | Parent |
| Replace shadowed view value | Near (4) | Parent |
| Nearer key with null | Ready (5) | Parent |
| Remove nearer key | Later (5) | Parent |
| Remove last key | Ready (5) | Parent |
| Restore key | Restored (8) | Parent |
| Dispose binding and change resource again | From style (10) | Parent |

The number is CaptionLength, also checked in the template. The nearer key with null is present according to `TryFindResource`; it prevents lookup from continuing to the outer value. `DynamicResourceExpression` publishes both null and a missing key as `AvaloniaProperty.UnsetValue`. `UntypedBindingExpressionBase.GetValueOrDefault` can return the metadata default. In this case the still-active local expression shows “Ready”, not the style “From style”. Disposing the binding removes its entry, allowing the existing style to take effect again. Check the key, lookup scope and binding lifetime separately rather than treating a missing key like ClearValue.

Six original files are byte-identical in 12.2.1 and 12.2.2. The own Linux headless check uses 12.2.1 to verify the programmatic binding and actual displayed template text. It does not test XAML parsing of StaticResource or DynamicResource, theme switching, mutable brush objects, pixels or native interaction. No new delivered dependency.

## Local enabled intent and effective input state <!-- casebook:effective-enabled -->

Why does a button stay disabled even though its IsEnabled is true? IsEnabled is a styled property that you can set or bind. IsEffectivelyEnabled is a read-only direct property that also takes the visual parent's effective enabled state into account. A Button additionally combines its own IsEnabled with the command's last evaluated CanExecute in IsEnabledCore. The :disabled pseudoclass follows the effective state.

The [reproducible headless check](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) creates a Border with a Button and a small ICommand on Avalonia's UI thread. The command raises CanExecuteChanged when its permission changes. Show attaches the border to a real headless window. The check reads both properties and :disabled, then performs an actual click at the center of the button. The cumulative call count records execution of the test command.

| State before click | Button.IsEnabled | IsEffectivelyEnabled | CanExecute | :disabled | Calls |
| --- | --- | --- | --- | --- | --- |
| Everything enabled | true | true | true | no | 1 |
| Parent disabled | true | false | true | yes | 1 |
| Parent enabled, command disabled | true | false | false | yes | 1 |
| Button disabled, command enabled | false | false | true | yes | 1 |
| Button enabled again | true | true | true | no | 2 |
| Parent off/on, button remains disabled | false | false | true | yes | 2 |
| Button enabled again | true | true | true | no | 3 |

Toggling the parent does not overwrite the child's value. Set IsEnabled on the containing control to disable input for an entire region while preserving individual control settings. When a business action becomes executable or non-executable, the command implementation must signal the change. Read IsEffectivelyEnabled for UI diagnostics instead of using IsEnabled as the only explanation. Neither the visible state nor CanExecute is a security or authorization boundary: the business operation must enforce its own prerequisites.

The original InputElement.cs and Button.cs files are byte-identical in 12.2.1 and 12.2.2. The seven states were actually checked using Avalonia 12.2.1 with Fluent Headless on Linux; no native input, focus or screen-reader check, 12.2.2 runtime test, or business authorization proof.

## Focus request, actual target and focus region <!-- casebook:focus-request-region -->

A control with keyboard focus (`IsFocused`) is not the same as a container with a focused control in its visual subtree (`IsKeyboardFocusWithin`, `:focus-within` pseudoclass). `GotFocus` and `LostFocus` are bubbling events. A container can receive them when focus moves between its own children even though focus never leaves the region.

The [Headless developer probe #454](https://github.com/MaikHo/Maiks-UI-Casebook/issues/454) creates two buttons A/B inside a StackPanel and a third button C outside it on the UI thread. `Show` attaches both regions to a test window. The view or a thin UI adapter can read `TopLevel.GetTopLevel(control)?.FocusManager?.GetFocusedElement()` after a focus request; the ViewModel does not need a window or control reference. The probe counts events received by the inner StackPanel and compares actual focus with all three buttons' properties.

| Action | Focus() return | Actual target | Focus within inner region | Cumulative GotFocus/LostFocus at region |
| --- | --- | --- | --- | --- |
| Focus A | true | A | yes | 1/0 |
| Focus B | true | B | yes | 2/1 |
| C, GettingFocus cancels via TryCancel | false | B | yes | 2/1 |
| C, GettingFocus redirects via TrySetNewFocusedElement(A) | false | A | yes | 3/2 |
| Focus C without handler | true | C | no | 3/3 |
| Focus A again | true | A | yes | 4/3 |
| Hide inner region | no request | no focus | no | 4/4 |

The shared container itself is never focused in these seven states; its `:focus-within` pseudoclass matches `IsKeyboardFocusWithin`. `FocusManager.FocusCore` returns true only when the effectively focused element equals the requested element. False therefore does not necessarily mean “the old focus is unchanged”: in the redirect case, B actually moves to A. Confirmation of a business action (such as saving a field) must not rely on the container's `LostFocus` alone or a successful focus request. Read the region's state for region highlighting and the actual focus target for subsequent processing; keep business decisions separate.

Four original files are byte-identical in 12.2.1 and 12.2.2. The seven states are verified using locked Fluent Headless 12.2.1 without additional delivered dependencies. This is not a test of Tab navigation, native focus assignment, focus restoration in other windows, screen readers, the timing of individual PropertyChanged callbacks or the 12.2.2 runtime. Hiding the region in this isolated setup resulted in no focus; it does not establish a general rule that hiding any control always clears focus.

## Attached properties: the child carries the value <!-- casebook:attached-properties -->

An attached property has a registering type and a host type. Grid defines Grid.Column, but the child carries the column position. Column definitions belong to the grid itself. Use a custom attached property when the information actually belongs on another object. For internal StatusBadge state, a direct property is sufficient here.

## Read the example as a fragment <!-- casebook:using-the-example -->

StatusBadge owns its properties. The view assigns the values and supplies the template. The files below show the complete connection.

## Expected result <!-- casebook:expected-result -->

In the Property System tab, the first row says “From style” and the second says “Local”. The second value is set directly in XAML and takes precedence. Each badge shows the length of its current caption.

## Example: Styled and Direct Properties in one control <!-- casebook:example -->

Control: Caption can be set from outside and defaults to Ready. CaptionLength is a read-only Direct Property that the control recalculates when Caption changes.

{{code path="StatusBadge.cs" region="property-declarations"}}

View code: Loads the XAML. The badge owns its state here, so no ViewModel is needed.

{{code path="PropertiesView.axaml.cs"}}

View: The style sets Caption and supplies the template. One instance uses the style value and the other sets Caption directly. TemplateBinding reads from each badge, not its DataContext.

{{code path="PropertiesView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification <!-- casebook:verification -->

Avalonia 12.2.1: .NET build and Linux headless test, including the described OneWay SetCurrentValue check and visible template values. No native window test.

## Sources <!-- casebook:sources -->

- [StyledProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledProperty.cs>)
- [DirectProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/DirectProperty.cs>)
- [AvaloniaObject.SetAndRaise](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L749-L774>)
- [Button: read-only IsPressed registration](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L83-L96>)
- [BindingPriority](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/BindingPriority.cs#L9-L49>)
- [RegisterAttached](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaProperty.cs#L336-L377>)
- [Grid: Column](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L27-L68>)
- [ClearValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L130-L148>)
- [Grid.ColumnProperty](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L2734-L2746>)
- [ValueStore.GetValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L282-L310>)
- [AvaloniaObject.SetCurrentValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L377-L422>)
- [ValueStore: SetCurrentValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L235-L247>)
- [ValueStore: priority and reevaluation](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L1204-L1224>)

- [Avalonia 12.2.1: TextDecorations.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/TextDecorations.cs)
- [Avalonia 12.2.1: AvaloniaObject.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs)
- [Avalonia 12.2.2: TextDecorations.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/TextDecorations.cs)
- [Avalonia 12.2.2: AvaloniaObject.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/AvaloniaObject.cs)
- [Avalonia 12.2.2: TextDecorationTests.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Media/TextDecorationTests.cs)

- [Avalonia 12.2.2: TextDecoration.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/TextDecoration.cs)
- [AvaloniaObject.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs>)
- [ValueStore.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs>)
- [EffectiveValue%601.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs>)
- [BindingPriority.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/BindingPriority.cs>)
- [AvaloniaObject.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/AvaloniaObject.cs>)
- [ValueStore.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/ValueStore.cs>)
- [EffectiveValue%601.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs>)
- [BindingPriority.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/BindingPriority.cs>)

- [DynamicResourceExtension.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Markup/Avalonia.Markup.Xaml/MarkupExtensions/DynamicResourceExtension.cs>)
- [DynamicResourceExpression.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Markup/Avalonia.Markup.Xaml/Data/DynamicResourceExpression.cs>)
- [ResourceDictionary.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Controls/ResourceDictionary.cs>)
- [ResourceNodeExtensions.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Controls/ResourceNodeExtensions.cs>)
- [StyledElement.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs>)
- [UntypedBindingExpressionBase.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/UntypedBindingExpressionBase.cs>)
- [DynamicResourceExtension.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Markup/Avalonia.Markup.Xaml/MarkupExtensions/DynamicResourceExtension.cs>)
- [DynamicResourceExpression.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Markup/Avalonia.Markup.Xaml/Data/DynamicResourceExpression.cs>)
- [ResourceDictionary.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Controls/ResourceDictionary.cs>)
- [ResourceNodeExtensions.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Controls/ResourceNodeExtensions.cs>)
- [StyledElement.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/StyledElement.cs>)
- [UntypedBindingExpressionBase.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/UntypedBindingExpressionBase.cs>)

- [Avalonia 12.2.1: InputElement.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/InputElement.cs)
- [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
- [Avalonia 12.2.2: InputElement.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/InputElement.cs)
- [Avalonia 12.2.2: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Button.cs)

- [Avalonia 12.2.1: FocusManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/FocusManager.cs)
- [Avalonia 12.2.1: KeyboardDevice.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/KeyboardDevice.cs)
- [Avalonia 12.2.1: FocusChangingEventArgs.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/FocusChangingEventArgs.cs)
- [Avalonia 12.2.2: FocusManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/FocusManager.cs)
- [Avalonia 12.2.2: KeyboardDevice.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/KeyboardDevice.cs)
- [Avalonia 12.2.2: FocusChangingEventArgs.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/FocusChangingEventArgs.cs)

- [Avalonia 12.2.1: Style.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Styling/Style.cs)
- [Avalonia 12.2.1: StyleInstance.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Styling/StyleInstance.cs)
- [Avalonia 12.2.1: Selector.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Styling/Selector.cs)
- [Avalonia 12.2.2: Style.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Styling/Style.cs)
- [Avalonia 12.2.2: StyleInstance.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Styling/StyleInstance.cs)
- [Avalonia 12.2.2: Selector.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Styling/Selector.cs)
