# Optional developer diagnostic: ListBox automation scroll provider

Two versioned projects compile the same original MIT `Program.cs` against Avalonia.Headless 12.2.1 and 12.2.2. It creates a ListBox with 16 fixed-height synthetic items, a non-virtualized StackPanel and an explicitly registered `PART_ScrollViewer`. The peer is requested before layout. The existing peer's `IScrollProvider` is queried and asked to move to 50%; direct `ScrollViewer.Offset = 70` is a positive control. The template is then replaced and 100% is requested through the same provider. The assertions compare measured extent and viewport, actual offsets, reported percentages and the old and new template parts. This is a deliberately small diagnostic, not a recommended replacement for production ListBox templates.

From the repository root:

```sh
dotnet restore tests/listbox-scroll-provider/old --locked-mode
dotnet run --project tests/listbox-scroll-provider/old --no-restore -c Release
dotnet restore tests/listbox-scroll-provider/new --locked-mode
dotnet run --project tests/listbox-scroll-provider/new --no-restore -c Release
```

Both measure extent 400 and viewport 120. In 12.2.1 the provider reports false and −1, leaves the offset at zero, even though setting the ScrollViewer directly to 70 works. It still reports −1. In 12.2.2 the provider reports true and 0, sets offset 140 at 50%, reports 25% after setting the offset directly to 70, and scrolls the replacement viewer to 280 at 100%; the old viewer keeps its previous offset. Unexpected outcomes throw. Linux x64, SDK 10.0.404 / Runtime 10.0.15; Headless only, no native input, UIA/AT-SPI adapter or screen reader verification.

## Dependencies and provenance

Both package graphs are identical to the existing ScrollBar diagnostic's respective locked graphs. Actual nuspec license declarations: MIT for Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz, Avalonia.Remote.Protocol (12.2.1 or 12.2.2), HarfBuzzSharp 8.3.1.3, its four NativeAssets packages, MicroCom.Runtime 0.11.7, and build tool Avalonia.BuildServices 12.0.0. This does not establish a license for all embedded fonts/native assets. No upstream source files, images, fonts, native binaries or diagnostic build output are adopted or distributed here. The regular examples and delivered dependencies are unchanged.
