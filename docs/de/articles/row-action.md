# Zeilenaktion: Den geklickten Datensatz an den Command übergeben

Beide Einträge heißen `Review`. Auswahl und Aktion sind trotzdem verschieden: Die Auswahl markiert eine Zeile, der Button soll immer den Datensatz **seiner** Zeile weitergeben.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Row Action**. Wähle die erste Zeile, klicke dann auf **Preview** in der zweiten. Unter der Liste erscheint `B-02`, nicht `A-01`. Die Aktion zeigt nur eine ID an; sie speichert und löscht nichts.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**Model:** `ReviewRow` trägt eine eigene ID und einen Titel. Der Titel darf doppelt vorkommen.

{{code path="ReviewRow.cs"}}

**ViewModel:** Es hält die Liste und einen Command für alle Zeilen. Der Command erwartet ein `ReviewRow`-Objekt und schreibt dessen ID in die Vorschau.

{{code path="RowActionViewModel.cs"}}

**View-Code:** Der Konstruktor setzt das ViewModel als `DataContext` der View.

{{code path="RowActionView.axaml.cs"}}

**XAML:** Im `DataTemplate` ist der lokale `DataContext` ein `ReviewRow`. Die Bindung für `Command` geht zum `ListBox`-Vorfahren und liest aus dessen ViewModel. `CommandParameter="{Binding .}"` reicht dagegen das aktuelle Zeilenobjekt weiter, nicht `SelectedItem`. `x:DataType` beschreibt den für die Bindungsprüfung erwarteten Typ.

{{code path="RowActionView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis und Grenzen <!-- casebook:verification -->

Headless: Erste Zeile auswählen, Command und Parameter des zweiten Buttons prüfen, dann tatsächlich auf den Button klicken. Die Gegenprobe mit einem an die Auswahl gebundenen Parameter muss schon vor dem Klick scheitern, auch wenn ein Klick die Auswahl ändern würde. Keine native Bedienung, Touch- oder Screenreader-Prüfung.

[Listenauswahl nach ID](https://maikho.github.io/Maiks-UI-Casebook/de/examples/stable-selection/) · [Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

[Avalonia: Befehle in ListBox-Zeilen](https://docs.avaloniaui.net/docs/how-to/listbox-how-to#commands-on-listbox-items) · [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
