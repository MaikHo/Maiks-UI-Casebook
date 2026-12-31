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

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test prüft den leeren Start, das Setzen vom ViewModel, die Auswahl eines anderen Tages mit Bestätigung und das Zurücksetzen. Das belegt keine native Fensterausführung, alle Datumsformate oder Screenreader-Bedienung.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: DatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePicker.cs)
- [Avalonia 12.2.1: DatePickerPresenter.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DateTimePickers/DatePickerPresenter.cs)
