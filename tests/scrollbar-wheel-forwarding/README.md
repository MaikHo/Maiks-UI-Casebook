# Optional developer diagnostic: ScrollBar wheel event and presenter

Two versioned projects compile the same original MIT `Program.cs` against Avalonia.Headless 12.2.1 and 12.2.2. A small original ScrollViewer template contains a ScrollBar and `ProbePresenter`. The ScrollBar receives an explicitly constructed routed event with `Delta.Y = -1`; the presenter records the new event and runs the framework implementation. The second pre-handled event must not be forwarded again. `CASE_1222` enables only the raw metadata API present in 12.2.2. No custom domain scrolling calculation or artificial ViewModel layer.

From the repository root:

```sh
dotnet restore tests/scrollbar-wheel-forwarding/old --locked-mode
dotnet run --project tests/scrollbar-wheel-forwarding/old --no-restore -c Release
dotnet restore tests/scrollbar-wheel-forwarding/new --locked-mode
dotnet run --project tests/scrollbar-wheel-forwarding/new --no-restore -c Release
```

Both versions: `originalHandled=True; sameObject=False; deltaY=-1; offsetY=50; calls=1`. The new metadata API is absent in 12.2.1. In 12.2.2 additionally `format=MacOS; unit=Pixels; rawY=-8; inertial=True`. Mismatches throw an exception. Linux x64, SDK 10.0.404, Runtime 10.0.15; headless, not native pointer or device input. The raw values were synthetic. Regular examples and their test/delivery dependency graph are unchanged.

## Dependencies and provenance

Both unchanged package graphs are pinned in `packages.lock.json`. Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz, Avalonia.Remote.Protocol (12.2.1 or 12.2.2), HarfBuzzSharp 8.3.1.3 and its four NativeAssets packages, MicroCom.Runtime 0.11.7, and build tool Avalonia.BuildServices 12.0.0 declare MIT in the actual NuGet nuspec files. This is not a license determination for embedded fonts or native components. No external files, fonts, binaries, assets or built diagnostic artifacts were adopted or published. These are optional developer diagnostics, not shipped examples or new delivered dependencies.
