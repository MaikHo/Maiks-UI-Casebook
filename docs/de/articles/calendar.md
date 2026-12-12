# Calendar: Einen Zeitraum direkt im Kalender auswählen

Ein Buchungsformular kann mehrere zusammenhängende Tage brauchen. Dafür zeigt `Calendar` einen Monat mit anklickbaren Tagen. Der [DatePicker](https://maikho.github.io/Maiks-UI-Casebook/de/controls/date-picker/) im Casebook erfasst dagegen ein einzelnes optionales Datum.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Calendar**. Der Juni 2027 ist sichtbar, aber noch kein Datum ausgewählt. Klicke auf den 14. und dann auf den 16.: Die Auswahl umfasst den 14., 15. und 16. Juni. Darunter steht `2027-06-14 to 2027-06-16`. Ein Klick auf den gesperrten 18. ändert die Auswahl nicht.

## So hängen die Dateien zusammen <!-- casebook:example -->

`Program.cs` fügt `BookingCalendarView` als Reiter ein. `BookingCalendarView.axaml` definiert das Control und die sichtbare Zusammenfassung. `SingleRange` erlaubt einen zusammenhängenden Bereich. Mit `AllowTapRangeSelection` reichen im Beispiel zwei Klicks: erst Anfang, dann Ende.

{{code path="BookingCalendarView.axaml" region="calendar-view"}}

Der Konstruktor in `BookingCalendarView.axaml.cs` lädt die Ansicht, stellt den Anzeigemonat ein und sperrt ein Beispieldatum. `DisplayDate` steuert, welchen Monat man sieht, nicht welche Tage ausgewählt sind. `BlackoutDates` verhindert die Auswahl gesperrter Tage im Control.

{{code path="BookingCalendarView.axaml.cs" region="configure-calendar"}}

`SelectedDates` enthält alle gewählten Tage einschließlich der Grenzen. Bei einer Änderung berechnet `ShowSelection` aus genau dieser Sammlung den Text. Der Zustand gehört nur zu dieser Ansicht; ein Model oder ViewModel wäre für das Beispiel unnötig.

{{code path="BookingCalendarView.axaml.cs" region="show-selection"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Linux Headless klickt die sichtbaren Tageszellen an. Der Test prüft Auswahl, Text und den Klick auf das gesperrte Datum. Das ersetzt keine native Touch- oder Screenreader-Prüfung. Bei einer echten Buchung muss die Fachlogik die Verfügbarkeit beim Speichern erneut prüfen; der Kalender reserviert nichts.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: Calendar.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Calendar/Calendar.cs)
- [Avalonia 12.2.1: CalendarItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Calendar/CalendarItem.cs)
- [Offizielle Calendar-Dokumentation](https://docs.avaloniaui.net/controls/input/date-and-time/calendar)
