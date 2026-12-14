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

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: Popup](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/Popup.cs) · [Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)
