# ListBox: Einträge anzeigen und auswählen

Nutze ListBox, wenn eine Liste nicht nur angezeigt werden soll, sondern der Benutzer daraus Einträge auswählen kann.

## Typ und API <!-- casebook:type-and-api -->

ListBox erbt von SelectingItemsControl. ItemsSource liefert die Einträge. SelectedItem bindet bei Einfachauswahl den gewählten Eintrag an das ViewModel; SelectionMode bestimmt, welche Auswahl erlaubt ist.

## Datenobjekt, Container und Darstellung <!-- casebook:containers -->

Die Vererbung läuft von ListBox über SelectingItemsControl und ItemsControl zu TemplatedControl. Ein Option-Objekt ist der Datenwert, ListBoxItem der Auswahl-Container. `:selected` und `:pressed` gehören an den ListBoxItem, nicht an das Modell. Das DataTemplate gestaltet den Inhalt, ein Style für ListBoxItem gestaltet den Container. So bleibt die Auswahl im ViewModel von der Farbe des ausgewählten Eintrags getrennt.

## Den passenden Erweiterungspunkt wählen <!-- casebook:customize -->

Ändere das ItemTemplate für den Inhalt, den Container-Style für Auswahl und Fokus und das ItemsPanel nur dann, wenn sich die Anordnung ändern soll. Ein eigenes ControlTemplate ersetzt den Rahmen der ganzen Liste: ListBox sucht beim Anwenden nach einem IScrollable-Objekt namens PART_ScrollViewer. Fehlt es, bleibt die öffentliche Scroll-Referenz leer. Daraus folgt nicht, dass jede Form der Bewegung unmöglich ist. Die vorhandene virtuelle Standardanordnung wird durch einen Ersatz des Panels nicht automatisch übernommen.

## Daten und Auswahl auseinanderhalten <!-- casebook:items-and-selection -->

ItemsSource ist die Liste, nicht der ausgewählte Eintrag. Binde den gewählten Eintrag separat. Für Mehrfachauswahl plane mehrere ausgewählte Werte statt einer einzelnen SelectedItem-Property ein.

Wenn die Auswahl die ganze Zeit sichtbar bleiben soll, passt eine ListBox. Wenn die Liste erst beim Aufklappen erscheinen soll, nimm das [ComboBox-Beispiel](https://maikho.github.io/Maiks-UI-Casebook/de/examples/profile-selection/#state). Bei Einfachauswahl bleiben `ItemsSource` und `SelectedItem` das Bindungsmuster. Für mehrere ausgewählte Werte brauchst du im ViewModel eine Sammlung statt nur einer `SelectedItem`-Property.

## Layout und große Listen <!-- casebook:layout -->

Avalonia 12.2.1 setzt standardmäßig ein VirtualizingStackPanel ein. Wer ItemsPanel oder das ControlTemplate ersetzt, sollte Scrollen und Virtualisierung mit realistischen Daten erneut prüfen.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Im Beispiel stehen drei Größen zur Auswahl: Small, Medium und Large. Klickst du auf Medium, erscheint unter der Liste „Medium“. Ohne Auswahl steht dort „No selection“.

## Beispiel: eine Auswahl binden <!-- casebook:example -->

Modell: Jedes Option-Objekt ist genau ein Listeneintrag. Für dieses Beispiel reicht die Eigenschaft Label, etwa „Medium“.

{{code path="Option.cs"}}

ViewModel: Hier entsteht die Liste Options mit drei Option-Objekten. SelectedOption enthält nur das aktuell ausgewählte Objekt. SelectedLabel liefert den Namen oder „No selection“. PropertyChanged aktualisiert die Anzeige, sobald die Auswahl wechselt.

{{code path="MainWindowViewModel.cs"}}

Code der View: Hier wird das ViewModel instanziiert und als DataContext des Fensters gesetzt. Von dort liest die ListBox ihre Bindings. x:DataType im XAML prüft die Typen, erzeugt aber kein Objekt.

{{code path="MainWindow.axaml.cs"}}

View: ItemsSource bindet die Liste. Im DataTemplate ist jeweils ein einzelnes Option-Objekt der Datenkontext, deshalb bindet Label direkt. SelectedItem schreibt die Auswahl zurück ins ViewModel. Die Zeile darunter zeigt den Namen der aktuellen Auswahl.

{{code path="MainWindow.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/listbox-selection/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Das eigenständige Beispiel pinnt Avalonia 12.2.1. Build und Linux-Headless-Test prüfen Startzustand, Auswahl in beide Richtungen und das Aufheben der Auswahl. Der Test prüft außerdem den realisierten ListBoxItem mit IsSelected und :selected nach Auswahl, Wechsel und Aufheben. Keine Probe für große Listen, Alternativthemes oder native Fenster.

## Quellen <!-- casebook:sources -->

- [ListBox.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L20-L72>)
- [ListBox Template-Suche](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L155-L164>)
- [Avalonia ListBox Referenz](<https://docs.avaloniaui.net/controls/data-display/collections/listbox>)
- [ListBoxItem: Container, IsSelected und Pseudoklassen](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBoxItem.cs#L12-L43>)
- [SelectingItemsControl](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs#L25-L53>)
- [ItemsControl](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs>)
- [ListBox: PART_ScrollViewer](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L159-L164>)
- [SelectableMixin](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Mixins/SelectableMixin.cs#L28-L54>)
