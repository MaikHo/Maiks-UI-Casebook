# Optionale Entwicklerdiagnose: TextDecorations und Threadbindung

Zwei gesperrte .NET-10-Projekte kompilieren dieselbe eigene MIT-Datei Program.cs mit Avalonia.Headless 12.2.1 bzw. 12.2.2. Das Programm startet zwei echte Threads und prüft Objektidentität, CheckAccess, Location-Lesezugriff und die Änderung einer vordefinierten Sammlung (wird zurückgesetzt).

```sh
dotnet restore tests/text-decoration-affinity/old --locked-mode
dotnet run --project tests/text-decoration-affinity/old -c Release --no-restore -- old
dotnet restore tests/text-decoration-affinity/new --locked-mode
dotnet run --project tests/text-decoration-affinity/new -c Release --no-restore -- new
```

12.2.1: gleicher Preset auf beiden Threads; Zugriff auf die Location dort scheitert. 12.2.2: getrennte Presets, eigener Zugriff gelingt. In beiden Versionen bleibt eine Dekoration des anderen Threads unzugänglich und eine veränderte Vorgabe auf demselben Thread für weitere Abrufe sichtbar. Eigene Dekoration bleibt unabhängig. Keine Headless-Plattforminitialisierung, Fenster, Rendering, native Ausführung oder konkurrierenden Schreibzugriffe; geprüft auf Linux x64 mit SDK 10.0.404 / Runtime 10.0.15. Lockfiles entsprechen der vorhandenen [Farbdiagnose](../color-parse/README.de.md); keine neue Lieferabhängigkeit.

Alle 24 Paket-/Versionszuordnungen der beiden Lockfiles deklarieren MIT in der jeweiligen NuSpec; die optionalen Entwicklerabhängigkeiten werden nicht über Pages ausgeliefert. Dies ist keine vollständige Lizenzprüfung nativer Bestandteile.
