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

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe wählt den zweiten gleichnamigen Eintrag im gerenderten Fenster aus und klickt beide Buttons. Sie prüft IDs, Reihenfolge, die ursprüngliche Instanz sowie den deaktivierten Undo-Button vor und nach der Aktion. Die Gegenprobe mit falscher Einfügeposition muss scheitern. Alles bleibt im Arbeitsspeicher; keine echte Löschung, kein Timer, keine neue Abhängigkeit. Native Bedienung und Screenreader sind nicht geprüft.

[Command direkt in einer Zeile](https://maikho.github.io/Maiks-UI-Casebook/de/examples/row-action/) · [Stabile Auswahl nach ID](https://maikho.github.io/Maiks-UI-Casebook/de/examples/stable-selection/) · [Änderung vor dem Speichern abbrechen](https://maikho.github.io/Maiks-UI-Casebook/de/examples/dialog-edit/)

## Quellen <!-- casebook:sources -->

[Avalonia: ListBox](https://docs.avaloniaui.net/controls/data-display/collections/listbox) · [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
