# Image: Show the whole image or fill the frame?

A wide image must fit into a square preview. `Uniform` shows all three color bands and leaves space above and below. `UniformToFill` fills the square and crops the sides instead. Both preserve the aspect ratio. Use `Uniform` when the edges carry information.

## StretchDirection: layout bounds are not the drawing rectangle <!-- casebook:stretch-direction-rectangles -->

“Uniform shows the entire image” describes the example above with the default `StretchDirection.Both`. With `UpOnly`, the image cannot shrink even when `Uniform` would otherwise fit it. With `DownOnly`, the image cannot grow even if `UniformToFill` needs extra scale. `Image.MeasureOverride` uses the direction, but `ArrangeOverride` calls `Stretch.CalculateSize` without a direction in the checked versions (default Both). `Render` recalculates the scale with the direction, intersects the destination rectangle with its own bounds and derives the source rectangle from that result.

The [developer check #432](https://github.com/MaikHo/Maiks-UI-Casebook/issues/432) uses a private `IImage` test implementation with the same 160 × 80 size as the original drawing. Six independent Image instances each receive 120 × 120 for measure and arrange. Their actual `Render` method is then called using a `DrawingGroup` drawing context. The check captures the arguments delivered to `IImage.Draw` instead of reimplementing the formula. `DesiredSize` is the requested space; `Bounds.Size` is the arranged size. Rectangles are `(x, y, width, height)` in their respective local logical coordinates.

| Stretch / direction | DesiredSize | Bounds.Size | Source in drawing | Destination in Image |
| --- | --- | --- | --- | --- |
| Uniform / Both | 120 × 60 | 120 × 60 | (0, 0, 160, 80) | (0, 0, 120, 60) |
| UniformToFill / Both | 120 × 120 | 120 × 120 | (40, 0, 80, 80) | (0, 0, 120, 120) |
| Fill / Both | 120 × 120 | 120 × 120 | (0, 0, 160, 80) | (0, 0, 120, 120) |
| None / Both | 120 × 80 | 120 × 80 | (20, 0, 120, 80) | (0, 0, 120, 80) |
| Uniform / UpOnly | 120 × 80 | 120 × 60 | (20, 10, 120, 60) | (0, 0, 120, 60) |
| UniformToFill / DownOnly | 120 × 80 | 120 × 120 | (20, 0, 120, 80) | (0, 20, 120, 80) |

The concrete UpOnly case crops the original image centrally along both axes; DownOnly can crop part of the width while leaving vertical space. Equal layout bounds or the same Stretch enum do not therefore prove that the same source region is displayed. The check also establishes that a removed source and zero-size bounds do not cause another draw call on the synthetic image.

Five relevant original files are byte-identical in 12.2.1 and 12.2.2. The own Linux headless check using Avalonia 12.2.1 actually runs Measure, Arrange and Render, but the test drawing context does not draw pixels of the artificial IImage. No 12.2.2 execution, screenshot, HiDPI, native or accessibility evidence. The existing example view and all delivered dependencies remain unchanged.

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

- [Image.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Image.cs>)
- [Stretch.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Stretch.cs>)
- [IImage.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/IImage.cs>)
- [DrawingContext.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/DrawingContext.cs>)
- [MediaExtensions.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/MediaExtensions.cs>)
- [Image.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Image.cs>)
- [Stretch.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Stretch.cs>)
- [IImage.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/IImage.cs>)
- [DrawingContext.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/DrawingContext.cs>)
- [MediaExtensions.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/MediaExtensions.cs>)
