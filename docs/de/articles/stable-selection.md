# Listenauswahl nach dem Neuladen behalten

Zwei Einträge können gleich aussehen. In dieser Liste heißen beide **Review**. Nach dem Neuladen ändern sich die Reihenfolge und die Objekte. Entscheidend ist die fachliche ID: Wenn der ausgewählte Eintrag noch vorkommt, soll die Liste das **neue** Objekt anzeigen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/stable-selection`. Wähle die zweite Zeile. Das Detail zeigt **Original export**. Klicke **Reload both**: Die Zeile rückt nach oben, bleibt ausgewählt und zeigt **Updated export**. Klicke **Reload without export**: Der Export-Eintrag fehlt, die Auswahl ist leer und rechts bleibt kein altes Detail stehen.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**Model:** `SelectionItem` trennt stabile ID, Anzeigenamen und Detail. IDs müssen innerhalb der Liste eindeutig sein; Namen dürfen sich wiederholen.

{{code path="SelectionItem.cs"}}

**ViewModel:** Es merkt sich die ausgewählte ID vor dem Austausch der Liste. Es sucht die ID in den neuen Objekten und setzt den zusammengehörigen Listenzustand und die Auswahl vor der ersten Benachrichtigung. Nach `Items` bestätigt es die Auswahl erneut, weil eine gebundene View während dieser Benachrichtigung rückmelden kann. Ohne Treffer wird `Selected` zu `null`. Weder die alte Position noch das alte Objekt sind dafür eine sichere Zuordnung.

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

Die eigene Headless-Probe unter Avalonia 12.2.1 prüft die vier Ladeabläufe per Schaltfläche und zusätzlich zwei Neuladungen eines getrennten ViewModels. In einer lokalen Gegenprobe wurde ausschließlich dessen Setter auf Equals umgestellt: Die getrennte ViewModel-Prüfung schlug fehl, während die vorherigen UI-Prüfungen durchliefen. TwoWay-Rückmeldungen der View können also im beobachteten Ablauf einen Fehler im ViewModel verdecken. Der unveränderte Setter mit ReferenceEquals bleibt für gewöhnliche Auswahlzuweisungen zuständig. Der später ergänzte Reload-Ablauf setzt den zusammengehörigen Modellzustand vor der ersten Meldung (siehe unten). Daraus folgt keine allgemeine Garantie für alle Auswahlmodelle, verzögerten Bindungen oder Plattformen.

[Prüfprogramm (C#)](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/stable-selection-headless/Program.cs)

## Konsistenter Zustand bei der ersten Items-Benachrichtigung <!-- casebook:reload-notification -->

Eine abschließend korrekte Listenauswahl genügt nicht, wenn ein anderer synchroner Empfänger auf `PropertyChanged(nameof(Items))` reagiert und sofort Details oder mögliche Aktionen berechnet. Vor der Korrektur tauschte das ViewModel nur die Liste aus und meldete sie, während `Selected` noch auf den alten Record zeigte. Der neue Test schlug genau bei dieser Benachrichtigung fehl, nachdem die bisherigen UI-Prüfungen erfolgreich waren.

| Beobachtung beim Items-Ereignis ohne View | Aktuelle Auswahl | Detail |
| --- | --- | --- |
| Erstes Reload both | Neue Exportinstanz aus Items[0] | Updated export |
| Zweites Reload both | Wieder neue, wertgleiche Exportinstanz aus Items[0] | Updated export |
| Reload without export | null | No item selected. |

Im jetzigen `Reload` berechnet das ViewModel die wiederhergestellte Auswahl und weist sie dem Feld zu, bevor es `Items` meldet. Der unabhängige Empfänger kann damit bereits die zusammengehörigen Werte lesen. Anschließend wird die Auswahl nach der Benachrichtigung über den normalen Setter erneut gesetzt und werden die abschließenden Meldungen gesendet. Dadurch bleiben die vier bisherigen gebundenen UI-Abläufe erhalten.

Das ist keine atomare Transaktion über alle Avalonia-Bindings: Beispielsweise kann eine View beim Wechsel der ItemsSource synchron zurückschreiben. In einer größeren Anwendung sollten externe Aktionen erst nach einem eindeutig definierten Abschluss des Ladevorgangs erfolgen. Der Test prüft hier ausdrücklich die drei synchronen Modellbeobachtungen ohne View und die vier bereits vorhandenen UI-Endzustände separat. Konkurrierende oder reentrant gestartete Reloads, Persistenz und native Bedienung sind nicht geprüft.

## Prüfnachweis und Grenzen <!-- casebook:verification -->

[Vergleich: Auswahl beim Filtern bewusst zurücksetzen](https://maikho.github.io/Maiks-UI-Casebook/de/examples/work-queue/#filter-checks)

Die Headless-Probe prüft beide Ladezustände und das Binding von Auswahl und Detail. Die Daten sind synthetisch und bleiben im Speicher. Kein Netzwerkzugriff, keine Datenbank, keine Prüfung der nativen Bedienung oder von Screenreadern.

## Quelle <!-- casebook:sources -->

[Avalonia 12.2.1: SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)

[Avalonia 12.2.2: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
