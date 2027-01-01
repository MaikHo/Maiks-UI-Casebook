# TimePicker: eine optionale Prüfuhrzeit wählen

Für eine Prüfung kann eine Uhrzeit vorgesehen sein, ohne dass schon ein Datum feststeht. Das Feld ist zunächst leer und darf leer bleiben.

## Eigenschaften und Zustand <!-- casebook:type-and-api -->

In Avalonia 12.2.1 hat `SelectedTime` den Typ `TimeSpan?` und bindet standardmäßig in beide Richtungen. Der Wert bezeichnet hier eine Uhrzeit, keine Dauer, kein Datum und keine Zeitzone. `null` bedeutet „nicht gesetzt“; `00:00` bedeutet Mitternacht. Ohne Auswahl beginnt das Auswahlfenster bei der lokalen Uhrzeit. Das Öffnen übernimmt diesen Wert noch nicht.

`ClockIdentifier="24HourClock"` zeigt die Uhrzeit im 24-Stunden-Format; `12HourClock` ist die Alternative. Mit `MinuteIncrement="15"` springt die Minutenauswahl in Viertelstunden. Das prüft keine Werte, die an anderer Stelle gesetzt werden. Wenn nur Viertelstunden erlaubt sind, muss die Fachlogik das vor dem Speichern separat prüfen. Dieses Beispiel speichert nichts.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **TimePicker**. Öffne die leere Auswahl, ändere die Uhrzeit und bestätige. Öffne die Auswahl erneut, ändere die Minuten und drücke Escape: Die zuvor bestätigte Uhrzeit bleibt stehen. **Clear time** leert das Feld.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**ViewModel:** `InspectionTime` hält den optionalen Formularwert. Ein separates Domain-Modell ist hier nicht nötig. `PropertyChanged` meldet Änderungen aus dem ViewModel an die Oberfläche.

{{code path="InspectionTimeViewModel.cs" region="optional-time"}}

**View und DataContext:** Die View erstellt das ViewModel. Die Schaltfläche setzt dieselbe Eigenschaft wieder auf `null` und lässt das Binding am Control bestehen.

{{code path="InspectionTimeView.axaml.cs" region="wire-time"}}

**XAML:** Das TwoWay-Binding gibt erst den bestätigten Wert an das ViewModel weiter. Änderungen im ViewModel erscheinen umgekehrt wieder im Picker.

{{code path="InspectionTimeView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Importierte Uhrzeit und Bestätigung <!-- casebook:imported-time -->

Ein importierter Formularwert kann genauer sein als der Picker. `MinuteIncrement` und `UseSeconds` ändern nicht unmittelbar den bereits gebundenen `TimeSpan?`. Beim Öffnen übernimmt der Presenter diesen Wert als Ausgangspunkt; seine Selektoren haben jedoch eigene Raster und Layoutzustände. Beim Bestätigen baut er einen neuen `TimeSpan` aus Stunden, Minuten und optional Sekunden auf, ohne Bruchteile. Der neue Wert wird über `SetCurrentValue` weitergegeben, ohne das TwoWay-Binding zu entfernen.

Die folgende Probe beginnt nach dem Rücksetzen des vorhandenen 24-Stunden-Beispiels bei `MinuteIncrement=15`, `UseSeconds=false` und verwendet die echte View sowie ihr gebundenes ViewModel:

| Aktion | Wert im ViewModel |
| --- | --- |
| Import `09:08:42.500` | `09:08:42.500` |
| Öffnen, Minuten-Selektor meldet `0` | `09:08:42.500` |
| Escape ohne Bestätigung | `09:08:42.500` |
| Wieder öffnen, Bestätigung ohne weitere Eingabe | `09:00:00` |
| `UseSeconds=true`, Import `09:15:42.500`, öffnen und bestätigen | `09:15:42` |

Der Rasterwert `0` ist das beobachtete Ergebnis dieses konkreten Headless-Ablaufs, keine allgemeine Rundungsregel oder Garantie für die optische Position des Selektors. Der Originalcode von `DateTimePickerPanel` unterscheidet den berechneten Wert vom Index und aktualisiert die Scrollposition. Wenn die Genauigkeit fachlich wichtig ist, bewahre den Importwert getrennt als Original und verwende den Picker als Entwurf. Übernimm erst nach ausdrücklicher fachlicher Bestätigung und prüfe dabei auch Sekunden und Bruchteile. Das Beispiel speichert weiterhin keine Datei und implementiert keine Importfunktion; die Probe setzt den importierten Formularwert direkt im ViewModel.

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test prüft den leeren Start, einen Wert aus dem ViewModel, die Bestätigung im Auswahlfenster, Escape ohne Übernahme und das Rücksetzen. Native Fenster, alle Ländereinstellungen und Screenreader sind damit nicht geprüft.


Zusätzliche echte Linux-Fluent-Headless-12.2.1-Probe im [Prüfprogramm](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs): fünf Import-/Bestätigungszustände wie oben. Drei Originaldateien der beiden Versionen sind bytegleich; keine 12.2.2-Laufzeit-, Native-, Pixel-, Kultur- oder fachliche Speicherprüfung. Keine neue Lieferabhängigkeit.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: TimePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/TimePicker.cs)
- [Avalonia 12.2.1: TimePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/TimePickerPresenter.cs)

- [Avalonia 12.2.1: DateTimePickerPanel.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DateTimePickerPanel.cs)
- [Avalonia 12.2.2: TimePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/TimePicker.cs)
- [Avalonia 12.2.2: TimePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/TimePickerPresenter.cs)
- [Avalonia 12.2.2: DateTimePickerPanel.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/DateTimePickerPanel.cs)
