# TextBox: Zeilenwechsel, sichtbaren Umbruch und Nur-Lesen unterscheiden

**Title** ist einzeilig, **Notes** kann mehrere Zeilen aufnehmen und **Reference** zeigt einen Wert an, den man nicht bearbeiten kann.

## Welche Eigenschaft macht was? <!-- casebook:type-and-api -->

Enter verändert den gespeicherten Text nur, wenn `AcceptsReturn` einen Zeilenwechsel erlaubt. `TextWrapping` steuert die Darstellung von langem Text. Ein sichtbarer Umbruch fügt kein Zeilenwechselzeichen in `Text` ein. `IsReadOnly` verhindert die Bearbeitung in diesem Control; es ersetzt keine Validierung oder Berechtigungsprüfung.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **TextBox**. Tippe in beiden Eingabefeldern A, Enter und B. In Title steht AB, in Notes stehen A und B auf zwei Zeilen. Beim Tippen in Reference bleibt der Wert erhalten.

## Wo gehört welcher Ausschnitt hin? <!-- casebook:example -->

Die drei Felder und ihre Beschriftungen stehen in `TextEntryView.axaml`. Für diesen Vergleich halten die Controls ihren Text selbst. Der View-Konstruktor lädt das XAML; dafür braucht es weder ein ViewModel noch einen DataContext. Wenn der Wert außerhalb der View gebraucht wird, binde ihn an die fachlich zuständige Eigenschaft.

{{code path="TextEntryView.axaml" region="text-entry-fields"}}

Der Konstruktor in `TextEntryView.axaml.cs` lädt diese Felder aus dem XAML. Der vorhandene Starter erzeugt die View beim Aufbau der Reiter.

{{code path="TextEntryView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test sendet Tastatureingaben und prüft das gespeicherte Zeilenwechselzeichen sowie den unveränderten Nur-Lesen-Wert. Sichtbarer Umbruch, native Eingabemethoden, Touch und Screenreader sind nicht geprüft.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [TextBox](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs).
