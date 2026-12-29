# Popup: Eine kleine Ansicht gezielt an einer Schaltfläche öffnen

Ein [Flyout](https://maikho.github.io/Maiks-UI-Casebook/de/controls/flyout/) ist der einfachere Einstieg, wenn ein Control die Zusatzansicht für dich öffnen soll. Hier verwaltet die Ansicht ein eigenes Popup, weil sie das Ziel und das Öffnen ausdrücklich festlegt.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Reiter **Popup**. Wähle **Open options**. Unter der Schaltfläche erscheint eine kleine Ansicht. Schließe sie über **Close options** oder durch einen Klick außerhalb. Die Vorschau verändert keine Datei und speichert keine Daten.

## Dateien in Lesereihenfolge <!-- casebook:example -->

`PreviewPopupView.axaml` erzeugt einen Button und ein getrenntes Popup. Das Popup enthält einen `Border` mit einer Schließen-Schaltfläche. `PlacementTarget` verweist über den XAML-Namen auf den ersten Button, nicht auf den DataContext. `Placement="Bottom"` gibt die gewünschte Seite an; die tatsächliche Platzierung hängt vom verfügbaren Platz ab. `IsLightDismissEnabled` erlaubt das Schließen durch einen Klick außerhalb. Die Vorschau verwendet die Overlay-Ebene des Fensters statt eines separaten Fensters.

{{code path="PreviewPopupView.axaml" region="preview-popup-view"}}

`PreviewPopupView.axaml.cs` setzt für das Öffnen und Schließen `IsOpen`. Der Zustand gehört nur zu dieser Ansicht. Deshalb sind weder ein Model noch ein ViewModel nötig.

{{code path="PreviewPopupView.axaml.cs" region="preview-popup-actions"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe am [geprüften Stand](https://github.com/MaikHo/Maiks-UI-Casebook/commit/6109843688f4cea4dc185c25ed797e7f7b6687f6) bestätigt die Zielbindung, das Öffnen und das Schließen über die Schaltfläche. Eine Gegenprobe mit deaktiviertem `IsLightDismissEnabled` scheiterte wie erwartet an der Prüfung der Einstellung; nach Rücknahme lief die Probe wieder grün. Das ist kein Klicktest außerhalb des Popups. Native Platzierung, Klick außerhalb, Touch und Screenreader sind nicht geprüft.

## Wenn ein versetztes Overlay die Eingabe verschluckt <!-- casebook:overlay-hit-test -->

Bei einer normalen Zusatzansicht wie oben ist ein Klick außerhalb zum Schließen gedacht. Ein Menü in einer verschachtelten Oberflächenvorschau (etwa in einem Theme-Editor) hat einen anderen Bedarf: Bei geöffnetem Menü soll der Zeiger weiterhin die benachbarten Menüeinträge erreichen können.

| Einstellung | Aufgabe |
| --- | --- |
| `PlacementTarget` | Verankert das Popup; bestimmt nicht, welche anderen Controls Zeigereingaben erhalten. |
| `IsLightDismissEnabled` | Erlaubt das Schließen bei einem Klick außerhalb. |
| `OverlayDismissEventPassThrough` | Leitet den auslösenden Schließklick an das Fenster weiter, wenn ein Eingabeziel ermittelt werden kann. |
| `OverlayInputPassThroughElement` | Bezeichnet einen Bereich, der auch bei vorhandenem Overlay Zeigereingaben erhalten soll. |

Die letzten beiden Optionen sind nicht austauschbar. Eine Zeigerbewegung über einem anderen Menüeintrag ist noch kein Schließklick. Der [Popup-Quellcode](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/Popup.cs#L331-L355) beschreibt die beiden Eigenschaften getrennt; die [Schließbehandlung](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/Popup.cs#L901-L938) sucht bei aktivierter Ereignisweiterleitung das Ziel in Fensterkoordinaten.

**Versionsfalle:** In [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/LightDismissOverlayLayer.cs#L62-L75) verwendet der Light-Dismiss-Layer bei seiner Treffertest-Abfrage an der visuellen Wurzel den Punkt unverändert. Bei einem um 16 DIP nach rechts und unten versetzten Layer gehört der lokale Punkt (10, 10) jedoch zum Wurzelpunkt (26, 26). Ohne Umrechnung wird an (10, 10) im falschen Koordinatensystem gesucht. Ein flaches Layout am Ursprung kann das Problem verdecken. Das sind Beispielkoordinaten für eine reine Verschiebung, keine gemessenen Pixels.

[12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/LightDismissOverlayLayer.cs#L63-L90) übersetzt den Punkt vor der Abfrage zur visuellen Wurzel. Trifft die Abfrage ein visuelles Kind des freigegebenen Bereichs, beansprucht der Layer diesen Treffer nicht selbst. Ist keine gültige Übersetzung oder kein Treffer verfügbar, bleibt der Layer das Eingabeziel. Bei verschachtelten Layern werden außerdem bereits im Treffertest befindliche Layer bis zum Rücksprung ausgeschlossen; eine bloße Koordinatenkorrektur reicht nicht, weil sich zwei Layer sonst gegenseitig erneut abfragen können.

### Konkrete Fehlersuche

1. Prüfe zuerst, ob das Popup überhaupt geöffnet ist und der richtige `PlacementTarget` verwendet wird.
2. Prüfe getrennt die gewünschte Wirkung: Soll nur der Schließklick durchgereicht werden oder auch der Zeiger über einem bestimmten Control weiter funktionieren?
3. Vergleiche die gleiche Anordnung am Fensterursprung und innerhalb eines versetzten `VisualLayerManager`. Bei einem Menü: File öffnen, ohne weiteren Klick zu Edit wechseln, zurückwechseln und anschließend außerhalb klicken.
4. Bei reproduzierbarem Unterschied vor einer eigenen Ereignisumleitung die Avalonia-Version prüfen. Die [Originalkorrektur #22832](https://github.com/AvaloniaUI/Avalonia/pull/22832) betrifft genau diesen Pfad. Die [Originaltests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Primitives/LightDismissOverlayLayerTests.cs) prüfen sowohl versetzte als auch verschachtelte Layer: Treffer auf dem freigegebenen Kind und Treffer außerhalb beim Layer.

Das ist eine Quellcode-Diagnose für den Overlay-Fall, keine Empfehlung, interne Layer zu manipulieren. Das obige 12.2.1-Beispiel und seine vorhandenen Tests bleiben unverändert; die Diagnose ist nicht Bestandteil ihrer Headless-Prüfung. Es wurde weder ein eigener 12.2.2-Lauf noch ein nativer Zeiger-/Menütest durchgeführt.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: Popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/Popup.cs) · [Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)
