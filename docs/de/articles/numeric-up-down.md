# NumericUpDown: Dezimalzahl eingeben oder in Schritten ändern

Für eine genaue Zahl mit sichtbaren Schaltflächen zum Erhöhen und Verringern eignet sich `NumericUpDown`. Die Schrittweite bestimmt, wie weit eine Schaltfläche springt. Sie verbietet keine Werte dazwischen.

## Eigenschaften <!-- casebook:type-and-api -->

Avalonia 12.2.1: `Value` ist ein `decimal?`. Ein leeres Feld kann also `null` liefern, während 0 eine Zahl ist. `Increment` gilt für den Spinner. `Minimum` und `Maximum` beschreiben den erlaubten Eingabebereich. Mit `ClipValueToMinMax="True"` wird eine lesbare Texteingabe jenseits der Grenze auf den nächsten Randwert begrenzt. Ohne Clipping übernimmt das Control eine solche Eingabe nicht als neuen Wert. Das ersetzt keine fachliche Prüfung, wenn etwa Werte aus einer Datei oder einem Dienst stammen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und wechsle zum Reiter **NumericUpDown**. Das Feld beginnt bei `2,00`. Ersetze den Inhalt durch `2,25` und drücke Enter. Mit der oberen Spinner-Schaltfläche geht es von dort auf `2,75`, nicht auf `2,50`. Bei Eingabe von `6,00` begrenzt das Beispiel den Wert auf `5,00`. Ein gelöschtes Feld bedeutet nicht Null als Zahl, sondern keine Eingabe.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**ViewModel:** Es hält nur die optionale Vorschauzahl. Das Beispiel braucht kein separates Model und speichert nichts.

{{code path="NumericDoseViewModel.cs"}}

**View-Code:** Hier erhält die View das ViewModel als `DataContext`. Das Beispiel setzt ein festes Zahlenformat für Deutsch, damit der Dezimaltrenner auf allen Testrechnern gleich ist. Eine Anwendung kann stattdessen die Benutzereinstellung übernehmen.

{{code path="NumericDoseView.axaml.cs"}}

**XAML:** `Value` bindet in beide Richtungen. `FormatString="F2"` zeigt zwei Nachkommastellen; der Dezimaltrenner folgt dem gesetzten `NumberFormat`. Der `DataContext` kommt aus dem View-Code, nicht aus `x:DataType`.

{{code path="NumericDoseView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe prüft Eingabe zwischen zwei Spinner-Schritten, Klick auf den Spinner, die beiden Einstellungen für Clipping, das Leeren und Änderungen aus dem ViewModel. Native Darstellung, Tastaturnavigation, Touch und Screenreader sind nicht Gegenstand der Probe. Eigenes MIT-Beispiel, keine neuen Pakete oder Assets.

## Quelle <!-- casebook:sources -->

[Avalonia 12.2.1: NumericUpDown.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)
