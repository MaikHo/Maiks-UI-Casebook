# Viewbox: fit, fill or keep the original size

A `Viewbox` scales one child. Here, a wide turquoise **100 × 50** panel sits inside a dark **120 × 100** frame. The border around the panel makes it easier to see how the modes differ.

## Properties and size <!-- casebook:type-and-api -->

| Setting | Geometry in this example |
| --- | --- |
| `Uniform` | 120 × 60. The aspect ratio is preserved and some space is left unused. |
| `UniformToFill` | 200 × 100 before clipping. The aspect ratio is preserved, but the panel extends past the sides of the frame. |
| `Fill` | 120 × 100. The panel fills the frame and changes aspect ratio. |
| `Uniform` with `DownOnly` | 100 × 50. The smaller child is not scaled up. |

In Avalonia 12.2.1, the defaults are `Uniform`, `StretchDirection.Both` and `ClipToBounds=true`. The control measures the child separately and scales it through an internal visual container. It does not rearrange rows and columns for a narrow window.

If an explicit transformation should instead affect how much layout space the child requests, see [LayoutTransformControl: child measurement and pixel rounding](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/#layout-transform-rounding).

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **Viewbox**. Compare the four dark frames. Widen the window if they do not all fit on the same row. **Uniform** shows the entire panel and its border. **UniformToFill** is intended to fill the frame and clip at the sides. **Fill** makes the panel look taller; **DownOnly** keeps the original size here.

## Where each snippet goes <!-- casebook:example -->


The settings live in `BadgeScaleView.axaml`. The outer `Border` allocates the same space in each case. The inner `Border` is the content being scaled. `BadgeScaleView.axaml.cs` only loads the view; `Program.cs` places it in the example window. There is no input or saved selection that needs a model or view model. **Fit and cover:** Both modes preserve the aspect ratio. Choose whether all content should stay visible or the frame should be filled.

{{code path="BadgeScaleView.axaml" region="fit-and-cover"}}

**Stretch and avoid upscaling:** `Fill` adjusts each axis separately; `DownOnly` limits the direction of scaling.

{{code path="BadgeScaleView.axaml" region="distortion-and-no-upscale"}}

[Complete example project](../../../examples/control-basics/README.md)

## Checks and limits <!-- casebook:verification -->

[Layout fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

The headless test checks the original child size, transformed geometry and clipping setting. It does not check the actual rendered pixels, native high-DPI scaling or screen readers.

## Sources <!-- casebook:sources -->

Avalonia 12.2.1 sources: [Viewbox implementation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Viewbox.cs) and [Stretch values](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Stretch.cs).
