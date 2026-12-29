# Optional developer diagnostic: Track drag timing

No new delivered example or dependency. Two isolated .NET 10 projects compile the same original MIT `Program.cs` against actual Avalonia.Headless 12.2.1 and 12.2.2. The program instantiates a bare horizontal Track and Thumb, measures and arranges once, raises public routed drag events without arranging between them, then arranges. No ViewModel is needed: the values are control state. This is not a native input sequence or a new custom control.

From the repository root:

```sh
dotnet restore tests/track-drag-timing/old --locked-mode
dotnet run --project tests/track-drag-timing/old --no-restore -c Release -- old
dotnet restore tests/track-drag-timing/new --locked-mode
dotnet run --project tests/track-drag-timing/new --no-restore -c Release -- new
```

Expected normal/reversed traces: 12.2.1 240,320,400 / 160,80,0 (50 layout units); 12.2.2 240,280,280 / 160,120,120 (20 units). The test throws on any unexpected value or geometry. Linux x64, SDK 10.0.404, runtime 10.0.15. No native windows, pointer/capture, themes, deferred-mode or range-change runtime tests; upstream source tests for those cases were reviewed separately.

## Dependency and artifact boundary

In both locked graphs, Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz and Avalonia.Remote.Protocol (same respective 12.2.1/12.2.2), HarfBuzzSharp and its Linux/macOS/Win32/WebAssembly native-asset packages (8.3.1.3), MicroCom.Runtime 0.11.7 and build-only Avalonia.BuildServices 12.0.0 declare MIT in their actual NuGet nuspec files. This is package metadata, not a license determination for embedded font or native assets. No font or native binaries are copied or published, no diagnostic dependency is shipped with examples. The lock files retain exact versions and content hashes. No upstream code or assets copied.
