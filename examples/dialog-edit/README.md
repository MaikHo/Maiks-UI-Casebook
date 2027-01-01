# Edit a display name in a dialog

With .NET 10: `dotnet run --project examples/dialog-edit`. No file persistence or dependencies beyond the existing Avalonia stack.

The Cancel button explicitly calls `Close(null)` so a previously vetoed close does not apply its old result. The test injects a closing veto; the normal sample does not.
