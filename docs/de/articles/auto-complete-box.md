# AutoCompleteBox: Vorschläge anzeigen und ein Objekt auswählen

Die kleine Themensuche schlägt Einträge aus einer lokalen Liste vor. Der eingegebene Text und das ausgewählte Objekt sind getrennte Zustände. Für einen späteren Arbeitsschritt zählt die ID des ausgewählten Objekts, nicht der Text im Suchfeld.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **AutoCompleteBox**. Tippe **S**: Die Liste bleibt geschlossen. Tippe ein **e** dazu: **Setup** und **Settings** sind mögliche Treffer, ohne dass der Teiltext bereits ein Objekt auswählt. Ersetze den Text durch **ZZ**: Es gibt keinen Treffer. Tippe **Sett** und bestätige den Vorschlag **Settings** mit Pfeil nach unten und Enter. Unter dem Suchfeld erscheint **Selected ID: doc:settings**.

## So hängen die Dateien zusammen <!-- casebook:example -->

Ein `TopicChoice` hat eine stabile ID und einen Titel. Das ViewModel hält die Kandidaten, den Eingabetext in `Query` und das ausgewählte Objekt in `SelectedTopic`. Es meldet auch, wenn sich der abgeleitete Statustext ändert.

{{code path="TopicSearchViewModel.cs" region="search-state"}}

Die View erstellt das ViewModel für dieses Beispiel. Dadurch bekommen die Bindings im XAML ihren Datenkontext.

{{code path="TopicSearchView.axaml.cs" region="wire-search"}}

`MinimumPrefixLength` bestimmt, ab wann Vorschläge aufgebaut werden. `StartsWithOrdinal` vergleicht den Titelanfang ohne Berücksichtigung der Groß-/Kleinschreibung und unabhängig von der Spracheinstellung. `ValueMemberBinding` liest den Titel vom einzelnen `TopicChoice`; `SelectedItem` bindet das ganze Objekt. Bei exakt passendem Text kann das Control selbst ein Objekt zuordnen. Eine vom Menschen bewusst ausgelöste Fachaktion braucht daher eine getrennte Bestätigung. Das Beispiel löst keine solche Aktion aus.

{{code path="TopicSearchView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Linux Headless prüft Startzustand, die Zweizeichen-Schwelle, die von `Populated` gelieferten Vorschläge, den Nichttreffer und die Übernahme eines Objekts per Tastatureingabe. Es prüft nicht das native Popup, keinen Screenreader und keine asynchrone Datenquelle.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: AutoCompleteBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/AutoCompleteBox/AutoCompleteBox.cs)
