# ToggleSplitButton: Zustand und zusätzliche Aktion getrennt

Der ToggleSplitButton verbindet eine boolesche Umschaltung mit einem Pfeil für zusätzliche Optionen. Im Beispiel schaltet der Hauptteil eine fiktive Vorschau ein oder aus. Das Flyout ändert unabhängig davon den Vorschau-Modus. Kein Preview-Bild wird gerendert oder gespeichert.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ToggleSplitButton**. Anfangs steht dort **Preview off · Standard · commands: 0**. Klicke **Preview**: Der Zustand wird On und der Hauptcommand wird einmal aufgerufen. Öffne den Pfeil: Der Zustand ändert sich nicht. Wähle **Detail mode**: Der Status zeigt **Preview on · Detail · commands: 1**. Klicke wieder auf den Hauptteil: Die Vorschau wird Off, der Modus bleibt Detail.

## API und Ereignisreihenfolge <!-- casebook:type-and-api -->

| API | Bedeutung in 12.2.1 |
| --- | --- |
| `IsChecked` | `StyledProperty<bool>`, standardmäßig false, TwoWay-Default |
| `IsCheckedChanged` | Geroutetes Bubble-Ereignis für Zustandsänderung am eingehängten Control |
| `Command` / `Click` | Hauptaktion nach dem Toggle; markiert ein Click-Handler das Ereignis als Handled, führt die Grundimplementierung den Command nicht aus |
| `Flyout` | Zweiter Teil öffnet Inhalte; eine Variante kann einen eigenen Befehl auslösen |
| `:checked` | Pseudoklasse für aktiven Zustand; gleicher Default-Style wie SplitButton |

Der ToggleSplitButton leitet sich von SplitButton ab. `OnClickPrimary` ändert zunächst `IsChecked` mit `SetCurrentValue`. Erst danach ruft er den Basispfad auf, der das Click-Ereignis auslöst und bei nicht behandeltem Ereignis einen ausführbaren Command aufruft. `Click.Handled` ist **kein Veto** gegen die schon vorgenommene Umschaltung. Wer einen fachlichen Vorgang bestätigen oder ablehnen muss, sollte den UI-Zustand nicht mit einem bereits wirksamen Speichervorgang gleichsetzen. Setze bei fehlender Freigabe den Commandzustand bzw. ein explizites Bestätigungskonzept passend ein. In der geprüften Version wirkt eine Sperre des Hauptcommands auf beide Teile.

## So hängen die Dateien zusammen <!-- casebook:example -->

Das ViewModel hält den booleschen Vorschauzustand und den Modus getrennt. Der Hauptcommand beobachtet den durch die Bindung bereits gesetzten Zustand und zählt Ausführungen. Er schaltet die Property nicht ein zweites Mal. Der zusätzliche Command legt nur den Detailmodus fest. Der Text ist ein berechneter Präsentationszustand; das Beispiel braucht kein separates Fachmodel.

{{code path="PreviewToggleViewModel.cs" region="preview-toggle-model"}}

Die View instanziiert das ViewModel; das echte Objekt gelangt als DataContext zu den typgeprüften Bindings. Beim Programmstart erscheint die View als eigener Reiter.

{{code path="PreviewToggleView.axaml.cs" region="wire-preview-toggle"}}

Das XAML bindet `IsChecked` ausdrücklich TwoWay. Die Hauptaktion und der Button im Flyout binden unterschiedliche Commands. Der TextBlock zeigt den gemeinsamen Status.

{{code path="PreviewToggleView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die eigene Fluent-Headless-Prüfung mit Avalonia 12.2.1 belegt die Zustände und das Ereignisverhalten am tatsächlichen Beispiel:

| Aktion | Beobachtung |
| --- | --- |
| Start | Off, Standard, kein Command |
| Hauptteil anklicken | On, ViewModel true, `:checked`, IsCheckedChanged vor Click; Command beobachtet true |
| Pfeil öffnen und Detail mode wählen | Vorschau bleibt On, Detailmodus ändert sich, Hauptcommand unverändert |
| ViewModel auf false setzen | Control Off, kein Click oder zusätzlicher Command |
| Click als Handled markieren, Hauptteil klicken | Zustand und gebundene Quelle On; keine zusätzliche Command-Ausführung |
| Weiterer unbehandelter Hauptklick | Off, Command beobachtet false |
| Hauptcommand sperren | Beide Teile effektiv deaktiviert |

Quellstand 12.2.1 und 12.2.2 für ToggleSplitButton und SplitButton verglichen: Die beiden konkreten Quelldateien sind bytegleich. Laufzeitprüfungen nur für die bestehende 12.2.1-Paketbasis. Keine Native-/Screenreader-/plattformübergreifende Eingabeprüfung oder neue Lieferabhängigkeit. Verwandt: [SplitButton](https://maikho.github.io/Maiks-UI-Casebook/de/controls/split-button/) für eine reine Hauptaktion ohne dauerhaftes Toggle, [ToggleButton](https://maikho.github.io/Maiks-UI-Casebook/de/controls/toggle-button/) ohne getrenntes Flyout.

## Quellen <!-- casebook:sources -->

- [ToggleSplitButton 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitButton/ToggleSplitButton.cs#L18-L116)
- [SplitButton Hauptaktion 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitButton/SplitButton.cs#L405-L456)
- [ToggleSplitButton 12.2.2 Vergleichsstand](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/SplitButton/ToggleSplitButton.cs)
- [SplitButton 12.2.2 Vergleichsstand](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/SplitButton/SplitButton.cs)
