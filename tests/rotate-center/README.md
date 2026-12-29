# Optional developer diagnostic: rotation center changes

Two isolated .NET 10 projects compile the same original MIT Program.cs against Avalonia.Headless 12.2.1 and 12.2.2. No ViewModel is needed: RotateTransform is the observed object. A public Changed handler updates a previously stored matrix. The diagnostic transforms the same point (10,0) with the freshly read and cached matrices, comparing both mathematical values and event counts.

From the repository root:

```sh
dotnet restore tests/rotate-center/old --locked-mode
dotnet run --project tests/rotate-center/old --no-restore -c Release -- old
dotnet restore tests/rotate-center/new --locked-mode
dotnet run --project tests/rotate-center/new --no-restore -c Release -- new
```

Expected: After CenterX=10 and CenterY=5 at 90°, the directly read matrix yields (15,5). In 12.2.1 the event-driven cache stays at (0,10); in 12.2.2 it follows the matrix. Setting CenterY=5 again does not raise an extra Changed event. Angle=180 updates both; the separate MatrixTransform control case reports the first translation once. Deviations throw an exception.

Linux x64, SDK 10.0.404, Runtime 10.0.15; public object API in a headless environment only, no visual control, frame or native window test. Lock files are identical to the existing [Track diagnostic](../track-drag-timing/README.md), which documents checked package MIT declarations and their limits. No new delivery dependency, third-party code or asset adoption, or binary publication.
