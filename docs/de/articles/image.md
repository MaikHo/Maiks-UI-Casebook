# Image: Ganzes Bild zeigen oder die Fläche füllen?

Ein breites Bild soll in eine quadratische Vorschau. `Uniform` zeigt alle drei Farbstreifen und lässt oben und unten Platz. `UniformToFill` füllt das Quadrat und schneidet dafür seitlich etwas ab. Beide Varianten erhalten das Seitenverhältnis. Für ein Bild, dessen Rand wichtig ist, würde ich `Uniform` wählen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Image**. Vergleiche dieselbe 160 × 80 große Zeichnung in zwei 120 × 120 großen Bereichen: links und rechts sind im ersten Bild Farbstreifen sichtbar, im zweiten bleibt nur die blaue Mitte. Alle Maße sind logische Einheiten, keine Zusage über Gerätepixel.

## Dateien in Lesereihenfolge <!-- casebook:example -->

`ImageFitView.axaml` enthält die beiden gleich großen Vorschauflächen und setzt pro `Image` eine andere Stretch-Variante. Der graue Hintergrund gehört zum `Grid` und macht den freien Platz sichtbar.

{{code path="ImageFitView.axaml" region="image-fit-view"}}

`ImageFitView.axaml.cs` baut die Zeichnung lokal aus drei Rechtecken. Der Konstruktor weist dieselbe `DrawingImage` beiden Controls als `Source` zu. Das Beispiel braucht weder eine Bilddatei noch einen DataContext oder ein ViewModel. In einer datengetriebenen Ansicht kann stattdessen eine Bildquelle an `Source` gebunden werden.

{{code path="ImageFitView.axaml.cs" region="image-fit-source"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe prüft Objektzuordnung, Stretch-Einstellungen und Größen im quadratischen Layout: 120 × 60 für `Uniform`, quadratische Layoutfläche für `UniformToFill`, und Größe null nach Entfernen der Quelle ohne feste Größe am `Image`. Die mittige Beschneidung geht aus der gepinnten Render-Implementierung hervor. Die Probe wertet keine Pixel aus und prüft keine native Darstellung auf HiDPI, Touch oder Screenreadern.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: Image](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Image.cs) · [DrawingImage](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/DrawingImage.cs) · [Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)
