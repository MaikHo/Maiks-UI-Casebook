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

## Was der Test abdeckt <!-- casebook:verification -->

Der Headless-Test klickt die Schaltfläche der echten View und prüft Modus, Wert und lesbaren Statustext beim Start, beim Zwischenstand und beim Abschluss. Er misst keine Animation und prüft weder ein natives Fenster noch einen Screenreader. Originales MIT-Beispiel, keine neuen Abhängigkeiten oder Assets.

## Quellen <!-- casebook:sources -->

- [ProgressBar.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ProgressBar.cs)
- [RangeBase.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/RangeBase.cs)
