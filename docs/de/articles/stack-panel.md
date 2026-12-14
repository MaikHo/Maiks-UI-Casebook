# StackPanel: Steuerelemente in eine Reihe oder Spalte setzen

Im Beispiel sind drei Karten je 40 DIP breit. Der horizontale Bereich ist nur 88 DIP breit: A und B passen genau hinein, C liegt rechts außerhalb. Das Panel bricht nicht um. Vertikal steht jede Karte auf einer eigenen Position; die zweite Karte hat zusätzlich oben einen eigenen Randabstand.

## Was Orientation, Spacing und Margin verändern <!-- casebook:type-and-api -->

`Orientation` bestimmt die Stapelrichtung, `Spacing` den einheitlichen Abstand zwischen sichtbaren Kindern. `Margin` gehört dagegen zum einzelnen Kind. Bei 20 DIP Kartenhöhe und 8 DIP Abstand beginnt die zweite vertikale Karte durch ihren zusätzlichen oberen Rand von 4 DIP erst bei y = 32 und die dritte bei y = 60. Das horizontale Panel fragt die Wunschbreite seiner Kinder ohne Obergrenze in Stapelrichtung ab. Die endgültige Breite und der Zuschnitt sind ein anderer Schritt: `ClipToBounds="True"` schneidet hier C ab, statt die Karte in eine neue Zeile zu setzen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **StackPanel**. Entferne probeweise den Zuschnitt: C bleibt in derselben Reihe. Sollen Karten bei wenig Platz umbrechen, nimm [WrapPanel](https://maikho.github.io/Maiks-UI-Casebook/de/controls/wrap-panel/). Sollen etwa zwei Eingabefelder und ihre Beschriftungen über mehrere Zeilen an denselben Spalten ausgerichtet sein, nimm ein Grid mit festen oder gewichteten Spalten. Siehe [Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/).

## In welche Dateien gehört was? <!-- casebook:example -->

`StackCardsView.axaml` enthält beide Panels und die jeweiligen Karten als direkte Kinder. Es ist rein visuelles Layout; kein ViewModel und kein DataContext sind nötig.

{{code path="StackCardsView.axaml" region="horizontal-cards"}}

Im zweiten Panel zeigt der obere Randabstand von B den Unterschied zu Spacing.

{{code path="StackCardsView.axaml" region="vertical-cards"}}

`StackCardsView.axaml.cs` lädt das XAML. `Program.cs` öffnet die View im Beispielreiter.

{{code path="StackCardsView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test prüft die tatsächliche Lage der Karten in beiden Richtungen und den horizontalen Überstand. Native Darstellung, Touch und Screenreader sind nicht Teil dieses Tests.

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [Messung und Anordnung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/StackPanel.cs#L233-L356).
