# Optionale Implementierungsdiagnose: Lebensdauer des Render-Timers

Isolierte Entwicklerdiagnose, keine unterstützte Avalonia-Produkt-API und
keine zusätzliche Abhängigkeit der ausgelieferten Beispiele. Die Reflexion
dient ausschließlich der Beobachtung der privaten Implementierung der
tatsächlichen Avalonia-Pakete 12.2.1/12.2.2. Der direkte Kompilierungsversuch
mit `new SleepLoopRenderTimer(60)` und Zugriff auf `Tick` in 12.2.1
scheiterte an der Referenzassembly (CS1729/CS0122). Verwende die Reflexion
nicht als Entwurfsmuster für Anwendungen.

Vom Repository-Stamm mit .NET 10 SDK:

```sh
dotnet restore tests/render-timer-lifecycle/old --locked-mode
dotnet run --project tests/render-timer-lifecycle/old --no-restore -c Release -- old
dotnet restore tests/render-timer-lifecycle/new --locked-mode
dotnet run --project tests/render-timer-lifecycle/new --no-restore -c Release -- new
```

Beide Projekte verwenden dieselbe eigene `Program.cs` mit getrennten
gesperrten Paketständen. Jeder Prozess erfasst den tatsächlichen
Callback-Thread, leert Tick, beobachtet mit Join (250 ms), dass der
Hintergrundthread nicht endet, und prüft beim Wiederaufnehmen dieselbe
Threadinstanz. Nur das neue Paket implementiert IDisposable; es beendet
den Thread nach Dispose innerhalb des fünfsekündigen Join und ignoriert
ein später gesetztes nicht-null Tick. Der alte Prozess endet trotz seines
Hintergrundthreads regulär. Die begrenzten Join-Aufrufe sind Beobachtungen
und keine Leistungsmessung. Keine vollständige Headless-Session,
Zeichnung, native Fenster oder beliebig konkurrierende Setter/Dispose
geprüft.

Tatsächlich Linux x64 / .NET SDK 10.0.404 / Runtime 10.0.15, zunächst
vier Versionsläufe (je zwei), anschließend je zwei Läufe der finalen
Locked-Projekte. Erfolgreiche Diagnose-Builds: 0 Fehler/0 Warnungen.
Avalonia und Avalonia.Remote.Protocol (12.2.1/12.2.2),
MicroCom.Runtime 0.11.7 sowie das reine Buildwerkzeug
Avalonia.BuildServices 12.0.0 deklarieren MIT in ihren nuspec-Dateien.
Exakte Versionen und Inhaltshashes stehen in beiden Lock-Dateien.
Keine Fremdcode-/Assetübernahme; keine Änderung am Beispiel-/CI-Paketgraphen.
