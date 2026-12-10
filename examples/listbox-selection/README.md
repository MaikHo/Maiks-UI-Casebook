# ListBox: bind a selection

[Deutsch](README.de.md)

From the repository root, with the .NET 10 SDK and a desktop session:

```sh
dotnet restore examples/listbox-selection --locked-mode
dotnet run --project examples/listbox-selection --no-restore
```

Select **Medium**. The second line shows **Medium** instead of **No selection**.
`Option.cs` defines a row, `MainWindowViewModel.cs` supplies the rows and selection,
`MainWindow.axaml.cs` sets the DataContext, and `MainWindow.axaml` binds it.
`Program.cs` launches the window with the Fluent theme.

Avalonia 12.2.1, with all restore resolutions in `packages.lock.json`.
Example source is MIT. NuGet packages are restored separately and no binaries
are published by the Casebook website.
