# ScrollViewer: Einen Ausschnitt aus langem Inhalt zeigen

Ein ScrollViewer zeigt nur den Teil eines Inhalts, für den gerade Platz ist. Im Beispiel bleiben zwei Schaltflächen oben sichtbar; darunter lassen sich vier fiktive Prüfschritte durchscrollen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ScrollViewer**. Zuerst siehst du **01 — Request received**. **Go to end** macht **04 — Review complete** sichtbar, **Back to start** kehrt zum ersten Schritt zurück. Zieh das Fenster höher: Sobald der gesamte Inhalt hineinpasst, bleibt der Scrollbereich am Anfang.

## So hängen die Dateien zusammen <!-- casebook:example -->

Die vier Textzeilen entstehen direkt in der View. Sie sind keine geladenen Daten. Das äußere Grid reserviert eine Zeile für die Schaltflächen und gibt dem ScrollViewer mit `*` den verbleibenden Platz des Fensters. Das StackPanel **im** ScrollViewer ordnet die Schritte an. Ein vertikales StackPanel **um** den ScrollViewer kann ihm dagegen eine unbegrenzte Höhe anbieten. Ohne zusätzliche Höhenbegrenzung entsteht dann möglicherweise kein sichtbarer Überlauf.

{{code path="ScrollAreaView.axaml"}}

Nach dem Laden findet die View das benannte Control. Die Click-Handler lesen dessen Layoutwerte: `Extent` ist die Inhaltsgröße, `Viewport` der sichtbare Ausschnitt und `Offset` die aktuelle Position. Der Abstand bis zum letzten gültigen Anfangspunkt ist die Differenz aus Inhalts- und Ausschnitthöhe, mindestens null. Ein ViewModel oder DataContext ist hier nicht nötig: Die Position ist reiner UI-Zustand und wird nicht gespeichert.

{{code path="ScrollAreaView.axaml.cs" region="jump-to-edge"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

Der Headless-Test liest die echte Größe von Inhalt und Ausschnitt aus Avalonia. Er klickt beide Schaltflächen und prüft die Position. Die Gegenprobe tauscht den langen Inhalt gegen einen kurzen aus und prüft, dass der Offset null bleibt. Native Touch-Bedienung und Screenreader sind nicht Gegenstand dieses Tests.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: ScrollViewer.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ScrollViewer.cs)
- [Offizielle Anleitung zum ScrollViewer](https://docs.avaloniaui.net/docs/how-to/scrollviewer-how-to)
