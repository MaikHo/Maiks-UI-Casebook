# TreeView: Hierarchie anzeigen und einen Knoten auswählen

Das Beispiel zeigt eine kleine Themenübersicht. Links stehen Gruppen und ihre Einträge, rechts der Text des gewählten Knotens. Die Daten sind fest im Beispiel definiert, es wird kein Dateisystem gelesen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Beispiel-Reiter **TreeView**. Klappe **Guides** mit dem Pfeil auf. **Setup** und **Appearance** erscheinen, die Auswahl bleibt zunächst leer. Klickst du **Setup**, steht rechts **Start with a local workspace.** Wählst du **Appearance**, wechselt der Detailtext. Klappst du **Guides** wieder ein, verschwinden die Kinder aus der Ansicht. In diesem Beispiel bleibt der gewählte Knoten samt Detailtext erhalten.

## Datenwahl ist keine sichtbare Auswahl <!-- casebook:tree-selection-visibility -->

`AutoScrollToSelectedItem` kann zu einem vorhandenen Container scrollen. Es ist aber keine Garantie, dass Elternknoten geöffnet werden oder das ausgewählte Objekt überhaupt zur Hierarchie gehört. Im obigen Beispiel empfängt `SelectedNode` per TwoWay-Binding den Datenwert; der Detailtext wird aus diesem Datenwert abgeleitet und benötigt keinen sichtbaren `TreeViewItem`.

Die folgende tatsächliche Linux-Fluent-Headless-Probe unter Avalonia 12.2.1 setzt AutoScrollToSelectedItem auf true. Sie zählt danach die Auswahländerungen und prüft die exakte Objektinstanz in ViewModel, SelectedItem und SelectedItems sowie die effektiv sichtbaren ausgewählten Container. Der Ausgangspunkt ist die bereits gewählte, danach eingeklappte Appearance-Zeile.

| Aktion | Datenwahl | Sichtbar ausgewählt | Guides geöffnet | Auswahlereignisse seit Ausgangspunkt |
| --- | --- | --- | --- | --- |
| Eingeklappt | Appearance | keine | nein | 0 |
| Setup aus dem ViewModel wählen | Setup | keine | nein | 1 |
| Guides aufklappen | Setup | Setup | ja | 1 |
| Fremden TopicNode setzen | External | keine | ja | 2 |
| Appearance anklicken | Appearance | Appearance | ja | 3 |
| SelectedNode auf null setzen | keine | keine | ja | 4 |

Beim fremden Knoten steht rechts tatsächlich „Not in Roots.“ obwohl kein entsprechendes Element zur Hierarchie gehört. Der feste Themenbrowser erzeugt seine regulären Knoten selbst; in einer Anwendung mit extern wiederhergestellten IDs muss die Fachlogik den passenden Knoten **aus dem aktuellen Baum** auflösen und darf nicht allein SelectedItem oder dessen Ereignis als Mitgliedschaftsnachweis verwenden. Soll eine Wahl sichtbar werden, müssen die zugehörigen Eltern bei Bedarf explizit geöffnet werden. Ein Auswahlereignis allein belegt weder Sichtbarkeit noch tatsächliches Scrollen.

Der gepinnte Originalcode setzt SelectedItem und synchronisiert SelectedItems. Beim automatischen Scrollversuch wird ein vorhandener Container über `TreeContainerFromItem` gesucht; `BringIntoView` wird nur bei vorhandenem Container aufgerufen. Beim Vorbereiten eines neuen Containers wird die aktuelle Auswahlmarkierung angewandt. Die beiden Quelldateien TreeView.cs und TreeViewItem.cs sind in den geprüften Ständen 12.2.1 und 12.2.2 bytegleich. Die Laufzeitprobe ist ausschließlich 12.2.1; weder native Pixel, Fokus-/Scrollposition, dynamische Baumänderungen noch Screenreader wurden zusätzlich geprüft.

[Ausführbarer Prüffall](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)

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
- [Avalonia 12.2.1: TreeViewItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TreeViewItem.cs)
- [Avalonia 12.2.2: TreeView.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TreeView.cs)
- [Avalonia 12.2.2: TreeViewItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TreeViewItem.cs)
