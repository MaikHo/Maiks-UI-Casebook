# Label: Beschriftung mit einem Eingabefeld verbinden

Wenn du auf **Ticket** klickst oder Alt+T drückst, springt der Fokus in das Ticketfeld. Beim zweiten Feld ist der Buchstabe G für **Group** hinterlegt. Ein `TextBlock` würde an dieser Stelle zwar Text anzeigen, aber nicht von sich aus den Fokus an das Feld weitergeben.

## Welche Eigenschaft wofür? <!-- casebook:type-and-api -->

`Content` ist der sichtbare Text; der Unterstrich vor einem Buchstaben legt die Zugriffstaste fest. `Target` verweist auf das `x:Name` des Eingabefelds. Bei `Label` ist `IsTabStop` standardmäßig aus: Die Tab-Taste soll ins Feld führen, nicht zusätzlich auf dessen Beschriftung.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Label**. Wechsle zuerst in das Group-Feld und drücke Alt+T. Klicke anschließend auf die Beschriftung **Group**. Der Fokus wandert jeweils zum zugehörigen Eingabefeld.

## Welche Datei übernimmt was? <!-- casebook:example -->

Die Zuordnung steht in `TicketFormView.axaml`. Der Name hinter `Target` muss exakt zum `x:Name` passen. Die beiden Textfelder sind normale Avalonia-Controls, keine Objekte aus einem ViewModel. Die transparente Hintergrundfläche macht den Bereich im Beispiel anklickbar, ohne ihn einzufärben.

{{code path="TicketFormView.axaml" region="form-labels"}}

`TicketFormView.axaml.cs` lädt die View. Es gibt hier weder einen Command noch ein künstliches ViewModel, denn die Zuordnung ist reine View-Logik.

{{code path="TicketFormView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung prüft den Fokus nach Zugriffstaste und Klick sowie den unveränderten Standard für `IsTabStop`. Ohne `Target` muss der Fokusvergleich für die Zugriffstaste fehlschlagen. Keine native Prüfung oder Screenreader-Abnahme.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [Label](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Label.cs).
