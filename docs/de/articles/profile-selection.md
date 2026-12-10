# ComboBox: Ein Profil auswählen und seine Details anzeigen

Du zeigst zwei Ausgabeprofile an. Intern braucht jedes Profil eine ID und eine Beschreibung, in der Liste genügt sein Name. Die ComboBox soll trotzdem das ganze Objekt an das ViewModel übergeben.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Öffne im Beispielprogramm den Reiter **Output Profile**. Am Anfang steht im Feld „Choose a profile“ und darunter „No output profile selected.“ Wähle **Print**. Im Feld steht nun „Print“, darunter erscheint „print: Full-resolution output for printing.“ Das Beispiel druckt nichts.

## Wo der Zustand liegt <!-- casebook:state -->

`Profiles` enthält die verfügbaren Objekte. `SelectedProfile` speichert das ausgewählte Objekt oder `null`. `Detail` leitet den Anzeigetext daraus ab. Deshalb meldet der Setter Änderungen sowohl für `SelectedProfile` als auch für `Detail`.

Die ComboBox zeigt geschlossen nur die aktuelle Auswahl oder den Platzhalter. Sollen die Optionen ständig sichtbar bleiben, nimm das [ListBox-Beispiel](https://maikho.github.io/Maiks-UI-Casebook/de/controls/listbox/#items-and-selection). Beide Beispiele binden die Liste über `ItemsSource` und das ausgewählte Objekt über `SelectedItem`. Nur die Darstellung der Auswahl ist hier anders; Mehrfachauswahl ist in keinem der beiden Beispiele umgesetzt.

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

## Wenn Auswahl oder Detailtext nicht erscheinen <!-- casebook:binding-checks -->

| Was du siehst | Wo du zuerst nachsiehst |
| --- | --- |
| Die Liste ist leer. | Prüfe in `ProfileSelectionView.axaml.cs`, ob die angezeigte View eine Instanz des ViewModels als `DataContext` erhält. Prüfe danach `Profiles` im ViewModel und `ItemsSource` im XAML. `x:DataType` hilft dem Compiler beim Prüfen des Pfads; es setzt den `DataContext` nicht. |
| Die Liste hat Einträge, aber ihre Namen fehlen. | Im `DataTemplate` ist der jeweilige Eintrag ein `OutputProfile`. Binde dort `Name` aus diesem Modell, nicht `Detail` aus dem ViewModel. |
| Die ComboBox zeigt „Print“, aber im ViewModel kommt keine passende Auswahl an. | Prüfe im XAML die TwoWay-Bindung von `SelectedItem` und setze einen Haltepunkt im Setter von `SelectedProfile`. Der Setter erwartet ein `OutputProfile` aus der Liste oder `null`, keinen Namen und keine ID. |
| `SelectedProfile` ändert sich, aber der Detailtext bleibt stehen. | Prüfe im Setter die separate `PropertyChanged`-Meldung für `Detail`. Der Textblock bindet `Detail`; eine Meldung nur für `SelectedProfile` reicht hier nicht. |

Leere die Auswahl im ViewModel testweise mit `SelectedProfile = null`. In diesem Beispiel sollten wieder der Platzhalter und „No output profile selected.“ erscheinen. Prüfe Liste, Auswahlobjekt und Detailtext getrennt.

## Herkunft und Prüfnachweis <!-- casebook:verification -->

Eigener MIT-Beispielcode, keine übernommenen Assets, keine neuen Pakete. Avalonia 12.2.1 und .NET 10. Das Headless-Testprogramm prüft Start ohne Auswahl, Auswahl aus der geöffneten Liste per Tastatur, sichtbaren Profilnamen und Detailtext sowie das Leeren aus dem ViewModel. Ein natives Fenster und Screenreader wurden nicht geprüft.

## Quellen <!-- casebook:sources -->

- [ComboBox-Quellcode mit Tastatursteuerung und Darstellung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ComboBox.cs)
- [Avalonia Docs: ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox)
- [Avalonia Docs: Compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)
