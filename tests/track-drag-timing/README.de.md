# Optionale Entwicklerdiagnose: Drag-Timing am Track

Kein neues ausgeliefertes Beispiel oder neue Lieferabhängigkeit. Zwei isolierte .NET-10-Projekte kompilieren dieselbe eigene MIT-`Program.cs` gegen die tatsächlichen Avalonia.Headless-Pakete 12.2.1 und 12.2.2. Das Programm erzeugt Track und Thumb, misst und ordnet einmal an, löst öffentliche Routed Drag Events ohne Zwischen-Arrange aus und ordnet danach neu an. Ein ViewModel ist nicht nötig: Die Werte sind Control-Zustand. Kein nativer Eingabeablauf und kein neues Custom Control.

Vom Repository-Stamm:

```sh
dotnet restore tests/track-drag-timing/old --locked-mode
dotnet run --project tests/track-drag-timing/old --no-restore -c Release -- old
dotnet restore tests/track-drag-timing/new --locked-mode
dotnet run --project tests/track-drag-timing/new --no-restore -c Release -- new
```

Erwartete normale/umgekehrte Wertfolgen: 12.2.1 240,320,400 / 160,80,0 (50 Layouteinheiten); 12.2.2 240,280,280 / 160,120,120 (20 Einheiten). Abweichungen lösen eine Ausnahme aus. Linux x64, SDK 10.0.404, Runtime 10.0.15. Keine nativen Fenster, Pointer/Capture-, Theme-, Deferred- oder Range-Change-Laufzeitprüfung; Originaltests für weitere Fälle separat gelesen.

## Abhängigkeits- und Artefaktgrenze

In beiden gesperrten Paketgraphen deklarieren Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz und Avalonia.Remote.Protocol (jeweils 12.2.1/12.2.2), HarfBuzzSharp samt Linux-/macOS-/Win32-/WebAssembly-NativeAssets (8.3.1.3), MicroCom.Runtime 0.11.7 und das Buildwerkzeug Avalonia.BuildServices 12.0.0 MIT in den tatsächlichen NuGet-nuspec-Dateien. Das ist Paketmetadaten-Nachweis, keine Lizenzbestimmung für eingebettete Fonts oder native Bestandteile. Keine Font- oder Binärdatei übernommen oder veröffentlicht, keine Diagnoseabhängigkeit in ausgelieferten Beispielen. Genaue Versionen und Inhaltshashes stehen in den Lock-Dateien. Keine Fremdcode-/Assetübernahme.
