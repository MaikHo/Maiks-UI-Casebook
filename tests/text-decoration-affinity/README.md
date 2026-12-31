# Optional developer diagnostic: TextDecorations and thread affinity

Two locked .NET 10 projects compile the same original MIT Program.cs with Avalonia.Headless 12.2.1 and 12.2.2. The program starts two real threads and checks object identity, CheckAccess, reading Location and changing a predefined decoration (restored afterwards).

```sh
dotnet restore tests/text-decoration-affinity/old --locked-mode
dotnet run --project tests/text-decoration-affinity/old -c Release --no-restore -- old
dotnet restore tests/text-decoration-affinity/new --locked-mode
dotnet run --project tests/text-decoration-affinity/new -c Release --no-restore -- new
```

12.2.1: same preset across threads, reading Location fails on the second thread. 12.2.2: distinct presets, own access succeeds. Both reject access to a decoration from another thread and expose changes to the preset on the same thread. A private decoration remains independent. No Headless platform initialization, window, rendering, native execution or concurrent writes; verified on Linux x64 with SDK 10.0.404 / runtime 10.0.15. Lockfiles match the existing [color diagnostic](../color-parse/README.md); no new delivered dependency.

All 24 package/version entries in the two lockfiles declare MIT in their NuSpec; these optional developer dependencies are not shipped through Pages. This is not a full native-component license review.
