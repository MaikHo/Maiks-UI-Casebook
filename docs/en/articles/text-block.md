# TextBlock: Wrapping and ellipsis with constrained width

A status message contains more text than a small area can display. With `TextBlock`, you can decide whether it occupies multiple lines or displays a shortened representation. The complete string is preserved in both cases.

## Which property does what? <!-- casebook:type-and-api -->

| Setting | Behavior |
| --- | --- |
| `TextWrapping="NoWrap"` | No automatic line wrapping. Without trimming, text can exceed the available width. |
| `TextWrapping="Wrap"` | Text wraps at the available line width. |
| `TextTrimming="CharacterEllipsis"` | When necessary, the layout line is shortened at a character boundary with an ellipsis. |

The available width needs to be constrained. A horizontal StackPanel can measure a child with unlimited width along its stacking direction; setting `TextWrapping` alone does not force wrapping there. Use a fixed width, a suitable Grid column or `MaxWidth`, for example. Padding also reduces the width available for text.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **TextBlock**. Both status displays use the same text and are 140 layout units wide. The first wraps; the second remains on one line and displays an ellipsis. Increase both widths in XAML and enlarge the window: with enough space, the complete text fits on one line in both displays.

## Where do the excerpts belong? <!-- casebook:example -->

In `TextWidthView.axaml`, the complete sample string is defined on the first TextBlock. The second display reads its `Text` through an ElementName binding. This demonstrates two layouts of the same data without creating an artificial view model.

{{code path="TextWidthView.axaml" region="text-width"}}

`TextWidthView.axaml.cs` loads the view. `Program.cs` creates it as the content of the **TextBlock** tab. In a real application, a string property in a view model could be the source instead.

{{code path="TextWidthView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Linux headless check with Avalonia 12.2.1 inspects `TextLayout.TextLines` and `HasCollapsed` at 140 and 800 layout units. It also compares both `Text` properties with the original string. A larger window is part of the wide-state test arrangement. This establishes layout behavior, not native pixel, font, screen-reader or copy behavior. Use [SelectableTextBlock](https://maikho.github.io/Maiks-UI-Casebook/en/controls/selectable-text-block/) for selectable diagnostics and [TextBox](https://maikho.github.io/Maiks-UI-Casebook/en/controls/text-box/) for editing.

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [TextBlock](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBlock.cs) (MeasureOverride, ArrangeOverride, Padding) · [TextLayout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/TextFormatting/TextLayout.cs) (line creation and trimming) · [StackPanel](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/StackPanel.cs) (MeasureOverride).
