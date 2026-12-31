# CalendarDatePicker: Eingabetext und bestätigtes Kalenderdatum

Ein Wartungsformular benötigt häufig ein optionales Kalenderdatum: Der Anwender kann es eintippen oder im aufgeklappten Kalender auswählen. Anders als beim [DatePicker](https://maikho.github.io/Maiks-UI-Casebook/de/controls/date-picker/) mit einem nullfähigen `DateTimeOffset` hat CalendarDatePicker die Eigenschaft `SelectedDate` vom Typ `DateTime?`. Mit [Calendar](https://maikho.github.io/Maiks-UI-Casebook/de/controls/calendar/) lässt sich hingegen auch ein Datumsbereich auswählen.

## Eigenschaften und Ereignisse <!-- casebook:type-and-api -->

| API | Bedeutung |
| --- | --- |
| `SelectedDate` | Bestätigtes optionales Datum; der Standard-Binding-Modus ist TwoWay. |
| `Text` | Bearbeitbarer Eingabetext, kein zweiter maßgeblicher Fachwert. |
| `SelectedDateFormat`, `CustomDateFormatString` | Anzeige- und Eingabeformat; die aktuelle Kultur und der Kalender bleiben relevant. |
| `DisplayDate`, `IsDropDownOpen` | Angezeigter Monat und Zustand des Popups, nicht die Auswahl. |
| `DateValidationError` | Abgewiesene Eingabe oder Auswahl; `ThrowException=false` macht ein ungültiges Datum nicht gültig. |
| `SelectedDateChanged` | Änderung der Auswahl, nicht jeder Tastendruck oder jede Bestätigung. |

Das benutzerdefinierte Format im Beispiel lautet `yyyy-MM-dd`. Es ist weder eine UTC-Konvertierung noch eine Garantie für gregorianische Datumsinterpretation in jeder Kultur.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **CalendarDatePicker**. Gib `2027-06-16` ein und drücke Enter. Das Feld stellt das bestätigte Datum dar. Ersetze den Text durch `2027-02-30` und bestätige: Der letzte Versuch wird verworfen, das vorherige Datum bleibt ausgewählt und eine Meldung erklärt den Fehler. Mit **Clear date** werden bestätigtes Datum und sichtbarer Eingabetext gelöscht.

## So hängen die Dateien zusammen <!-- casebook:example -->

**ViewModel:** Das optionale Datum entsteht zunächst als null. Es ist der einzige gespeicherte Anwendungswert dieses Beispiels. Ein künstliches separates Model ist nicht nötig.

{{code path="CalendarInputViewModel.cs" region="date-value"}}

**View:** Der Konstruktor übergibt die tatsächliche ViewModel-Instanz als DataContext. Die Meldung beschreibt den letzten abgewiesenen Versuch und verschwindet bei einer tatsächlichen Datumsänderung oder beim Löschen; die erneute Bestätigung desselben Datums muss kein Änderungsereignis auslösen. Die Löschaktion entfernt zusätzlich den Eingabetext über öffentliche Eigenschaften, auch wenn bereits kein Datum ausgewählt ist.

{{code path="CalendarInputView.axaml.cs" region="connect-date"}}

**XAML:** Das TwoWay-Binding verbindet das bestätigte Datum, nicht jeden Tastendruck. Das Fehlerereignis wird als kleine Statusmeldung der View dargestellt. Program.cs erzeugt diese View im Reiter CalendarDatePicker.

{{code path="CalendarInputView.axaml"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Geprüftes Verhalten <!-- casebook:verification -->

Der Linux-Headless-Test mit Fluent verwendet echte simulierte Texteingabe und Enter mit den vorhandenen festgeschriebenen Avalonia-12.2.1-Paketen.

| Zustand oder Aktion | Beobachtetes Ergebnis |
| --- | --- |
| Start | ViewModel und ausgewähltes Datum sind null. |
| ViewModel setzt 14. Juni | Anzeige 2027-06-14. |
| 16. Juni tippen, vor Enter | Neuer Eingabetext, ViewModel bleibt beim 14. Juni. |
| Enter | Der 16. Juni erreicht das ViewModel. |
| Unmöglichen 30. Februar bestätigen | Fehlermeldung; 16. Juni bleibt ausgewählt, Anzeige wird zurückgesetzt. |
| Anderen gültigen 17. Juni bestätigen | ViewModel ändert sich; vorherige Meldung verschwindet. |
| Löschen | Auswahl und Meldung gelöscht. |
| Ungültiges Datum ohne Auswahl | ViewModel bleibt null, aber im geprüften Ablauf zeigt das innere Textfeld noch den ungültigen Text. |
| Erneut löschen | Ungültiger Text und Meldung gelöscht, obwohl das ViewModel bereits null war. |

Ein vorhandenes bestätigtes Datum beweist daher nicht, dass die letzte Texteingabe bestätigt wurde. Beim produktiven Speichern muss festgelegt werden, wie ausstehende Eingaben und abgewiesene Versuche behandelt werden; dieses Beispiel speichert oder reserviert bewusst nichts. Headless-Prüfungen belegen weder native Popups noch alle Kulturen, Screenreader oder Datumsbereichsgrenzen.

### Theme- und Versionsgrenze

Das Implementierungsverzeichnis von CalendarDatePicker ist zwischen den gepinnten Tags 12.2.1 und 12.2.2 unverändert. Im **Fluent2**-Template 12.2.2 wird die Padding-Ressource auf 4,5,4,6 geändert und MinHeight der inneren TextBox auf 0 gesetzt. Das ist ein Quellvergleich, keine Fluent2-Layoutmessung; das Beispiel verwendet weiterhin **Fluent** 12.2.1. Keine Originaldateien übernehmen: Einige tragen MS-PL-Header, obwohl das Paket MIT deklariert. Der eigene Beispielquelltext enthält kein zusätzliches Paket oder Asset.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: CalendarDatePicker.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CalendarDatePicker/CalendarDatePicker.cs)
- [Avalonia 12.2.1: Properties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CalendarDatePicker/CalendarDatePicker.Properties.cs)
- [Avalonia 12.2.1: Validierungsereignis](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CalendarDatePicker/CalendarDatePickerDateValidationErrorEventArgs.cs)
- [Avalonia 12.2.1: Fluent2-Template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent2/Controls/CalendarDatePicker.axaml) · [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent2/Controls/CalendarDatePicker.axaml)
- [Avalonia 12.2.1: Lizenzhinweise](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/NOTICE.md)
