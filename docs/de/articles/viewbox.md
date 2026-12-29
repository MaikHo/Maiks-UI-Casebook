# Viewbox: Inhalt einpassen, füllen oder unvergrößert lassen

Eine `Viewbox` skaliert genau ein Kind. In diesem Beispiel liegt eine türkisfarbene, breite Fläche von **100 × 50** in einem dunklen Rahmen von **120 × 100**. Der Rand um die Fläche macht sichtbar, worin sich die Modi unterscheiden.

## Eigenschaften und Größe <!-- casebook:type-and-api -->

| Einstellung | Geometrie im Beispiel |
| --- | --- |
| `Uniform` | 120 × 60. Das Seitenverhältnis bleibt erhalten, im Rahmen bleibt Platz frei. |
| `UniformToFill` | 200 × 100 vor dem Zuschnitt. Das Seitenverhältnis bleibt erhalten, die Fläche reicht seitlich über den Rahmen hinaus. |
| `Fill` | 120 × 100. Der Rahmen wird gefüllt, aber das Seitenverhältnis ändert sich. |
| `Uniform` mit `DownOnly` | 100 × 50. Das kleinere Kind wird nicht vergrößert. |

In Avalonia 12.2.1 sind `Uniform`, `StretchDirection.Both` und `ClipToBounds=true` die Standards. Das Kind wird separat gemessen und anschließend über einen internen visuellen Container skaliert. Das ist keine neue Aufteilung von Zeilen und Spalten für ein schmales Fenster.

Wenn stattdessen eine explizite Transformation den Platzbedarf des Kindes beeinflussen soll, siehe [LayoutTransformControl: Kindmessung und Pixelrundung](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/#layout-transform-rounding).

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Viewbox**. Vergleiche die vier dunklen Rahmen. Mach das Fenster breiter, wenn nicht alle vier Karten nebeneinander passen. Bei **Uniform** ist die ganze Fläche mit Rand sichtbar. **UniformToFill** soll den Rahmen ausfüllen und seitlich zuschneiden. Bei **Fill** wirkt die Fläche höher; **DownOnly** lässt bei diesem Platz die ursprüngliche Größe stehen.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->


Die Einstellungen stehen in `BadgeScaleView.axaml`. Der äußere `Border` stellt pro Karte denselben Platz bereit. Der innere `Border` ist der skalierte Inhalt. `BadgeScaleView.axaml.cs` lädt nur die View; `Program.cs` hängt sie als Beispiel ins Fenster ein. Es gibt keine Eingabe oder gespeicherte Auswahl, für die ein Model oder ViewModel nötig wäre. **Einpassen und ausfüllen:** Beide Modi bewahren das Seitenverhältnis. Entscheidend ist, ob der gesamte Inhalt sichtbar bleiben oder der Rahmen gefüllt werden soll.

{{code path="BadgeScaleView.axaml" region="fit-and-cover"}}

**Verzerren und nicht vergrößern:** `Fill` passt beide Achsen getrennt an; `DownOnly` begrenzt, in welche Richtung skaliert wird.

{{code path="BadgeScaleView.axaml" region="distortion-and-no-upscale"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

Der Headless-Test prüft die ursprüngliche Kindergröße, die transformierte Geometrie und die Einstellung für das Abschneiden. Er prüft keine tatsächlich gerenderten Pixel, keine native Skalierung auf hochauflösenden Bildschirmen und keinen Screenreader.

## Quellen <!-- casebook:sources -->

Quellen für Avalonia 12.2.1: [Viewbox-Implementierung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Viewbox.cs) und [Stretch-Werte](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Stretch.cs).
