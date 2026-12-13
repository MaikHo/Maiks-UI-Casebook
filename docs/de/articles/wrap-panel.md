# WrapPanel: Karten umbrechen, wenn der Platz nicht reicht

Zwei Bereiche zeigen dieselben drei Karten. Bei 145 DIP springt die dritte Karte in die zweite Zeile. Bei 216 DIP passen alle drei nebeneinander.

## Was entscheidet über den Umbruch? <!-- casebook:type-and-api -->

Drei Karten à 64 DIP und zwei Zwischenräume à 8 DIP brauchen zusammen 208 DIP. `ItemSpacing` trennt Karten in derselben Zeile; `LineSpacing` trennt die Zeilen. `ItemWidth` und `ItemHeight` legen hier den Platz pro Karte fest. Bei `Orientation="Vertical"` läuft die Reihenfolge von oben nach unten, und aus neuen Zeilen werden neue Spalten. Wenn das Layout keine endliche Breite vorgibt, hat das horizontale WrapPanel keine Grenze zum Umbrechen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **WrapPanel**. Vergleiche die dritte Karte: Im schmalen Bereich beginnt sie links in der zweiten Zeile, im breiten Bereich rechts von der zweiten Karte.

## In welche Dateien gehört was? <!-- casebook:example -->

`WrapCardsView.axaml` enthält beide Panels und die Karten. Die Karten sind direkte Kinder des Panels. Es gibt keine Datenbindung und kein ViewModel.

{{code path="WrapCardsView.axaml" region="wrap-cards"}}

`WrapCardsView.axaml.cs` lädt das XAML. `Program.cs` erzeugt diese View im Beispiel-Tab.

{{code path="WrapCardsView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test soll die Lage der zweiten und dritten Karte in beiden Panels prüfen. Tatsächliche Ergebnisse stehen im zugehörigen PR. Native Darstellung, Touch und Screenreader sind nicht Teil dieses Tests.

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [Quellcode](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/WrapPanel.cs#L217-L278), [Control-Dokumentation](https://docs.avaloniaui.net/controls/layout/panels/wrappanel).
