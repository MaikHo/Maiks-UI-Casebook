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

## Wertgleichheit ist nicht Objektidentität <!-- casebook:record-identity -->

Drücke nach **Reload both** dieselbe Schaltfläche noch einmal. Das Detail bleibt **Updated export**, weil die Werte gleich sind. Trotzdem legt Reload neue SelectionItem-Records an. Die fachliche ID beantwortet, *welcher Eintrag* ausgewählt sein soll. Equals beantwortet, *ob die Record-Werte gleich sind*. ReferenceEquals beantwortet, *ob beide Verweise dasselbe Objekt meinen*.

| Schritt | Auswahl und Objekt im geprüften Beispiel |
| --- | --- |
| Erstes Reload both | Neue Exportinstanz; neuer Detailtext. |
| Zweites Reload both | Wertgleich zum vorherigen Record, aber neue Instanz in Items, Selected und ListBox.SelectedItem. |
| Reload without export | Keine Auswahl und kein altes Detail. |
| Reload both danach | Export ist wieder vorhanden, bleibt aber ungewählt. |

Der Setter von Selected verwendet bewusst ReferenceEquals, nicht Equals. Sonst kann bei wertgleichen Records die tatsächliche Zuweisung ausbleiben, obwohl das alte Objekt nicht mehr in Items liegt. Das ist besonders wichtig, wenn ein ViewModel unabhängig von einer View verwendet oder getestet wird. Die erneute Benachrichtigung nach ItemsSource-Wechsel ist dagegen für die Bindungsreihenfolge zuständig; sie ersetzt keine korrekte Zuweisung.

Die eigene Headless-Probe unter Avalonia 12.2.1 prüft die vier Ladeabläufe per Schaltfläche und zusätzlich zwei Neuladungen eines getrennten ViewModels. In einer lokalen Gegenprobe wurde ausschließlich dessen Setter auf Equals umgestellt: Die getrennte ViewModel-Prüfung schlug fehl, während die vorherigen UI-Prüfungen durchliefen. TwoWay-Rückmeldungen der View können also im beobachteten Ablauf einen Fehler im ViewModel verdecken. Der unveränderte Setter mit ReferenceEquals besteht alle Prüfungen. Daraus folgt keine allgemeine Garantie für alle Auswahlmodelle, verzögerten Bindungen oder Plattformen.

[Prüfprogramm (C#)](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/stable-selection-headless/Program.cs)

## Prüfnachweis und Grenzen <!-- casebook:verification -->

[Vergleich: Auswahl beim Filtern bewusst zurücksetzen](https://maikho.github.io/Maiks-UI-Casebook/de/examples/work-queue/#filter-checks)

Die Headless-Probe prüft beide Ladezustände und das Binding von Auswahl und Detail. Die Daten sind synthetisch und bleiben im Speicher. Kein Netzwerkzugriff, keine Datenbank, keine Prüfung der nativen Bedienung oder von Screenreadern.

## Quelle <!-- casebook:sources -->

[Avalonia 12.2.1: SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
