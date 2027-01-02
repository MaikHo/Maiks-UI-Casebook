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

## SelectedItem, SelectedValue und Anzeige getrennt betrachten <!-- casebook:selection-value-display -->

Beim Laden gespeicherter Einstellungen ist oft nur die Profil-ID bekannt. Das ist etwas anderes als das Anzeigen des Namens oder das Auswählen eines konkreten Modellobjekts. Im Beispiel oben wird weiterhin das ganze Objekt über `SelectedItem` gebunden. Die folgende **separate Headless-Diagnose** nutzt dasselbe `OutputProfile`-Modell, aber drei synthetische Objekte und `SelectedValueBinding = new Binding(nameof(OutputProfile.Id))`.

- `SelectedItem` ist das ausgewählte Objekt, `SelectedIndex` seine Position in der aktuellen Liste.
- `SelectedValueBinding` liest aus diesem Objekt den Schlüssel `Id`. `SelectedValue` ist der daraus abgeleitete Wert oder ein ausdrücklich angeforderter Schlüssel. Ohne diese Bindung ist der ausgewählte Wert das Objekt selbst.
- `ItemTemplate` gestaltet die Einträge. `SelectionBoxItemTemplate` gestaltet separat das geschlossene, nicht editierbare Feld und fällt ohne eigene Vorlage auf die effektive Item-Vorlage zurück. `SelectionBoxItem` ist Darstellungsinhalt, nicht die fachliche Auswahl; bei einem `ContentControl` wird dessen Inhalt verwendet, bei einem direkten Control ohne Vorlage kann Avalonia ein Rectangle mit VisualBrush erzeugen.

| Ausgeführte Aktion (Avalonia 12.2.1) | Tatsächlicher Zustand in der Diagnose |
| --- | --- |
| `SelectedValue = "shared"` bei zwei Objekten mit derselben ID | Erstes Objekt, Index 0; im geschlossenen Feld „ID: shared“. |
| `SelectedIndex = 1` | Zweites Objekt, aber weiterhin Wert „shared“. |
| Den bereits gleichen Wert „shared“ erneut zuweisen | Zweites Objekt bleibt ausgewählt; keine neue Wertänderung. |
| `SelectedValue = "unique"` | Drittes Objekt, Index 2. |
| `SelectedValue = "missing"` | Index -1, `SelectedItem` und `SelectionBoxItem` null; der angeforderte Wert bleibt „missing“. |
| Wieder „shared“ setzen, dann `SelectionBoxItemTemplate = null` | Erstes Objekt; geschlossene Anzeige „First profile“ aus der Item-Vorlage. |
| `SelectedValue = null` | Index -1, Objekt, Wert und Darstellungsinhalt null. |

**Diagnose:** Ein nichtleerer Wert beweist keine vorhandene Auswahl, und zwei Zeilen mit gleicher ID sind nicht eindeutig. Verwende für dauerhaft gespeicherte IDs eindeutige Schlüssel und prüfe nach dem Laden das tatsächlich ausgewählte Objekt (oder Index), bevor du eine Aktion ausführst. Wenn nur der geschlossene Text falsch ist, prüfe zuerst die beiden Vorlagen, nicht die Datenquelle. Eine programmgesteuerte `FuncDataTemplate` muss auch null akzeptieren; die Diagnose erreichte den Template-Callback bereits beim Öffnen ohne Auswahl. Das ist kein Grund, dem Modell ein künstliches Platzhalterobjekt hinzuzufügen.

[Ausführbarer Prüfcode im bestehenden Headless-Projekt](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) (Ausgabe „ComboBox value key, duplicate/missing match and selection-box presentation“). Die sieben Schritte wurden tatsächlich mit Avalonia 12.2.1 und dem Fluent-Theme unter Linux Headless geprüft. Keine Aussage zu späteren Framework-Versionen, nativer Eingabe, editierbarem ComboBox-Text oder Screenreader-Ausgabe.

## Gespeicherte Profil-ID wiederherstellen <!-- casebook:restore-profile-id -->

Wenn beim Start aus Einstellungen nur die ID bekannt ist, erzeuge nicht nochmals ein Profilobjekt. `RestoreProfile(savedId)` sucht im festen, eindeutigen Profilbestand nach dem exakt passenden Schlüssel (`StringComparison.Ordinal`) und weist die dort vorhandene Instanz an `SelectedProfile` zu. Bei unbekannter oder leerer ID setzt die Suche die Auswahl auf `null`; es wird weder ein Ersatzobjekt erzeugt noch stillschweigend das erste Profil gewählt. Für eine dynamische Datenquelle muss die Anwendung eindeutige IDs und den passenden Ladezeitpunkt selbst sicherstellen.

Im Reiter **Output Profile** ist das Feld **Saved ID** nur ein künstlicher Einstellungswert. Die View leitet beim Klick auf **Restore ID** den Text an das ViewModel weiter; dadurch bleiben Dateizugriff und Settings-Format aus dem Beispiel heraus. Der vorhandene TwoWay-Pfad über `SelectedItem` zeigt das aufgelöste Modellobjekt und `Detail` an. Das Ergebnis ist unmittelbar überprüfbar:

| ID im Eingabefeld, danach Restore ID | Auswahlindex und Detailanzeige | Kumulierte Änderungen von SelectedProfile |
| --- | --- | --- |
| print | 1, print: Full-resolution output for printing. | 1 |
| print (erneut) | 1, unverändert | 1 |
| missing | -1, No output profile selected. | 2 |
| preview | 0, preview: Quick preview at reduced resolution. | 3 |
| Preview | -1, No output profile selected. | 4 |
| print | 1, print: Full-resolution output for printing. | 5 |
| leer | -1, No output profile selected. | 6 |

Der [ausführbare Headless-Test](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) klickt tatsächlich den Button und prüft Listenreferenz, Index, Detailtext und getrennte Änderungsereignisse. Die Anzeige des Namens kommt weiterhin aus dem ItemTemplate. Die ursprünglichen Dateien ComboBox und SelectingItemsControl der Tags 12.2.1 und 12.2.2 sind bytegleich; ausgeführt wurde nur das gesperrte Paket 12.2.1 unter Linux mit Fluent Headless. Keine tatsächliche Settings-Persistenz, dynamische Liste, Native-/12.2.2-Laufzeit- oder Screenreader-Prüfung.

## Herkunft und Prüfnachweis <!-- casebook:verification -->

Eigener MIT-Beispielcode, keine übernommenen Assets, keine neuen Pakete. Avalonia 12.2.1 und .NET 10. Das Headless-Testprogramm prüft Start ohne Auswahl, Auswahl aus der geöffneten Liste per Tastatur, sichtbaren Profilnamen und Detailtext sowie das Leeren aus dem ViewModel. Ein natives Fenster und Screenreader wurden nicht geprüft.

## Quellen <!-- casebook:sources -->

- [ComboBox-Quellcode mit Tastatursteuerung und Darstellung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ComboBox.cs)
- [Avalonia Docs: ComboBox](https://docs.avaloniaui.net/controls/input/selectors/combobox)
- [Avalonia Docs: Compiled bindings](https://docs.avaloniaui.net/docs/data-binding/compiled-bindings)

- [SelectingItemsControl: Wertprojektion, erster Treffer und Selektionswechsel](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Originaltests für SelectedValue](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/tests/Avalonia.Controls.UnitTests/Primitives/SelectingItemsControlTests_SelectedValue.cs)
- [Originaltests der ComboBox-Darstellung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/tests/Avalonia.Controls.UnitTests/ComboBoxTests.cs)

- [ComboBox 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ComboBox.cs)
- [SelectingItemsControl 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
