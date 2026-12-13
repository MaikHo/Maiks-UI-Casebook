# Image: Show the whole image or fill the frame?

A wide image must fit into a square preview. `Uniform` shows all three color bands and leaves space above and below. `UniformToFill` fills the square and crops the sides instead. Both preserve the aspect ratio. Use `Uniform` when the edges carry information.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Image**. Compare the same 160 × 80 drawing in two 120 × 120 frames: the first image shows the bands on both sides; the second shows only the blue center. These are logical units, not device pixels.

## Files in reading order <!-- casebook:example -->

`ImageFitView.axaml` defines two equal preview areas and selects a different stretch mode for each `Image`. The gray `Grid` background makes the unfilled space visible.

{{code path="ImageFitView.axaml" region="image-fit-view"}}

`ImageFitView.axaml.cs` draws a local sample from three rectangles. The constructor assigns the same `DrawingImage` to both controls as their `Source`. The sample needs no image file, DataContext, or ViewModel. A data-driven view can bind its image source to `Source` instead.

{{code path="ImageFitView.axaml.cs" region="image-fit-source"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check covers source identity, stretch settings, and size in a square layout: 120 × 60 for `Uniform`, a square layout footprint for `UniformToFill`, and zero size when the source is removed from an `Image` without explicit dimensions. Center cropping follows from the pinned render implementation. The check does not inspect pixels, native HiDPI rendering, touch, or screen readers.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: Image](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Image.cs) · [DrawingImage](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/DrawingImage.cs) · [Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)
