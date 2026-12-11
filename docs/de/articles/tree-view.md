# TreeView: Hierarchie anzeigen und einen Knoten auswählen

Das Beispiel zeigt eine kleine Themenübersicht. Links stehen Gruppen und ihre Einträge, rechts der Text des gewählten Knotens. Die Daten sind fest im Beispiel definiert, es wird kein Dateisystem gelesen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Beispiel-Reiter **TreeView**. Klappe **Guides** mit dem Pfeil auf. **Setup** und **Appearance** erscheinen, die Auswahl bleibt zunächst leer. Klickst du **Setup**, steht rechts **Start with a local workspace.** Wählst du **Appearance**, wechselt der Detailtext. Klappst du **Guides** wieder ein, verschwinden die Kinder aus der Ansicht. In diesem Beispiel bleibt der gewählte Knoten samt Detailtext erhalten.

## So hängen die Dateien zusammen <!-- casebook:example -->

Ein `TopicNode` enthält Titel, Detail und eine Liste von Kindern. Ein Blatt hat eine leere Kinderliste. Das ViewModel hält die Wurzeln und speichert in `SelectedNode` das gewählte **Objekt**, nicht dessen Position. Wenn sich die Auswahl ändert, meldet es auch den daraus abgeleiteten Detailtext als geändert.

{{code path="TopicTreeViewModel.cs" region="tree-data"}}


Die View erstellt das ViewModel für dieses Beispiel. Dadurch greifen die äußeren Bindings im XAML auf `Roots`, `SelectedNode` und `SelectedDetail` dieses ViewModels zu.

{{code path="TopicTreeView.axaml.cs" region="wire-tree"}}


Das äußere `ItemsSource` liefert die Wurzeln. Innerhalb des `TreeDataTemplate` ist **ein Knoten** der Datenkontext: `Title` ergibt die Beschriftung, `Children` liefert die nächste Ebene. `SelectedItem` bindet das ausgewählte Objekt per `TwoWay` an `SelectedNode`. Aufklappen ist damit nicht dasselbe wie Auswählen.

{{code path="TopicTreeView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->
[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Linux Headless prüft den Startzustand, das programmatische Aufklappen, die Auswahl per Klick, den Detailwechsel und das Einklappen ohne Verlust der Auswahl in diesem Beispiel. Native Fenster, Tastaturnavigation und Screenreader sind nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: TreeView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TreeView.cs)
