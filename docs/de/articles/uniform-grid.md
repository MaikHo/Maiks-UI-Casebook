# UniformGrid: Gleich große Kacheln ohne Zeilenangaben am Kind

Mit einem UniformGrid kannst du Kacheln automatisch der Reihe nach anordnen. In diesem Beispiel bleibt links oben eine Zelle frei. Die sichtbaren Kacheln A, B und C sind gleich groß.

## Welche Eigenschaft bestimmt was? <!-- casebook:type-and-api -->

`Columns="2"` hält zwei gleich breite Spalten fest. `Rows="0"` lässt das Panel die Zeilenzahl aus Startspalte und sichtbaren Kindern berechnen. `FirstColumn="1"` startet in der zweiten Spalte, weil die Zählung bei null beginnt. Lege dafür eine passende feste Spaltenzahl fest. Ausgeblendete Kinder belegen keine Zelle; die nächste sichtbare Kachel rückt nach. `ColumnSpacing` und `RowSpacing` definieren die Lücken zwischen den Zellen, keinen Außenabstand.

Ein `Grid` passt besser, wenn Zellen unterschiedlich groß sein oder Kinder mehrere Spalten überspannen sollen. Ein `DockPanel` ist für Kantenbereiche und einen Restbereich gedacht, nicht für gleich große Zellen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **UniformGrid**. A steht rechts oben, B links und C rechts in der zweiten Zeile. Bei `FirstColumn="0"` wandern A und B nach oben, C steht dann links unten.

## Wo gehören XAML und C# hin? <!-- casebook:example -->

`UniformTilesView.axaml` definiert das Panel und vier direkte `Border`-Kinder. Die Texte sind statisch; das Layoutbeispiel benötigt kein ViewModel.

{{code path="UniformTilesView.axaml" region="uniform-tiles"}}

`UniformTilesView.axaml.cs` lädt die Ansicht. `Program.cs` erstellt sie für den Reiter **UniformGrid**.

{{code path="UniformTilesView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Linux-Headless-Test vergleicht Position und Größe aller sichtbaren Kacheln und prüft, dass das verborgene Kind keine Zelle belegt. Native Darstellung, Touch und Screenreader sind nicht Gegenstand dieses Tests.

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

## Quelle <!-- casebook:sources -->

Avalonia 12.2.1: [UniformGrid.cs: Zeilenberechnung und Anordnung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/UniformGrid.cs).
