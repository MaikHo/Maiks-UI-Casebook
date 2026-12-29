# Optional developer diagnostic: Color.TryParse and SolidColorBrush

Two locked .NET 10 projects compile the same original MIT Program.cs with Avalonia.Headless 12.2.1 and 12.2.2. The program parses synthetic color inputs, constructs a SolidColorBrush and checks its ARGB value. No window or ViewModel is needed for this value diagnostic.

From the repository root:

```sh
dotnet restore tests/color-parse/old --locked-mode
dotnet run --project tests/color-parse/old -c Release --no-restore -- old
dotnet restore tests/color-parse/new --locked-mode
dotnet run --project tests/color-parse/new -c Release --no-restore -- new
```

Ten cases per package: three equal valid controls, six differing values outside 0..1 or 0..100%, and one rejected numeric RGB value. In 12.2.1 conversion outside the byte range depends on runtime behavior; these values apply to the observed Linux x64 run (.NET SDK 10.0.404, runtime 10.0.15). 12.2.2 explicitly clamps alpha and percentage values. This does not test all CSS formats or application input validation. No headless platform initialization, window, rendered color or native execution. Lock files identical to the [Track diagnostic](../track-drag-timing/README.md); reviewed MIT package declarations, no new delivery dependency or third-party code.
