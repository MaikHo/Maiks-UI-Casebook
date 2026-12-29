# Label: Beschriftung mit einem Eingabefeld verbinden

Wenn du auf **Ticket** klickst oder Alt+T drückst, springt der Fokus in das Ticketfeld. Beim zweiten Feld ist der Buchstabe G für **Group** hinterlegt. Ein `TextBlock` würde an dieser Stelle zwar Text anzeigen, aber nicht von sich aus den Fokus an das Feld weitergeben.

## Welche Eigenschaft wofür? <!-- casebook:type-and-api -->

`Content` ist der sichtbare Text; der Unterstrich vor einem Buchstaben legt die Zugriffstaste fest. `Target` verweist auf das `x:Name` des Eingabefelds. Bei `Label` ist `IsTabStop` standardmäßig aus: Die Tab-Taste soll ins Feld führen, nicht zusätzlich auf dessen Beschriftung.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Label**. Wechsle zuerst in das Group-Feld und drücke Alt+T. Klicke anschließend auf die Beschriftung **Group**. Der Fokus wandert jeweils zum zugehörigen Eingabefeld.

## Warum ein Klick neben dem Text manchmal nicht wirkt <!-- casebook:label-padding-hit-test -->

Ein korrekt gesetztes `Target` genügt nicht, wenn der Zeiger im Innenabstand (`Padding`) gar keinen Treffer auf die Beschriftung erzeugt. `Label` reagiert auf einen linken Pointer-Press und ruft `Target.Focus()` auf. Die Fokuslogik und der Hit-Test sind zwei unterschiedliche Schritte.

- **Avalonia 12.2.1:** Die Standard-Templates von Fluent, Fluent2 und Simple geben den `Background` an den `ContentPresenter` weiter, setzen aber selbst keinen Hintergrund. Ohne Hintergrund kann ein Klick im leeren Padding den Label-Handler verfehlen. Im Beispiel ist daher `Background="Transparent"` ausdrücklich gesetzt. Transparent bedeutet hier eine vorhandene, unsichtbar gezeichnete Fläche, nicht dasselbe wie `null`.
- **Avalonia 12.2.2:** Die drei Standard-Themes setzen `Background` auf `Transparent`. Dieser Setter gehört zum Theme und nicht zum Konstruktor von `Label`. Ein eigener lokaler Wert, ein eigener ControlTheme oder ein anderes Template können das Verhalten wieder ändern. Die Zuordnung zu `Target` und der Standard `IsTabStop=false` bleiben unverändert.

Wenn die Zugriffstaste funktioniert, aber ein Klick ins Padding nicht: zuerst prüfen, ob der Label-Bereich überhaupt am Hit-Test teilnimmt (Hintergrund, Template und überlagernde Controls), dann die Zielzuordnung und ob das Feld Fokus annehmen kann. Einen zusätzlichen Command oder ein künstliches ViewModel brauchst du dafür nicht.

## Welche Datei übernimmt was? <!-- casebook:example -->

Die Zuordnung steht in `TicketFormView.axaml`. Der Name hinter `Target` muss exakt zum `x:Name` passen. Die beiden Textfelder sind normale Avalonia-Controls, keine Objekte aus einem ViewModel. Die transparente Hintergrundfläche macht den Bereich im Beispiel anklickbar, ohne ihn einzufärben.

{{code path="TicketFormView.axaml" region="form-labels"}}

`TicketFormView.axaml.cs` lädt die View. Es gibt hier weder einen Command noch ein künstliches ViewModel, denn die Zuordnung ist reine View-Logik.

{{code path="TicketFormView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung prüft den Fokus nach Zugriffstaste und Klick sowie den unveränderten Standard für `IsTabStop`. Ohne `Target` muss der Fokusvergleich für die Zugriffstaste fehlschlagen. Eine zusätzliche Probe in Avalonia 12.2.1/Fluent vergrößert das Ticket-Label-Padding auf 20 DIP und klickt auf den lokalen Punkt (5, 5), außerhalb des Texts: explizites Transparent fokussiert das Ticketfeld, lokales null nicht, erneut Transparent wieder ja. Vor jedem Klick wird der Fokus ins Group-Feld gesetzt. Das zeigt den tatsächlichen vorhandenen Beispielpfad, nicht nur den Eventhandler. Die Originaltests in 12.2.2 prüfen einen Klick im Padding für Fluent, Fluent2 und Simple; sie wurden hier als Quelle gelesen, nicht selbst ausgeführt. Keine eigene 12.2.2-Laufzeit-, native oder Screenreader-Prüfung.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [Label](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Label.cs).

Theme-Vergleich (gepinnt):

- Fluent: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/Label.xaml), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent/Controls/Label.xaml).
- Fluent2: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent2/Controls/Label.axaml), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent2/Controls/Label.axaml).
- Simple: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Simple/Controls/Label.xaml), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Simple/Controls/Label.xaml).
- [Label 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Label.cs), [#22911](https://github.com/AvaloniaUI/Avalonia/pull/22911), [Originaltests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Themes.UnitTests/LabelTests.cs).
