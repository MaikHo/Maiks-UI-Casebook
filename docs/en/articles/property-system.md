# Styled and direct properties

When a control needs theme or style values, start with a styled property. When it exposes state held in a field, consider a direct property.

## A styled property participates in styling <!-- casebook:styled-properties -->

Register the styled property on its owner type. The CLR wrapper goes through GetValue and SetValue. A normal local setting can outrank style setters, so avoid writing a local value just to supply a default; use registration metadata instead.

## A direct property reads the control’s state <!-- casebook:direct-properties -->

A direct property registers an accessor to a CLR value. SetAndRaise updates a backing field and raises Avalonia’s change notification. The Button class offers a paired example: Command uses the styled value system; IsPressed is registered as a direct, read-only property.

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

Avalonia 12.2.1: .NET build and Linux headless test. No native window test.

## Sources <!-- casebook:sources -->

- [StyledProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledProperty.cs>)
- [DirectProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/DirectProperty.cs>)
- [AvaloniaObject.SetAndRaise](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L749-L774>)
- [Button: read-only IsPressed registration](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L83-L96>)
