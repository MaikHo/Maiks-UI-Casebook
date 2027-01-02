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

## Auswahlmodus und tatsächliche Auswahlmenge <!-- casebook:selection-mode-model -->

`SelectionMode` beschreibt die beabsichtigte Auswahlbedienung. Die tatsächlichen ausgewählten Indizes kommen aus `ListBox.Selection`. `Selection.SingleSelect` steuert das Auswahlmodell; `SelectedItem` beziehungsweise `SelectedIndex` melden einen Primärwert. Das sind keine drei voneinander unabhängigen fachlichen Quellen. Ein unverändertes `SelectedItem` bedeutet insbesondere nicht, dass die Auswahlmenge unverändert geblieben ist.

Die [Headless-Entwicklerprobe #456](https://github.com/MaikHo/Maiks-UI-Casebook/issues/456) erweitert das vorhandene Beispiel mit Small, Medium und Large. Das Fenster erzeugt weiterhin sein MainWindowViewModel und bindet `SelectedItem` an `SelectedOption`. Der Test arbeitet nach der ursprünglichen Einfachauswahl im echten Fenster mit `list.Selection` und prüft Modus, Modell, Indexmenge, `SelectedItems.Count`, Primärwert, Statuslabel, alle realisierten `ListBoxItem.IsSelected`-Werte samt `:selected` sowie kumulierte `SelectionChanged`-Ereignisse. In den neun Folgezuständen bleibt der Primärindex 2 (Large) unverändert.

| Aktion | SelectionMode | SingleSelect | Ausgewählte Indizes | SelectionChanged kumuliert |
| --- | --- | --- | --- | --- |
| Modus Multiple, Select(2) | Multiple | false | 2 | 1 |
| Select(0) hinzufügen | Multiple | false | 0, 2 | 2 |
| Modus auf Single stellen | Single | true | 2 | 3 |
| Nur Selection.SingleSelect auf false stellen | Single | false | 2 | 3 |
| SelectRange(0, 1) | Single | false | 0, 1, 2 | 4 |
| Erneut gleichen Modus Single zuweisen | Single | false | 0, 1, 2 | 4 |
| Modus auf Multiple stellen | Multiple | false | 0, 1, 2 | 4 |
| Modus wieder auf Single stellen | Single | true | 2 | 5 |
| SelectRange(0, 1) im Single-Modell | Single | true | 2 (InvalidOperationException) | 5 |

Die drei Container zeigten tatsächlich die jeweilige Auswahlmenge, obwohl das vorhandene ViewModel in allen Fällen Large und das Statuslabel Large meldeten. Der `SelectingItemsControl` setzt bei einer **Änderung** von SelectionMode die SingleSelect-Property des vorhandenen Modells; bei dessen Initialisierung wird der Modus entsprechend vorbereitet. `SelectionModel.SingleSelect=true` reduziert die Mehrfachauswahl im geprüften Fall auf den bisherigen Primärindex. Eine direkte spätere Modelländerung gleicht den sichtbaren Modus dagegen in dieser Probe nicht automatisch ab. Auch die erneute Zuweisung desselben Mode-Wertes löst keine neue Wertänderung aus. Erzeuge deshalb keinen zweiten unabhängigen Writer für den Auswahlmodus. Wenn eine Anwendung explizit nur genau einen Datensatz verarbeiten darf, prüfe die fachliche Auswahlmenge und den konkreten Datensatz; weder der Modus noch das Statuslabel sind eine fachliche Freigabe. Bei beabsichtigter Mehrfachauswahl muss das ViewModel eine geeignete Sammlung repräsentieren.

Drei Originaldateien sind zwischen 12.2.1 und 12.2.2 bytegleich. Neun tatsächliche Zustände im bestehenden Locked-Fluent-Headless-12.2.1-Test, keine neue Lieferabhängigkeit und keine Änderung am Anwendungsbeispiel. Programmgesteuerte Selektion ist hier nicht mit Ctrl-/Shift-Klick, nativer Bedienung, Virtualisierung, Screenreader oder 12.2.2-Laufzeit gleichzusetzen.

## Layout und große Listen <!-- casebook:layout -->

Avalonia 12.2.1 setzt standardmäßig ein VirtualizingStackPanel ein. Wer ItemsPanel oder das ControlTemplate ersetzt, sollte Scrollen und Virtualisierung mit realistischen Daten erneut prüfen.

## Barrierefreiheit: Auswahl ist nicht die Position in der Liste <!-- casebook:automation-set-position -->

Ein Screenreader kann für eine Gruppe die Position des Elements und die Größe der Gruppe benötigen. `AutomationProperties.PositionInSet` bezeichnet eine **einsbasierte** Position, `SizeOfSet` die Anzahl der Elemente im zugehörigen Set. Beide Werte sind unabhängig von `SelectedIndex` (nullbasiert) und der Zahl gerade realisierter `ListBoxItem`-Container. `-1` steht für nicht gesetzt. Wenn dein Datenmodell z. B. 1.000 gefilterte Einträge umfasst und nur ein Ausschnitt sichtbar ist, gehört der 41. Eintrag weiterhin an Position 41 von 1.000, sofern genau diese gefilterte Liste das Set bildet. Nach Sortieren, Filterwechsel und Wiederverwendung des Containers müssen explizit gesetzte Werte zum neuen Datenobjekt passen; verwende nicht die Position im sichtbaren Ausschnitt.

Die Attached Properties gab es in 12.2.1 bereits; Linux AT-SPI las sie direkt am Control, der Windows-Adapter bot dafür noch keine entsprechende Peer-Abfrage. [Avalonia #23122](https://github.com/AvaloniaUI/Avalonia/pull/23122) führt in 12.2.2 `AutomationPeer.GetPositionInSet()` und `GetSizeOfSet()` mit überschreibbaren Core-Methoden ein. Der `ControlAutomationPeer` verwendet standardmäßig die Attached Properties und meldet deren Änderungen. Eigene Peers können andere, zum logischen Set passende Werte liefern. Windows UI Automation reicht positive Werte weiter, nicht gesetzte oder nichtpositive Werte ergeben `null`; Linux AT-SPI liefert positive Werte als `posinset` und `setsize` und lässt andere weg. Die Peer-Dokumentation weist für diese beiden Angaben kein macOS-Mapping aus. Die Änderung ist kein Versprechen, dass jeder Standardcontrol oder ein eigenes Template die Metadaten automatisch passend berechnet oder jeder Screenreader sie gleich ansagt.

**Prüfidee für eine eigene virtualisierte Liste:** Prüfe zuerst Modell und Auswahl (z. B. nach der Filterung ein anderer SelectedIndex), anschließend den realisierten Container nach Scrollen und Recycling. Bei 1.000 logischen Einträgen sollen explizit gelieferte Position 41 und Größe 1.000 am Peer ankommen, nicht 1 und die Größe des sichtbaren Ausschnitts. Bei nicht verfügbaren Werten darf kein falsches Set gemeldet werden. Prüfe zuletzt die tatsächliche UIA-/AT-SPI-Ausgabe und, getrennt davon, das Verhalten mit einem Screenreader auf dem Zielsystem. Die Originaltests in 12.2.2 prüfen positive und fehlende Werte, Peer-Overrides sowie PropertyChanged für Attached Properties; dies ist eine Quellenprüfung, kein eigener 12.2.2-Laufzeit- oder Screenreadertest. Das vorhandene Beispiel bleibt auf 12.2.1.

## Scroll-Provider und wechselnde ControlTemplates <!-- casebook:scroll-provider-template -->

Eine Liste kann tatsächlich scrollen, obwohl ihr `AutomationPeer` etwas anderes meldet. Der `ListBox`-Container verwaltet die Auswahl; der `ScrollViewer` im `ControlTemplate` verwaltet den sichtbaren Ausschnitt. `ListBox.Scroll` wird beim Anwenden des Templates über `PART_ScrollViewer` gesetzt. `IScrollProvider` ist eine separate Schnittstelle für Automatisierung, nicht `SelectedIndex` oder die Anzahl sichtbarer Container.

In 12.2.1 besitzt `ItemsControlAutomationPeer` zwar eine lazy `Scroller`-Property, seine öffentlichen Scroll-Werte und Methoden greifen jedoch direkt auf das noch unbelegte Feld zu. Ab 12.2.2 verwenden sie die Property. Der spezielle `ListBoxAutomationPeer` ermittelt den Provider über den tatsächlichen Scroll-Host und verwirft den Cache, wenn `ListBox.ScrollProperty` nach einem Templatewechsel geändert wird. Ein anderes ItemsControl ohne solchen Host meldet weiterhin nicht scrollbar. Ein fehlender Provider vor dem Layout oder `NoScroll = -1` beweist deshalb nicht, dass die sichtbare Liste grundsätzlich nicht scrollen kann.

Mit einer eigenen Headless-Ansicht (16 ListBoxItems à 25 Layouteinheiten, Extent 400, Viewport 120) haben wir denselben Peer vor dem Anwenden des Templates erzeugt und später erneut benutzt. Die maximale Bewegung beträgt 400 − 120 = 280. Die folgenden Werte wurden tatsächlich in beiden Paketversionen gemessen:

| Beobachtung | Avalonia 12.2.1 | Avalonia 12.2.2 |
| --- | --- | --- |
| Provider vor dem Template | false / −1 | false / −1 |
| Nach Layout: `VerticallyScrollable` / Prozent | false / −1 | true / 0 |
| `SetScrollPercent(ScrollPatternIdentifiers.NoScroll, 50)` → tatsächlicher Y-Offset | 0 | 140 |
| Direkt `ScrollViewer.Offset = new Vector(0, 70)` → Provider-Prozent | −1 | 25 |
| Neues Template, dieselbe Provider-Instanz, 100 % → neuer Y-Offset | 0 | 280 |

Der direkte Offset funktioniert in beiden Versionen. Das trennt die funktionierende Scroll-Geometrie vom Fehler der Automatisierungsweiterleitung. Bei 12.2.2 bleiben die vorherigen Werte des alten ScrollViewer beim Scrollen des neuen unverändert. Prüfe bei einem eigenen ControlTemplate zuerst den tatsächlichen Template-Part und gemessene Extent/Viewport-Werte, dann die Provider-Abfrage vor/nach Layout und einen Templatewechsel; erst danach das Verhalten einer echten Assistenztechnologie. Kein eigenes Scrollen über `SelectedIndex` imitieren. Unser nicht virtualisiertes Diagnose-Template ist bewusst keine neue Produktvorlage. Die Probe belegt weder native Eingabe noch die Ausgabe von UIA, AT-SPI oder Screenreadern.

[Optionale Diagnose mit beiden Locked-Projekten und Startbefehlen](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/listbox-scroll-provider/README.de.md) · [ScrollViewer](https://maikho.github.io/Maiks-UI-Casebook/de/controls/scroll-viewer/)

Originalbelege: [12.2.1: ItemsControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/Peers/ItemsControlAutomationPeer.cs#L9-L53) · [12.2.2: ItemsControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ItemsControlAutomationPeer.cs#L7-L37) · [12.2.2: ListBoxAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ListBoxAutomationPeer.cs#L6-L39) · [12.2.2: ScrollViewerAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ScrollViewerAutomationPeer.cs#L48-L70) · [12.2.2: ListBox.OnApplyTemplate](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ListBox.cs#L159-L163) · [12.2.2: Originaltests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/ListBoxAutomationPeerTests.cs#L32-L108)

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
- [AutomationProperties (12.2.1)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/AutomationProperties.cs#L257-L286>)
- [AutomationPeer (12.2.2)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/AutomationPeer.cs#L376-L416>)
- [ControlAutomationPeer](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L220-L221>)
- [PropertyChanged](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L327-L340>)
- [Windows UIA](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs#L137-L143>)
- [Windows UIA: nicht gesetzte Werte](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs#L450-L459>)
- [Linux AT-SPI](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.cs#L178-L184>)
- [Peer-Tests](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/ControlAutomationPeerTests.cs#L263-L319>)
- [Windows-Integrationstests](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.IntegrationTests.Win32/Automation/AutomationNodeTests.cs#L198-L233>)
- [AT-SPI-Tests](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/AtSpiAccessibleHandlerTests.cs#L87-L111>)
- [AT-SPI (12.2.1)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.cs#L174-L183>)
- [Windows UIA (12.2.1)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs>)

- [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Avalonia 12.2.1: SelectionModel.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Selection/SelectionModel.cs)
- [Avalonia 12.2.2: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Avalonia 12.2.2: SelectionModel.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Selection/SelectionModel.cs)
