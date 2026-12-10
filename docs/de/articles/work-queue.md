# Arbeitsliste: Filtern, ohne alte Details stehen zu lassen

Eine Liste kann richtig gefiltert sein und trotzdem rechts noch Details zu einem unsichtbaren Eintrag zeigen. Dieses Beispiel macht den Wechsel von Liste, Auswahl und Detail zu einem überprüfbaren Ablauf.

## Wo der Zustand liegt <!-- casebook:state -->

Das ViewModel hält die beiden fiktiven Einträge, den Filter und die Auswahl. Die Detailzeile wird aus der Auswahl abgeleitet. Die View besteht aus einem Kontrollkästchen, einer Liste und der Detailzeile. Es gibt keine Datenbank, keinen Netzwerkzugriff und keine Eingabe echter Arbeitsdaten.

## Was beim Filtern passiert <!-- casebook:filter-order -->

Wenn sich Open items only ändert, verwirft das ViewModel bewusst die alte Auswahl und meldet anschließend die neu sichtbare Liste. Deshalb bleibt keine Beschreibung des vorherigen Eintrags stehen. Hier wird bei **jedem** Filterwechsel zurückgesetzt. Wenn deine Anwendung die Auswahl behalten soll, halte sie anhand einer stabilen ID nur dann fest, wenn der Eintrag auch in der neuen Liste vorkommt.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Öffne im Beispielprojekt den Reiter Work Queue. Wähle Inventory files; rechts steht eine Erledigt-Meldung. Aktiviere Open items only: Inventory files verschwindet und rechts steht No item selected. Review export bleibt sichtbar und zeigt nach Auswahl seine eigene Beschreibung.

## Beispiel: Filter und Detail verbinden <!-- casebook:example -->

ViewModel und Modell: Hier liegen der kleine Datenbestand, die sichtbare Liste und Selected. Der Setter von OnlyOpen löscht die Auswahl. Der Setter von Selected meldet auch Detail als geändert.

{{code path="WorkQueueViewModel.cs"}}

Code der View: Hier entsteht das WorkQueueViewModel und wird der View als DataContext zugewiesen. Das XAML erzeugt das Objekt nicht.

{{code path="WorkQueueView.axaml.cs"}}

View: Stelle CheckBox und ListBox auf TwoWay, damit Filter und Auswahl ins ViewModel zurücklaufen. Das ItemTemplate rendert genau einen QueueItem; die Detailzeile bindet an das ViewModel.

{{code path="WorkQueueView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Wenn Liste und Detail nicht dasselbe zeigen <!-- casebook:filter-checks -->

| Was du siehst | Wo du zuerst nachsiehst |
| --- | --- |
| Das Häkchen wechselt, die Liste aber nicht. | Prüfe zuerst `OnlyOpen` im ViewModel. Kommt der Wert dort an, prüfe die Meldung für `VisibleItems` und das `ItemsSource`-Binding. Wird nur `OnlyOpen` gemeldet, weiß die ListBox in diesem Beispiel noch nichts von der neuen Liste. |
| Der erledigte Eintrag verschwindet, rechts steht aber noch sein Text. | Prüfe, ob der Setter von `OnlyOpen` die Auswahl mit `Selected = null` zurücksetzt. Der Setter von `Selected` muss auch die Änderung von `Detail` melden. |
| Nach dem Filtern soll derselbe Eintrag ausgewählt bleiben. | Das ist eine andere Regel als im Beispiel. Suche die alte fachliche ID in der neuen Liste. Wähle das passende Objekt nur dann aus, wenn es sichtbar geblieben ist. Die frühere Listenposition kann jetzt zu einem ganz anderen Eintrag gehören. |

Für die Gegenprobe im vorhandenen Beispiel: erst **Inventory files** auswählen, filtern, dann **Review export** auswählen und den Filter wieder abschalten. Der bestehende Headless-Test prüft beim Einschalten die leere Auswahl **und** den leeren Detailzustand, beim Ausschalten die wiederhergestellte Liste und die leere Auswahl. Eine Auswahl nach stabiler ID ist hier nicht implementiert. Die [ListBox-Referenz](https://maikho.github.io/Maiks-UI-Casebook/de/controls/listbox/#items-and-selection) erklärt die beiden getrennten Bindings.

## Herkunft und Prüfnachweis <!-- casebook:verification -->

Eigenständig umgesetzt. Von RelayDesk stammt nur die Idee einer Liste mit getrenntem Detailbereich, kein Quellcode, kein Styling und kein Asset. Das Projekt pinnt Avalonia 12.2.1 und .NET 10. Das Headless-Testprojekt prüft Auswahl, Detailwechsel und den Filter in beiden Richtungen. Kein nativer Fenstertest und keine veröffentlichte ausführbare Vorschau.

## Quellen <!-- casebook:sources -->

- [One-Shot-Galerie: RelayDesk](<https://github.com/AvaloniaUI/avalonia.oneshots/blob/3145e6fb6ddc148ce7ac2f0e690b5f3a179a403f/samples/api-client-webhook-inspector/README.md>)
- [Avalonia: ListBox](<https://docs.avaloniaui.net/controls/data-display/collections/listbox>)
- [Lizenz- und Quellenprüfung](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/oneshot-quellenpruefung.md)
