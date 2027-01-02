# ItemsControl: Mehrere Datenobjekte ohne Auswahl anzeigen

Zeige zwei Statuskarten: **Build / Passed** und **Review / Pending**. Beim schmaleren Fenster können die Karten umbrechen. Die Karten selbst sind nur zum Ansehen da; ein separater Button aktualisiert die Review-Karte. Eine **ListBox** ist die passende Wahl, wenn jemand einen Eintrag auswählen soll.

## Welche Eigenschaft wofür? <!-- casebook:type-and-api -->

`ItemsSource` liefert die Objekte. `ItemTemplate` beschreibt eine einzelne Karte. `ItemsPanel` ordnet die fertigen Karten an. In diesem Beispiel stellt ein `WrapPanel` sie nebeneinander und bricht bei Platzmangel in die nächste Zeile um.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ItemsControl**. Du siehst zwei Karten mit unterschiedlichen Titeln und Details. Klicke **Approve review**: Nur Review wechselt auf Approved. Ein zweiter Klick ändert nichts. Es gibt keinen Auswahlzustand im ViewModel.

## Welche Datei übernimmt was? <!-- casebook:example -->

`NoticeListViewModel.cs` enthält die Sammlung und die beiden Beispielobjekte. Jedes unveränderliche Record-Objekt trägt einen Titel und ein Detail. Die private ObservableCollection besitzt die Karten; die View bindet an die schreibgeschützte ReadOnlyObservableCollection. Der im Konstruktor erstellte Command ersetzt nur den Record an der festen Review-Position.

{{code path="NoticeListViewModel.cs" region="notice-data"}}

`NoticeListView.axaml.cs` setzt den `DataContext` der View. Ohne diesen Schritt hätte die Bindung an `Notices` in diesem Beispiel keine Quelle.

{{code path="NoticeListView.axaml.cs" region="view-context"}}

`NoticeListView.axaml` bindet die Sammlung am Control. **Innerhalb** des `DataTemplate` ist der Kontext nicht mehr das ViewModel der gesamten View, sondern jeweils eine einzelne `Notice`. Deshalb lauten die Bindungen dort `Title` und `Detail`. Der Button liegt außerhalb des ItemsControl und bindet an den Command des ViewModels.

{{code path="NoticeListView.axaml" region="items-template"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Praxis: Eine Datenänderung ist noch keine Kartenaktualisierung <!-- casebook:notice-replacement -->

Ein Array ist für eine feste Anzeige geeignet. Soll sich eine Karte nach einer Aktion ändern, muss die Ansicht auch davon erfahren. Im ursprünglichen Beispiel wurde bei bereits sichtbaren Karten `Notices[1] = new Notice("Review", "Approved")` getestet. Der Modellwert war Approved, das gerenderte TextBlock-Detail blieb Pending. Der Array-Schreibzugriff sendete keine CollectionChanged-Benachrichtigung.

Die korrigierte Variante verwendet eine private `ObservableCollection<Notice>` und veröffentlicht eine `ReadOnlyObservableCollection<Notice>`, die ihre Benachrichtigungen weitergibt. Der Button ruft ApproveReview auf, die Aktion erzeugt mit `with` einen neuen unveränderlichen Record. Der Austausch löst genau ein CollectionChanged-Ereignis mit Action Replace, altem und neuem Objekt sowie Index 1 aus. Die Vorlage zeigt den neuen Record, ohne die Sammlung auszutauschen oder eine Auswahl zu benötigen.

| Zustand | Modell-Detail | Sichtbarer Review-Text | Replace-Ereignisse |
| --- | --- | --- | --- |
| Ursprüngliches Array, nach Ersetzung | Approved | Pending | keine |
| Korrigierter Start | Pending | Pending | 0 |
| Erster Button-Klick | Approved | Approved | 1 |
| Wiederholter Button-Klick | Approved | Approved | 1 |

Das Build-Objekt blieb identisch, das frühere Review-Objekt blieb Pending. Die Liste enthält weiterhin zwei Einträge. Wichtig: CollectionChanged beschreibt Änderungen in der Sammlung, nicht beliebige Änderungen innerhalb eines veränderlichen Elements. Bei veränderlichen Elementen braucht das betroffene Binding eine passende PropertyChanged-Meldung; alternativ kann wie hier der unveränderliche Record ersetzt werden. Die schreibgeschützte Sammlung allein macht ihre Elemente nicht unveränderlich.

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung liest die vier gerenderten Texte im visuellen Baum. Wenn das Template testweise für beide Titel denselben festen Text verwendet, muss der Vergleich fehlschlagen. Der rote Basistest am vorherigen Modell und der korrigierte Linux-Fluent-Headless-12.2.1-Lauf prüfen außerdem den tatsächlichen Button, Command-Binding, Record-Identität, Replace-Argumente, sichtbare Texte und die wirkungslose Wiederholung. Die drei Avalonia-Originaldateien unten sind zwischen 12.2.1 und 12.2.2 bytegleich. Die Prüfung umfasst keine native Darstellung, Screenreader, Umbruchbreite, Virtualisierung, wechselnde Listenreihenfolge, Hintergrundthread-Mutationen oder 12.2.2-Laufzeit.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/) · [ListBox mit Auswahllogik](https://maikho.github.io/Maiks-UI-Casebook/de/controls/listbox/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [ItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs) · [SelectingItemsControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs).

- [Avalonia 12.2.1: ItemsSourceView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsSourceView.cs)
- [Avalonia 12.2.1: ItemCollection.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemCollection.cs)
- [Avalonia 12.2.2: ItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ItemsControl.cs)
- [Avalonia 12.2.2: ItemsSourceView.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ItemsSourceView.cs)
- [Avalonia 12.2.2: ItemCollection.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ItemCollection.cs)
- [.NET 10.0.15: ObservableCollection.cs](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.ObjectModel/src/System/Collections/ObjectModel/ObservableCollection.cs)
- [.NET 10.0.15: ReadOnlyObservableCollection.cs](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.ObjectModel/src/System/Collections/ObjectModel/ReadOnlyObservableCollection.cs)
