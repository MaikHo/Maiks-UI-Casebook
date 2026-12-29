# Optional developer diagnostic: Thumb hit area

This standalone original MIT example needs no application ViewModel. It creates a Thumb and its template directly in C#; all geometry is view state. It is not the Fluent2 ScrollBar template or a ScrollViewer test. Read `Program.cs` from the top: initialize Headless, create each Thumb, select the transformed visual, show the Window, then send pointer input to the measured layout bounds. The press at the visible strip is a positive control for the same transformed Thumb. The transparent Panel is a separate full-sized input surface; the drawing is a Border scaled inside it.

From the repository root:

```sh
dotnet restore tests/thumb-hit-area --locked-mode
dotnet run --project tests/thumb-hit-area --no-restore -c Release
```

Expected output (tuple: DragStarted calls, sum of the one-axis DragDelta for the single move):

```text
vertical: whole-center=(0, 0); whole-visible=(1, 30); drawing-center=(1, 30)
horizontal: whole-center=(0, 0); whole-visible=(1, 30); drawing-center=(1, 30)
```

The Thumb keeps its layout size of 18×90 or 90×18 layout units. The visible strip occupies a third of its thickness at the edge with an explicitly chosen transform origin. In the first case, pressing its unscaled center misses the transformed input surface. Pressing the visible strip does work. In the third case, pressing the unscaled center of the Thumb with the drawing transformed inside the transparent Panel works. The event vector is **not** ScrollViewer.Offset or a measurement of a native mouse. The sample does not test the actual Fluent2 template, scrolling, animation, expansion, touch, screen readers or any native platform.

## Dependency and source boundary

Actual Linux x64 Headless: Avalonia 12.2.1, SDK 10.0.404 / Runtime 10.0.15. The locked graph is identical to `tests/listbox-scroll-provider/old/packages.lock.json`. The existing inspected MIT package declarations apply to Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz, Avalonia.Remote.Protocol, HarfBuzzSharp 8.3.1.3, its four NativeAssets packages, MicroCom.Runtime 0.11.7, and build tool Avalonia.BuildServices 12.0.0. This does not certify all embedded native or font assets. No foreign source, package binary, font or build output is included; the example delivery graph is unchanged. For the actual theme change, see [Avalonia #23217](https://github.com/AvaloniaUI/Avalonia/pull/23217) and the separate documentation section.
