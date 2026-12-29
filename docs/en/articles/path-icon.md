# PathIcon: One vector shape, two colors

Put the same triangle next to two button labels. The two `PathIcon` controls share a shape. `Data` supplies the geometry, and `Foreground` supplies its fill in the Fluent theme. The visible label identifies the button; the triangle is not a command.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **PathIcon**. A blue triangle appears beside “Preview A” and an orange triangle beside “Preview B”. The example demonstrates presentation, not command execution.

## Files in reading order <!-- casebook:example -->

`PathIconPreviewView.axaml` defines the triangle as a `StreamGeometry` in the `UserControl` resources. `M` moves to the start, `L` draws straight segments, and `Z` closes the shape. These are geometry coordinates, not device pixels.

{{code path="PathIconPreviewView.axaml" region="path-icon-geometry"}}

In the same file, `StaticResource` resolves the shared shape for both icons. Each label is a separate `TextBlock`, and the `Button` has a matching automation name. `PathIconPreviewView.axaml.cs` loads the view; `Program.cs` adds it as a tab. No data context or view model is needed.

{{code path="PathIconPreviewView.axaml" region="path-icon-buttons"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check tests whether both icons resolve the same triangle, the Fluent template uses each fill color, and the separate label participates in the visible layout. It does not check pixels, color contrast, or native screen reader behavior.

Sharing a geometry is not the same as permitting arbitrary concurrent mutations. See the [version-specific boundary for Skia path initialization and hit testing](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/#geometry-path-initialization).

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: PathIcon](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/PathIcon.cs) · [Fluent template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/PathIcon.xaml) · [Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)
