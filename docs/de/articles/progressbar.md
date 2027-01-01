# ProgressBar: Fortschritt mit und ohne bekannte Gesamtmenge

Die ProgressBar zeigt einen Stand an. Anders als beim Slider verändert die Person den Wert nicht durch Ziehen oder Tastendruck.

## Typ und Eigenschaften <!-- casebook:type-and-api -->

In Avalonia 12.2.1 erbt `ProgressBar` von `RangeBase`. Mit `Minimum` und `Maximum` legst du den Bereich fest; `Value` ist der aktuelle Wert in derselben Einheit wie die Grenzen. Im Beispiel bedeutet `Value=1` bei 0 bis 4 genau ein erledigtes Element, nicht ein Prozent.

Ist die Gesamtmenge unbekannt, setze `IsIndeterminate`. Das bedeutet weder 0 % noch „noch zwei Minuten“. Sobald die Gesamtmenge feststeht, schalte in den bestimmten Modus und zeige den tatsächlich erreichten Wert. `ShowProgressText` schaltet die eingebaute Beschriftung ein; das Standardformat für bestimmten Fortschritt ist Prozent. Die separate Statuszeile kann zusätzlich sagen, was gerade passiert.

## Ergebnis ausprobieren <!-- casebook:expected-result -->

Starte im Repository-Hauptverzeichnis `dotnet run --project examples/control-basics` und öffne **ProgressBar**. Zuerst wird nach Elementen gesucht: Die Gesamtmenge ist unbekannt. **Next demo step** zeigt nach dem ersten Klick ein bearbeitetes Element von vier und nach dem zweiten Klick den Abschluss. Die Schaltfläche treibt nur das Lehrbeispiel weiter. Es gibt keinen Timer und keinen Datei- oder Netzzugriff.

## Die drei Dateien in Lesereihenfolge <!-- casebook:example -->

**ViewModel:** Hier wird der Zustand erzeugt. `phase` steuert Modus, erledigte Anzahl und Statustext. Das ViewModel meldet Änderungen; ein separates Model ist für diese drei Demo-Zustände nicht nötig.

{{code path="ProgressViewModel.cs"}}

**View und Aufruf:** Die View erzeugt das ViewModel, setzt den `DataContext` und leitet den Klick an `Advance` weiter. In einer echten Anwendung aktualisiert stattdessen der Arbeitsablauf den Zustand; arbeite bei Hintergrundvorgängen mit dem UI-Thread-Vertrag.

{{code path="ProgressView.axaml.cs"}}

**XAML:** Die Anzeige liest Anzahl und Modus aus dem ViewModel. `Value` ist ausdrücklich `OneWay`. `x:DataType` hilft beim Prüfen der Bindings, erzeugt aber kein ViewModel. Die [Binding-Grundlagen](binding.md) erklären, wie das Steuerelement die Werte findet.

{{code path="ProgressView.axaml"}}

[Vollständiges Projekt und Startbefehl](../../../examples/control-basics/README.de.md)

## Praxisprobe: Ein voller Balken bestätigt keinen Arbeitsabschluss <!-- casebook:range-versus-work -->

Wenn sich eine ermittelte Gesamtmenge ändert, ist der fachliche Zähler weiterhin im ViewModel zu führen. Im bestehenden Beispiel bindet `Value` ausdrücklich OneWay. Die folgende Diagnose verändert nach dem zweiten Klick nur die Anzeigegrenzen des bereits aufgebauten Controls und den Modus, nicht den fachlichen Zustand. Der Status bleibt in allen sechs Fällen `Finished: 4 of 4 items.`; die künstlichen Grenzen simulieren widersprüchliche Eingangsdaten.

| Schritt | Model (erledigt) | Minimum / Maximum | Value | Percentage | IsIndeterminate |
| --- | ---: | --- | ---: | ---: | --- |
| Abschluss der Demo | 4 | 0 / 4 | 4 | 100 | false |
| Obergrenze verkleinert | 4 | 0 / 2 | 2 | 100 | false |
| Obergrenze vergrößert | 4 | 0 / 8 | 4 | 50 | false |
| Gleiche Grenzen | 4 | 8 / 8 | 8 | 100 | false |
| Unbekannte Gesamtmenge | 4 | 0 / 16 | 4 | 100 (alter Wert) | true |
| Wieder bestimmte Anzeige | 4 | 0 / 16 | 4 | 25 | false |

`RangeBase` begrenzt den wirksamen Wert bei geänderten Grenzen erneut. Deshalb kann der sichtbare Wert unter oder über dem fachlichen Zähler liegen; die ursprüngliche gebundene Zahl kann nach Erweiterung der Grenzen wieder sichtbar werden. `ProgressBar.UpdateIndicator` berechnet in der bestimmten Anzeige den Anteil als `(Value - Minimum) / (Maximum - Minimum)`, behandelt einen leeren Bereich als 100 % und aktualisiert im unbestimmten Zweig `Percentage` nicht. Der alte Wert ist also gerade dann keine verlässliche Fortschrittsmessung.

Für einen tatsächlichen Arbeitsablauf: Halte erledigte Anzahl, bekannte/noch unbekannte Gesamtmenge und Abschluss/Fehler explizit im ViewModel. Prüfe widersprüchliche Zahlen an der Zustandsquelle, verwende OneWay für die Anzeige und leite den Abschluss niemals aus `Value == Maximum` oder `Percentage == 100` ab. Auch der hier angezeigte Status ist nur der Zustand der Demo, kein Nachweis eines externen Arbeitsabschlusses.

Die [reproduzierbare Probe](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) läuft mit dem gepinnten Paket Avalonia 12.2.1, Fluent, Linux Headless. Der [Prüfauftrag #428](https://github.com/MaikHo/Maiks-UI-Casebook/issues/428) dokumentiert die zusätzlichen Nachweise. Sie misst die tatsächlichen Controlwerte nach Dispatcher und Layout, keine Pixel oder native Animation. Die beiden verlinkten Originaldateien sind mit [ProgressBar in 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ProgressBar.cs) und [RangeBase in 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/RangeBase.cs) bytegleich; das ist keine 12.2.2-Laufzeitprüfung.

## Was der Test abdeckt <!-- casebook:verification -->

Der Headless-Test klickt die Schaltfläche der echten View und prüft Modus, Wert und lesbaren Statustext beim Start, beim Zwischenstand und beim Abschluss. Er misst keine Animation und prüft weder ein natives Fenster noch einen Screenreader. Originales MIT-Beispiel, keine neuen Abhängigkeiten oder Assets.

## Quellen <!-- casebook:sources -->

- [ProgressBar.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ProgressBar.cs)
- [RangeBase.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/RangeBase.cs)
