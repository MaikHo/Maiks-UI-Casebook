# ComboBox: Ein Profil auswählen und seine Details anzeigen

Du zeigst zwei Ausgabeprofile an. Intern braucht jedes Profil eine ID und eine Beschreibung, in der Liste genügt sein Name. Die ComboBox soll trotzdem das ganze Objekt an das ViewModel übergeben.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Öffne im Beispielprogramm den Reiter **Output Profile**. Am Anfang steht im Feld „Choose a profile“ und darunter „No output profile selected.“ Wähle **Print**. Im Feld steht nun „Print“, darunter erscheint „print: Full-resolution output for printing.“ Das Beispiel druckt nichts.

## Wo der Zustand liegt <!-- casebook:state -->

`Profiles` enthält die verfügbaren Objekte. `SelectedProfile` speichert das ausgewählte Objekt oder `null`. `Detail` leitet den Anzeigetext daraus ab. Deshalb meldet der Setter Änderungen sowohl für `SelectedProfile` als auch für `Detail`.

## Beispiel: Modell, ViewModel und View anbinden <!-- casebook:example -->

**Modell (`OutputProfile.cs`):** Die ID ist für die Anwendung gedacht, der Name für die Auswahl und die Beschreibung für die Detailanzeige.

{{code path="OutputProfile.cs"}}

**ViewModel (`ProfileSelectionViewModel.cs`):** Es legt die Beispieldaten an und hält die Auswahl.

{{code path="ProfileSelectionViewModel.cs"}}

**View (`ProfileSelectionView.axaml.cs`):** Der Konstruktor erstellt das ViewModel und weist es als `DataContext` zu. `x:DataType` im XAML erstellt kein Objekt.

{{code path="ProfileSelectionView.axaml.cs"}}

**XAML (`ProfileSelectionView.axaml`):** `ItemsSource` liefert die Profile, `SelectedItem` bindet das ganze ausgewählte Profil per TwoWay an das ViewModel. In der äußeren View gehört `Detail` zum ViewModel; innerhalb des `DataTemplate` gehört `Name` zum einzelnen `OutputProfile`. Wer nur den Namen bindet, verliert den direkten Zugriff auf die übrigen Profildaten.

{{code path="ProfileSelectionView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Herkunft und Prüfnachweis <!-- casebook:verification -->

Eigener MIT-Beispielcode, keine übernommenen Assets, keine neuen Pakete. Avalonia 12.2.1 und .NET 10. Das Headless-Testprogramm prüft Start ohne Auswahl, Auswahl aus der geöffneten Liste per Tastatur, sichtbaren Profilnamen und Detailtext sowie das Leeren aus dem ViewModel. Ein natives Fenster und Screenreader wurden nicht geprüft.

## Quellen <!-- casebook:sources -->

- [ComboBox-Quellcode mit Tastatursteuerung und Darstellung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ComboBox.cs)
- [Avalonia Docs: ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox)
