# Speicherpfade und tatsächlicher Zugriff

[English](README.md)

Beide unabhängigen Konsolenprofile mit .NET 10 SDK vom Repository-Stamm aus starten:

```sh
dotnet restore examples/storage-uri/old/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/storage-uri/old/Probe.csproj -- old
dotnet restore examples/storage-uri/new/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/storage-uri/new/Probe.csproj -- new
```

Beide Profile führen dieselbe `Program.cs` aus. Sie vergleichen fünf künstliche Pfadzeichenfolgen, prüfen zwei Nicht-Datei-URIs und lesen eine echte lokale Datei mit künstlichem Inhalt. Das Programm erzeugt und entfernt ausschließlich seine eigene temporäre Datei samt Verzeichnis. Kein UNC-Host wird kontaktiert. Ein echtes UI-Storage-Objekt stammt vom Plattformanbieter, nicht aus Reflection; hier dient Reflection nur der Diagnose der internen Konvertierung des installierten Frameworks und zur kontrollierten lokalen Testdatenerzeugung. Kein Fenster, nativer Picker, Netzlaufwerk oder OS-Berechtigungstest. Beide Paket-Locks entsprechen vorhandenen versionsbezogenen Diagnoseprofilen. MIT-Beispiel.
