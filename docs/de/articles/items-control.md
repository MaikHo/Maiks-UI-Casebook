# ItemsControl: Mehrere Datenobjekte ohne Auswahl anzeigen

Zeige zwei Statuskarten: **Build / Passed** und **Review / Pending**. Beim schmaleren Fenster können die Karten umbrechen. Sie sind nur zum Ansehen da. Eine **ListBox** ist die passende Wahl, wenn jemand einen Eintrag auswählen soll.

## Welche Eigenschaft wofür? <!-- casebook:type-and-api -->

`ItemsSource` liefert die Objekte. `ItemTemplate` beschreibt eine einzelne Karte. `ItemsPanel` ordnet die fertigen Karten an. In diesem Beispiel stellt ein `WrapPanel` sie nebeneinander und bricht bei Platzmangel in die nächste Zeile um.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ItemsControl**. Du siehst zwei Karten mit unterschiedlichen Titeln und Details. Es gibt keinen Auswahlzustand im ViewModel.

## Welche Datei übernimmt was? <!-- casebook:example -->

`NoticeListViewModel.cs` enthält die Sammlung und die beiden Beispielobjekte. Jedes Objekt trägt einen Titel und ein Detail.

{{code path="NoticeListViewModel.cs" region="notice-data"}}

`NoticeListView.axaml.cs` setzt den `DataContext` der View. Ohne diesen Schritt hätte die Bindung an `Notices` in diesem Beispiel keine Quelle.

{{code path="NoticeListView.axaml.cs" region="view-context"}}

`NoticeListView.axaml` bindet die Sammlung am Control. **Innerhalb** des `DataTemplate` ist der Kontext nicht mehr das ViewModel der gesamten View, sondern jeweils eine einzelne `Notice`. Deshalb lauten die Bindungen dort `Title` und `Detail`.

{{code path="NoticeListView.axaml" region="items-template"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung liest die vier gerenderten Texte im visuellen Baum. Wenn das Template testweise für beide Titel denselben festen Text verwendet, muss der Vergleich fehlschlagen. Daraus folgen keine Aussagen zu nativer Darstellung, Bedienung mit Screenreader, Umbruchbreite oder Virtualisierung.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/) · [ListBox mit Auswahllogik](https://maikho.github.io/Maiks-UI-Casebook/de/controls/listbox/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [ItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs) · [SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs).
