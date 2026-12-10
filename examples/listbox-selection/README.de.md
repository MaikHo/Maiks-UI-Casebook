# ListBox: eine Auswahl binden

[English](README.md)

Aus dem Hauptordner des Repositories mit .NET 10 SDK und einer Desktop-Sitzung:

```sh
dotnet restore examples/listbox-selection --locked-mode
dotnet run --project examples/listbox-selection --no-restore
```

Wähle **Medium**. Unter der Liste erscheint **Medium** statt **No selection**.
`Option.cs` definiert einen Eintrag. `MainWindowViewModel.cs` liefert die Beispiele
und hält die Auswahl. `MainWindow.axaml.cs` setzt den DataContext und
`MainWindow.axaml` bindet ihn. `Program.cs` startet das Fenster mit dem Fluent-Theme.

Avalonia 12.2.1; die aufgelösten Paketversionen stehen in `packages.lock.json`.
Der Beispielcode steht unter MIT. NuGet-Pakete werden getrennt geladen; die
Casebook-Website veröffentlicht keine Binärdateien.
