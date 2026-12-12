# GridSplitter: Zwei Spalten in der Breite anpassen

Eine Quellenliste und eine Vorschau brauchen nicht immer gleich viel Platz. Mit einem `GridSplitter` kann der Benutzer Platz zwischen den Spalten verschieben, ohne das Fenster zu vergrößern.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **GridSplitter**. Ziehe den blauen Teiler nach rechts: **Sources** wird breiter, **Preview** schmaler. Fokussiere den Teiler und bewege ihn mit den Pfeiltasten. Die beiden Inhaltsbereiche werden nicht schmaler als ihre eingestellten Mindestbreiten.

## So hängen die Dateien zusammen <!-- casebook:example -->

`Program.cs` fügt `SplitPaneView` als Reiter ein. `SplitPaneView.axaml.cs` lädt die Ansicht. Das eigentliche Layout steht in `SplitPaneView.axaml`: zwei flexible Sternspalten und eine feste Trennspalte. `ResizeDirection="Columns"` wählt Spalten; `PreviousAndNext` ändert die beiden Nachbarspalten und lässt die eigene Spalte unverändert. `MinWidth` gehört an beide **ColumnDefinitions**, nicht an den Teiler. `KeyboardIncrement` legt den Tastaturschritt fest; `DragIncrement` betrifft das Ziehen. Der Zustand ist Teil des Layouts. Das Beispiel braucht deshalb kein Model oder ViewModel und speichert die Breiten nicht über einen Neustart hinweg.

{{code path="SplitPaneView.axaml" region="split-pane"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

Im Headless-Test verändert ein Mauszug beide Inhaltsbreiten um 32 Einheiten, eine Pfeiltaste um 10. Die Trennspalte bleibt 12 Einheiten breit. Die rechte Spalte erreicht 120 Einheiten; ein weiterer Tastendruck schrumpft sie nicht weiter. Native Touch- und Screenreader-Bedienung sowie ein Fenster unterhalb der Summe der Mindestbreiten werden hier nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: GridSplitter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/GridSplitter.cs)
- [Offizielle GridSplitter-Dokumentation](https://docs.avaloniaui.net/controls/layout/panels/gridsplitter)
