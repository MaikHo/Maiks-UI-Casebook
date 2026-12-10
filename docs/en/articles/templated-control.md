# TemplatedControl: separate behaviour from appearance

Use a TemplatedControl when a reusable control has defined behaviour but a theme should be able to replace its visual structure.

## Type and API <!-- casebook:type-and-api -->

TemplatedControl derives from Control. The Template property supplies the visual template. The control builds the visual elements and calls OnApplyTemplate. For fixed composition inside one view, a UserControl will often suffice.

## What the framework owns <!-- casebook:template-contract -->

Template is a styled property. The framework owns template creation and replacement through the sealed ApplyTemplate method. The extension point is OnApplyTemplate, where it supplies the new name scope. Setting Template to null does not in general cause another OnApplyTemplate call. If old resources must be released immediately, also consider the timing of template changes or detachment.

## Theme, composition or subclass? <!-- casebook:extension -->

TemplatedControl itself declares no new pseudoclasses in this version. The visible status in the example comes from a direct property and TemplateBinding. Use a theme for an appearance change. Use a UserControl when the fixed composition is part of the view. Subclass TemplatedControl when different themes need to support the same behavior contract.

## Locate template parts <!-- casebook:template-parts -->

Find a named template element through e.NameScope in OnApplyTemplate. Its name is a contract with the template, not a guarantee: a customised theme can omit it.

## Account for reapplication <!-- casebook:lifecycle -->

Do not assume the template is applied only once. If subscribing to part events, detach the handler from the old part before attaching to the new part.

## Expected result <!-- casebook:expected-result -->

In the TemplatedControl tab, the initial text is “Not activated”. Click Activate to see “Activated 1 time(s)”. The control owns the behavior; XAML defines its presentation.

## Example: connect a control to its replaceable template <!-- casebook:example -->

Control: OnApplyTemplate looks up PART\_Action within the template’s namescope. The old handler is detached when the template changes. A template may omit the part, leaving no internal button to trigger the action.

{{code path="ActionBadge.cs"}}

View code: Loads the XAML. No ViewModel is needed because the count and status belong to the control.

{{code path="TemplateView.axaml.cs"}}

View and template: The view creates ActionBadge. Its template supplies PART\_Action and displays the control’s Status through TemplateBinding.

{{code path="TemplateView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification <!-- casebook:verification -->

Avalonia 12.2.1: .NET build and Linux headless test. No native window test.

## Sources <!-- casebook:sources -->

- [TemplatedControl.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L14-L40>)
- [ApplyTemplate](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L320-L367>)
- [OnApplyTemplate](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L412-L445>)
- [TemplatedControl: properties](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L14-L95>)
