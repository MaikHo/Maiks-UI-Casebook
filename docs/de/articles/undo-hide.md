# Listeneintrag ausblenden und einmal wiederherstellen

Wenn eine Aktion schon sichtbar ist, hilft ein Abbrechen-Button nicht mehr. Dieses Beispiel blendet einen Eintrag nur in der Liste aus. **Undo** bringt den zuletzt ausgeblendeten Eintrag an seine alte Position zurück.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Reiter **Undo Hide**. Am Anfang sind beide Buttons deaktiviert. Wähle **B-02 Review**, nicht **A-01 Review**, und klicke **Hide selected**. Jetzt bleiben A-01 und C-03. Klicke **Undo hide**: B-02 steht wieder dazwischen und Undo ist wieder deaktiviert.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**Datenobjekt:** Die ID unterscheidet die beiden Einträge mit dem Titel `Review`. Der Titel dient der Anzeige, nicht der Identifikation.

{{code path="UndoRow.cs"}}

**ViewModel:** Der erste Command merkt sich den ausgewählten Eintrag und seinen Index vor dem Ausblenden. Der zweite fügt dieselbe Instanz am gespeicherten Index wieder ein und verbraucht den Undo-Schritt. `CanExecuteChanged` sagt der View, wann die Buttons ihren Zustand neu prüfen sollen. Wer zwei Zeilen nacheinander ausblendet, kann nur die letzte Änderung rückgängig machen.

{{code path="UndoHideViewModel.cs"}}

**View-Code:** Der Konstruktor erstellt das ViewModel für diese View und setzt es als `DataContext`.

{{code path="UndoHideView.axaml.cs"}}

**XAML:** Die Liste zeigt `Rows` an. Das Two-Way Binding von `SelectedItem` meldet die Auswahl ans ViewModel und kann sie beim Ausblenden zurücksetzen. Das `DataTemplate` beschreibt die Darstellung einer einzelnen Zeile. Die Buttons lesen ihre Commands aus dem ViewModel, nicht aus der Zeile.

{{code path="UndoHideView.axaml"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Wertgleichheit ist keine Listenzugehörigkeit <!-- casebook:owned-row-identity -->

Zwei getrennt erzeugte Records `UndoRow("B-02", "Review")` sind wertgleich. Es sind dennoch verschiedene Objekte. Eine Auswahl aus einer veralteten Aktualisierung oder einem anderen ViewModel darf deshalb nicht allein wegen gleicher Feldwerte übernommen werden.

Die frühere Implementierung übernahm jede Auswahl und suchte anschließend mit `_rows.IndexOf(row)`. Bei einem fremden, wertgleichen Record entfernte Hide den echten Listeneintrag; Undo fügte jedoch die fremde Instanz ein. IDs und Reihenfolge sahen korrekt aus, aber das ursprüngliche Objekt war verloren. Dieser Fehler wurde direkt am unveränderten ViewModel reproduziert, unabhängig davon, wie die ListBox mit fremder Auswahl umgeht.

| Versuch | Erwartetes Ergebnis in diesem Beispiel |
| --- | --- |
| Fremder wertgleicher Record ohne Auswahl | Keine Auswahl; Hide und Undo bleiben deaktiviert |
| Fremder wertgleicher Record nach gültiger Auswahl | Die bisherige gültige Auswahl bleibt erhalten |
| Echten zweiten Eintrag ausblenden | Instanz und Index werden gespeichert, Auswahl geleert |
| Ausgeblendete Instanz vor Undo erneut auswählen | Abgewiesen, da nicht mehr in der Liste |
| Einmal Undo | Ursprüngliche Instanz an derselben Position |
| Wiederhergestellte Instanz auswählen | Hide ist erneut verfügbar |

Das korrigierte ViewModel prüft bei der Auswahlzuweisung und bei der Ermittlung des Löschindex mit `ReferenceEquals` gegen die aktuell enthaltenen Instanzen. Der Command-Zustand gibt Rückmeldung an die Oberfläche; der Vorgang selbst prüft trotzdem die Zugehörigkeit. Das Beispiel arbeitet mit festen Instanzen im Speicher. Bei einem Neuladen nach ID muss der stabile Schlüssel zuerst dem tatsächlichen neuen Listenobjekt zugeordnet werden.

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe wählt den zweiten gleichnamigen Eintrag im gerenderten Fenster aus und klickt beide Buttons. Sie prüft IDs, Reihenfolge, die ursprüngliche Instanz sowie den deaktivierten Undo-Button vor und nach der Aktion. Die Gegenprobe mit falscher Einfügeposition muss scheitern. Der zusätzliche gesperrte Avalonia-12.2.1-Headless-Lauf unter Linux enthält einen separaten ViewModel-Test (die ursprüngliche Instanzprüfung schlug fehl) und die Prüfung des deaktivierten Hide-Buttons nach fremder Zuweisung in der gebundenen View. Das Beispiel ist synchron; Parallelität, persistentes Undo und native Eingabe sind nicht geprüft. Alles bleibt im Arbeitsspeicher; keine echte Löschung, kein Timer, keine neue Abhängigkeit. Native Bedienung und Screenreader sind nicht geprüft.

[Command direkt in einer Zeile](https://maikho.github.io/Maiks-UI-Casebook/de/examples/row-action/) · [Stabile Auswahl nach ID](https://maikho.github.io/Maiks-UI-Casebook/de/examples/stable-selection/) · [Änderung vor dem Speichern abbrechen](https://maikho.github.io/Maiks-UI-Casebook/de/examples/dialog-edit/)

## Quellen <!-- casebook:sources -->

[Avalonia: ListBox](https://docs.avaloniaui.net/controls/data-display/collections/listbox) · [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)

[Microsoft: Gleichheit von C#-Records](https://github.com/dotnet/docs/blob/2090bc3bcd15bfc5be7c54351d68e47468af4a55/docs/csharp/language-reference/builtin-types/record.md#value-equality) · [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
