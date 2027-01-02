# DatePicker: ein optionales Prüfdatum wählen

Ein Prüfdatum muss nicht schon beim Öffnen des Formulars feststehen. Der DatePicker darf deshalb leer sein. Die Schaltfläche **Clear date** setzt eine getroffene Auswahl zurück. [CalendarDatePicker](https://maikho.github.io/Maiks-UI-Casebook/de/controls/calendar-date-picker/) bietet alternativ ein direktes Texteingabefeld und einen aufklappbaren Kalender.

## Eigenschaften und Zustand <!-- casebook:type-and-api -->

`SelectedDate` hat in Avalonia 12.2.1 den Typ `DateTimeOffset?` und bindet standardmäßig in beide Richtungen. Der Wert `null` bedeutet „nicht gesetzt“. Beim Öffnen des Auswahlfensters ohne Auswahl startet die Anzeige beim heutigen Datum; erst das Bestätigen setzt den gebundenen Wert. Das eingebaute `DatePicker.Clear()` setzt ebenfalls `null`. Hier setzt die Schaltfläche stattdessen den Wert im ViewModel zurück, damit man die Rückrichtung des Bindings sieht.

Ein Prüfdatum beschreibt einen Kalendertag, nicht automatisch einen Zeitpunkt. Wenn die Fachlogik nur Jahr, Monat und Tag braucht, entscheide explizit über diese Umwandlung. Umwandlung nach UTC kann ein Datum nahe Mitternacht auf den Vortag verschieben. Dieses Beispiel speichert nichts.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **DatePicker**. Öffne die leere Auswahl, ändere den Tag und bestätige. Danach erscheint das gewählte Datum. **Clear date** zeigt wieder die leere Auswahl.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**ViewModel:** `InspectionDate` hält den optionalen Formularwert. Ein separates Domain-Model ist für diesen Ausschnitt nicht nötig. `PropertyChanged` informiert das Binding, wenn der Wert gesetzt oder gelöscht wird.

{{code path="InspectionDateViewModel.cs" region="optional-date"}}

**View und DataContext:** Der Konstruktor erstellt das ViewModel; das XAML erhält es als `DataContext`. Der Handler setzt dieselbe Eigenschaft zurück. `x:DataType` stellt nur den Typ für das Compile-Time-Binding bereit.

{{code path="InspectionDateView.axaml.cs" region="wire-date"}}

**XAML:** Der Picker bindet `SelectedDate` ausdrücklich mit `Mode=TwoWay`. Die bestätigte Auswahl geht ins ViewModel. Ein neuer Wert aus dem ViewModel erscheint wieder im Picker.

{{code path="InspectionDateView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Gleicher Zeitpunkt ist nicht derselbe Kalendertag <!-- casebook:calendar-date-identity -->

Ein importiertes Prüfdatum **14.12.2026 00:00 +02:00** (A) und **13.12.2026 22:00 +00:00** (B) repräsentieren denselben UTC-Zeitpunkt. Deshalb liefert `A == B` in .NET wahr, während `A.EqualsExact(B)` falsch ist. Das bestehende ViewModel benutzt bereits `EqualsExact`, um beide Darstellungen unterscheiden zu können. Trotzdem behandelt Avalonia den Wertwechsel an anderen Stellen nach der Standardgleichheit. Der DatePicker aktualisiert seine sichtbaren Datumsteile bei einer `SelectedDate`-Änderungsmeldung.

Die folgenden sechs Schritte laufen am tatsächlichen gebundenen Beispiel in Linux Fluent Headless 12.2.1, nach dem ursprünglichen Zurücksetzen. Die gezählte Meldung ist `SelectedDateChanged`, der Tag stammt aus dem tatsächlichen TextBlock `PART_DayTextBlock`.

| Aktion | ViewModel | SelectedDate | Angezeigter Tag | Meldungen kumuliert |
| --- | --- | --- | --- | ---: |
| ViewModel = A | A | A | 14 | 1 |
| ViewModel = B | B | A | 14 | 1 |
| ViewModel = null | null | null | Platzhalter | 2 |
| ViewModel = B | B | B | 13 | 3 |
| Picker.SetCurrentValue mit A | B | A | 13 | 3 |
| Picker.SetCurrentValue mit A + 1 Tag | 15.12. +02:00 | 15.12. +02:00 | 15 | 4 |

Beim fünften Schritt ändert sich der auslesbare Zielwert tatsächlich, aber ohne Änderungsmeldung oder neue Anzeige. Das ist keine beabsichtigte Umrechnung durch den DatePicker. Es ist auch kein Nachweis, dass jeder Binding-Pfad gleich reagiert. Die Originaldateien `DatePicker.cs` und `EffectiveValue<T>` sind in 12.2.1 und 12.2.2 hierfür bytegleich; die zweite Version wurde hier nicht ausgeführt.

**Fachlicher Hinweis:** Wenn nur ein Kalendertag gespeichert werden soll, ist `DateOnly` im Fachmodell eine mögliche eindeutige Repräsentation. Definiere die Abbildung zum Picker bewusst und konsistent (einschließlich Zeitzonen-/Offsetpolitik). Prüfe Model, Zielwert und sichtbare Anzeige beim Laden und Bestätigen separat. Bewerte nicht allein das UTC-Gleichheitsergebnis oder ein Ereignis als Bestätigung des gewünschten Kalendertags. Die Null-Zwischenzuweisung hier ist eine Diagnose, keine pauschale Empfehlung: Sie erzeugt zusätzliche Ereignisse und einen vorübergehend leeren Zustand.

[Prüfcode im vorhandenen Headless-Projekt](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs), mit den Ausgaben „Date identity“. Keine native Eingabe, allgemeine DST-/Zeitzonenregel, Persistenz oder Laufzeitprüfung unter 12.2.2.

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test prüft den leeren Start, das Setzen vom ViewModel, die Auswahl eines anderen Tages mit Bestätigung und das Zurücksetzen. Das belegt keine native Fensterausführung, alle Datumsformate oder Screenreader-Bedienung.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: DatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePicker.cs)
- [Avalonia 12.2.1: DatePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePickerPresenter.cs)

- [Avalonia 12.2.1: `EffectiveValue<T>`](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.2: `EffectiveValue<T>`](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.2: DatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DateTimePickers/DatePicker.cs)
- [.NET 10.0.15: DateTimeOffset.Equals und EqualsExact](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.Private.CoreLib/src/System/DateTimeOffset.cs)
