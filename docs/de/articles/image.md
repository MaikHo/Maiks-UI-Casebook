# Image: Ganzes Bild zeigen oder die Fläche füllen?

Ein breites Bild soll in eine quadratische Vorschau. `Uniform` zeigt alle drei Farbstreifen und lässt oben und unten Platz. `UniformToFill` füllt das Quadrat und schneidet dafür seitlich etwas ab. Beide Varianten erhalten das Seitenverhältnis. Für ein Bild, dessen Rand wichtig ist, würde ich `Uniform` wählen.

## StretchDirection: Layoutfläche ist nicht gleich Zeichnungsrechteck <!-- casebook:stretch-direction-rectangles -->

Die Aussage „Uniform zeigt alles“ gilt im obigen Beispiel mit dem Standard `StretchDirection.Both`. Bei `UpOnly` darf das Bild nicht verkleinert werden, obwohl `Uniform` es sonst einpassen würde. Bei `DownOnly` darf es nicht vergrößert werden, obwohl `UniformToFill` dafür Platz benötigt. `Image.MeasureOverride` verwendet die Richtung, `ArrangeOverride` ruft dagegen in den geprüften Versionen `Stretch.CalculateSize` ohne Richtung auf (Standard Both). `Render` berechnet die Skalierung erneut mit der Richtung, schneidet das Zielrechteck am eigenen Bounds-Rechteck ab und leitet das Quellrechteck daraus ab.

Die [Entwicklerprobe #432](https://github.com/MaikHo/Maiks-UI-Casebook/issues/432) verwendet eine eigene `IImage`-Testimplementierung mit der gleichen Größe 160 × 80 wie die ursprüngliche Zeichnung. Sechs unabhängige Image-Instanzen erhalten jeweils 120 × 120 zum Messen und Anordnen. Danach wird ihr tatsächliches `Render` mit dem DrawingContext eines `DrawingGroup` aufgerufen. Die Probe erfasst die übergebenen Argumente von `IImage.Draw`, anstatt die Formel selbst nachzubauen. `DesiredSize` ist der gewünschte Platz; `Bounds.Size` ist die angeordnete Fläche. Die Rechtecke sind `(x, y, Breite, Höhe)` in den jeweiligen lokalen logischen Koordinaten.

| Stretch / Richtung | DesiredSize | Bounds.Size | Quelle in der Zeichnung | Ziel im Image |
| --- | --- | --- | --- | --- |
| Uniform / Both | 120 × 60 | 120 × 60 | (0, 0, 160, 80) | (0, 0, 120, 60) |
| UniformToFill / Both | 120 × 120 | 120 × 120 | (40, 0, 80, 80) | (0, 0, 120, 120) |
| Fill / Both | 120 × 120 | 120 × 120 | (0, 0, 160, 80) | (0, 0, 120, 120) |
| None / Both | 120 × 80 | 120 × 80 | (20, 0, 120, 80) | (0, 0, 120, 80) |
| Uniform / UpOnly | 120 × 80 | 120 × 60 | (20, 10, 120, 60) | (0, 0, 120, 60) |
| UniformToFill / DownOnly | 120 × 80 | 120 × 120 | (20, 0, 120, 80) | (0, 20, 120, 80) |

Der konkrete UpOnly-Fall schneidet das ursprüngliche Bild mittig auf beiden Achsen zu; DownOnly kann zugleich einen Teil der Breite abschneiden und oben/unten Platz lassen. Gleich große Layoutflächen oder dasselbe Stretch-Enum sind deshalb kein Beweis, dass dieselbe Region des Bilds dargestellt wird. Die Probe stellt zudem sicher, dass eine entfernte Quelle und Bounds der Größe null keinen weiteren Aufruf des künstlichen Bildes auslösen.

Die fünf relevanten Originaldateien sind in 12.2.1 und 12.2.2 bytegleich. Die eigene Linux-Headless-Probe mit Avalonia 12.2.1 führt Measure, Arrange und Render tatsächlich aus, der Test-DrawingContext zeichnet jedoch keine Pixel des künstlichen IImage. Keine tatsächliche 12.2.2-Ausführung, kein Screenshot-, HiDPI-, native oder Barrierefreiheitsnachweis. Die vorhandene Beispiel-View und alle Lieferabhängigkeiten bleiben unverändert.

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

- [Image.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Image.cs>)
- [Stretch.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Stretch.cs>)
- [IImage.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/IImage.cs>)
- [DrawingContext.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/DrawingContext.cs>)
- [MediaExtensions.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/MediaExtensions.cs>)
- [Image.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Image.cs>)
- [Stretch.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Stretch.cs>)
- [IImage.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/IImage.cs>)
- [DrawingContext.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/DrawingContext.cs>)
- [MediaExtensions.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/MediaExtensions.cs>)
