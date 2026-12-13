# Canvas: Feste Koordinaten und Abstände zum Rand unterscheiden

Zwei gleich hohe Flächen sind 160 bzw. 200 DIP breit. In beiden sitzt die violette Marke links oben. Die goldene bleibt am selben Ort. Die grüne rückt bei der breiteren Fläche nach rechts, weil ihr Abstand zum rechten Rand gleich bleibt.

## Was bedeutet die Position? <!-- casebook:type-and-api -->

Die Koordinaten gehören zum `Canvas`, nicht zum Fenster. `Canvas.Left` und `Canvas.Top` setzen den Abstand vom linken bzw. oberen Rand. Nur wenn die entsprechende Angabe fehlt, verwendet Avalonia `Canvas.Right` bzw. `Canvas.Bottom`. Fehlen beide Angaben einer Achse, beginnt das Kind dort bei 0. Das Canvas misst seine Kinder ohne Größenbeschränkung und meldet dafür selbst keine gewünschte Inhaltsgröße. In diesem Beispiel geben wir der Fläche deshalb feste Breite und Höhe. Für ein Formular mit automatisch ausgerichteten Feldern eignet sich eher ein [Grid](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/).

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Canvas**. Die goldene Marke beginnt immer bei (28, 16), obwohl auch die gegenüberliegenden Anker gesetzt sind. Die grüne ist 24 DIP breit, 16 DIP hoch und sitzt 12 DIP vom rechten bzw. 10 DIP vom unteren Rand entfernt. Bei 160 DIP Breite beginnt sie bei (124, 70), bei 200 DIP bei (164, 70).

## Was gehört in welche Datei? <!-- casebook:example -->

Die drei Marken sind direkte `Border`-Kinder des Panels. `CanvasAnchorsView.axaml` setzt Größe und Abstände; es gibt kein ViewModel und kein Binding.

{{code path="CanvasAnchorsView.axaml" region="canvas-anchors"}}

`CanvasAnchorsView.axaml.cs` lädt die Ansicht. `Program.cs` legt diese View in den Beispielreiter.

{{code path="CanvasAnchorsView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test prüft die tatsächlichen Positionen und Größen aller sechs Marken. Der ausgeführte CI-Nachweis steht im zugehörigen Pull Request. Native Darstellung, Touch und Screenreader sind nicht Teil dieses Tests.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: Measure und Arrange in Canvas](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Canvas.cs#L145-L199).
