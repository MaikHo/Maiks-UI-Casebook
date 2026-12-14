# Listenauswahl nach dem Neuladen behalten

Zwei Einträge können gleich aussehen. In dieser Liste heißen beide **Review**. Nach dem Neuladen ändern sich die Reihenfolge und die Objekte. Entscheidend ist die fachliche ID: Wenn der ausgewählte Eintrag noch vorkommt, soll die Liste das **neue** Objekt anzeigen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/stable-selection`. Wähle die zweite Zeile. Das Detail zeigt **Original export**. Klicke **Reload both**: Die Zeile rückt nach oben, bleibt ausgewählt und zeigt **Updated export**. Klicke **Reload without export**: Der Export-Eintrag fehlt, die Auswahl ist leer und rechts bleibt kein altes Detail stehen.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**Model:** `SelectionItem` trennt stabile ID, Anzeigenamen und Detail. IDs müssen innerhalb der Liste eindeutig sein; Namen dürfen sich wiederholen.

{{code path="SelectionItem.cs"}}

**ViewModel:** Es merkt sich die ausgewählte ID vor dem Austausch der Liste. Nach der Bekanntgabe von `Items` sucht es die ID in den neuen Objekten und setzt `Selected` neu. Ohne Treffer wird `Selected` zu `null`. Weder die alte Position noch das alte Objekt sind dafür eine sichere Zuordnung.

{{code path="SelectionViewModel.cs"}}

**View-Code:** Der Konstruktor setzt den `DataContext`. Beide Schaltflächen lösen denselben Ladeablauf mit unterschiedlichen Testdaten aus.

{{code path="MainWindow.axaml.cs"}}

**XAML:** `ItemsSource` erhält die Liste. Über `SelectedItem` kommt die Benutzerauswahl ins ViewModel und die wiederhergestellte Auswahl zurück in die Liste.

{{code path="MainWindow.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/stable-selection/README.de.md)

## Prüfnachweis und Grenzen <!-- casebook:verification -->

[Vergleich: Auswahl beim Filtern bewusst zurücksetzen](https://maikho.github.io/Maiks-UI-Casebook/de/examples/work-queue/#filter-checks)

Die Headless-Probe prüft beide Ladezustände und das Binding von Auswahl und Detail. Die Daten sind synthetisch und bleiben im Speicher. Kein Netzwerkzugriff, keine Datenbank, keine Prüfung der nativen Bedienung oder von Screenreadern.

## Quelle <!-- casebook:sources -->

[Avalonia 12.2.1: SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
