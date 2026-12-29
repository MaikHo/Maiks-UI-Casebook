# Optionale Entwicklerdiagnose: Trefferfläche des Thumb

Das eigenständige MIT-Beispiel erzeugt einen Thumb und sein Template direkt in C#. Es braucht kein ViewModel, die Geometrie gehört zur View. Kein Fluent2-ScrollBar-Template und kein ScrollViewer-Test. `Program.cs` der Reihe nach lesen: Headless initialisieren, Thumb erzeugen, die skalierte Ebene festlegen, Fenster anzeigen und Eingaben relativ zu den gemessenen Layoutgrenzen auslösen. Der Klick auf den sichtbaren Streifen ist die Positivkontrolle am selben skalierten Thumb. Das transparente Panel bildet eine unskalierte Trefferfläche; ein Border darin ist die skalierte Zeichnung.

Vom Repository-Hauptverzeichnis aus:

```sh
dotnet restore tests/thumb-hit-area --locked-mode
dotnet run --project tests/thumb-hit-area --no-restore -c Release
```

Erwartete Ausgabe (Tupel: Anzahl DragStarted-Aufrufe, Summe des einachsigen DragDelta der einzelnen Bewegung):

```text
vertical: whole-center=(0, 0); whole-visible=(1, 30); drawing-center=(1, 30)
horizontal: whole-center=(0, 0); whole-visible=(1, 30); drawing-center=(1, 30)
```

Die Layoutgröße bleibt 18×90 beziehungsweise 90×18 Layouteinheiten. Der sichtbare Streifen nimmt mit explizitem Transformationsursprung ein Drittel der Dicke am Rand ein. Beim ersten Fall trifft ein Klick in der unskalierten Mitte die transformierte Eingabefläche nicht. Der sichtbare Streifen lässt sich ziehen. Im dritten Fall funktioniert derselbe Mittelklick auf den Thumb mit transformierter Zeichnung im transparenten Panel. Der Ereignisvektor ist **kein** ScrollViewer.Offset und keine Messung einer nativen Maus. Das tatsächliche Fluent2-Template, Scrollen, Animationen, Aufklappen, Touch, Screenreader und native Plattformen werden nicht getestet.

## Abhängigkeiten und Quellenabgrenzung

Tatsächlicher Linux-x64-Headless-Lauf: Avalonia 12.2.1, SDK 10.0.404 / Runtime 10.0.15. Der gelockte Graph entspricht `tests/listbox-scroll-provider/old/packages.lock.json`. Die überprüften MIT-Paketdeklarationen gelten für Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz, Avalonia.Remote.Protocol, HarfBuzzSharp 8.3.1.3, dessen vier NativeAssets-Pakete, MicroCom.Runtime 0.11.7 und Build-Werkzeug Avalonia.BuildServices 12.0.0. Keine vollständige Lizenzprüfung eingebetteter nativer oder Font-Assets. Kein fremder Quellcode, Paket-Binary, Font oder Build-Ergebnis wird übernommen; der Auslieferungsgraph der Beispiele bleibt unverändert. Die echte Templatekorrektur steht in [Avalonia #23217](https://github.com/AvaloniaUI/Avalonia/pull/23217) und im getrennten Dokumentationsabschnitt.
