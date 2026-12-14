# TableView: Datenzeilen und Spalten verbinden

Wenn eine Liste mehrere feste Felder pro Zeile zeigen soll, ist `TableView` eine schreibgeschützte Tabelle mit Zeilenauswahl. Für eine einzige Beschriftung je Eintrag reicht meistens eine [ListBox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/listbox/#items-and-selection).

## Eigenschaften <!-- casebook:type-and-api -->

`ItemsSource` liefert die vollständigen Zeilenobjekte. `TableViewColumn.Binding` nimmt genau den Wert für eine Spalte; mit `CellTemplate` legst du fest, wie eine Zelle aufgebaut ist. Das geerbte `DisplayMemberBinding` und `ItemTemplate` gelten hier laut Avalonia-Quellcode nicht für die Zellen. Auswahl einer Zeile ist keine Bearbeitung ihrer Werte.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **TableView**. Zwei Routen erscheinen mit den jeweiligen Statuswerten. Wählst du die zweite Zeile, steht darunter `South`.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**Model:** `ShippingRow` ist eine Zeile mit Routennamen und Status.

{{code path="ShippingRow.cs"}}

**ViewModel:** Es erzeugt beide Zeilen und hält die Auswahl als `ShippingRow`, nicht als Text oder Zeilennummer.

{{code path="ShippingTableViewModel.cs"}}

**View-Code:** Der Konstruktor setzt das ViewModel als `DataContext`. `x:DataType` im XAML prüft die Bindungen, erzeugt aber kein ViewModel.

{{code path="ShippingTableView.axaml.cs"}}

**XAML:** Die erste Spalte bindet `Label` direkt. Die zweite rendert `Stage` über ein `CellTemplate`. `SelectedItem` übergibt das Zeilenobjekt an das ViewModel.

{{code path="ShippingTableView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe prüft beide Zeilen, die gebundenen Zellwerte und die Auswahl des typisierten Objekts. Keine Aussage zu nativer Bedienung, Touch, Screenreadern, Sortierung oder Inline-Bearbeitung. Eigenes MIT-Beispiel, keine neuen Pakete.

## Quelle <!-- casebook:sources -->

[Avalonia 12.2.1: TableView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TableView.cs)
