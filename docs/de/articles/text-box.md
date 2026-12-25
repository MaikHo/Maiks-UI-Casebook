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

## Wenn Undo nach einer verzögerten Bindung verschwindet <!-- casebook:delayed-binding-undo -->

Bei einer `TwoWay`-Bindung mit `Delay` kann die Eingabe im TextBox schon sichtbar sein, während der Wert im ViewModel erst später aktualisiert wird. Meldet das ViewModel denselben Text zurück, handelt es sich nicht um eine neue Benutzereingabe. In Avalonia 12.2.1 konnte dieses verzögerte Echo jedoch als externe Textersetzung behandelt werden und dadurch die Undo/Redo-Historie löschen.

Avalonia 12.2.2 unterscheidet hier anhand des exakten Textvergleichs: Ein identisches Echo löscht die Historie nicht; eine tatsächlich abweichende externe Ersetzung wird weiterhin wie zuvor behandelt. Der [Regressionsfall](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/TextBoxTests.cs#L1475-L1512) bindet den Text an eine Eigenschaft mit 300 ms Verzögerung, bearbeitet ihn, löst den Timer aus und prüft, dass Undo weiterhin zum vorherigen Bearbeitungszustand zurückkehrt.

Bei der Fehlersuche also zunächst prüfen, ob der gebundene Wert nur zurückgemeldet oder tatsächlich verändert wird (etwa durch Normalisierung im Setter). Die Korrektur betrifft nur das identische Echo; sie verspricht keine unveränderte Historie für beliebige externe Textänderungen. Das Casebook-Beispiel bleibt auf 12.2.1 und demonstriert diese Bindung nicht. Der Befund stammt aus dem Versionsvergleich und dem Upstream-Test; dieser Test wurde hier nicht selbst ausgeführt.

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [TextBox](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs).

Avalonia 12.2.2: [TextBox-Validator](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs#L678-L689) · [PR #22518](https://github.com/AvaloniaUI/Avalonia/pull/22518).
