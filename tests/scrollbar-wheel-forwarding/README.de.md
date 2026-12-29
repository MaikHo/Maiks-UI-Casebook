# Optionale Entwicklerdiagnose: ScrollBar-Radereignis und Presenter

Zwei versionierte Projekte kompilieren dieselbe eigene MIT-`Program.cs` gegen Avalonia.Headless 12.2.1 und 12.2.2. Ein kleines selbst erstelltes ScrollViewer-Template enthält ScrollBar und `ProbePresenter`. Die ScrollBar erhält ein explizit erzeugtes Routed Event mit `Delta.Y = -1`; der Presenter zeichnet das neue Ereignis auf und führt die Framework-Implementierung aus. Der zweite bereits behandelte Aufruf darf nicht erneut weitergereicht werden. `CASE_1222` aktiviert lediglich die in 12.2.2 vorhandenen Rohmetadaten. Keine eigene fachliche Scrollberechnung oder künstliche ViewModel-Schicht.

Vom Repository-Stamm:

```sh
dotnet restore tests/scrollbar-wheel-forwarding/old --locked-mode
dotnet run --project tests/scrollbar-wheel-forwarding/old --no-restore -c Release
dotnet restore tests/scrollbar-wheel-forwarding/new --locked-mode
dotnet run --project tests/scrollbar-wheel-forwarding/new --no-restore -c Release
```

In beiden Versionen: `originalHandled=True; sameObject=False; deltaY=-1; offsetY=50; calls=1`. In 12.2.1 fehlen die neuen Metadaten in der API. In 12.2.2 zusätzlich `format=MacOS; unit=Pixels; rawY=-8; inertial=True`. Abweichungen lösen eine Ausnahme aus. Linux x64, SDK 10.0.404, Runtime 10.0.15; Headless, kein nativer Pointer- oder Geräteeingabetest. Die Rohdaten wurden künstlich gesetzt. Reguläre Beispiele und ihr Test-/Liefergraph bleiben unverändert.

## Abhängigkeit und Herkunft

Beide unveränderten Paketgraphen sind in `packages.lock.json` festgehalten. Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz, Avalonia.Remote.Protocol (12.2.1 bzw. 12.2.2), HarfBuzzSharp 8.3.1.3 und seine vier NativeAssets-Pakete, MicroCom.Runtime 0.11.7 und das Buildwerkzeug Avalonia.BuildServices 12.0.0 deklarieren MIT in den tatsächlichen NuGet-nuspec-Dateien. Das ist keine Lizenzbestimmung für eingebettete Fonts und native Bestandteile. Keine externen Dateien, Font-/Binärdateien, Assets oder gebauten Diagnoseartefakte übernommen oder veröffentlicht. Die Projekte sind optionale Entwicklungsprüfungen, keine ausgelieferten Beispiele oder neuen Lieferabhängigkeiten.
