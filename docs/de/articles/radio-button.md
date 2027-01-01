# RadioButton: Eine Auswahl pro Gruppe

Nutze RadioButtons für wenige sichtbare Alternativen, von denen höchstens eine gewählt wird. Für mehrere unabhängige Häkchen passt eine [CheckBox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/checkbox/) besser.

## Was gehört zur Gruppe? <!-- casebook:type-and-api -->

Ein nichtleerer `GroupName` gilt in Avalonia 12.2.1 innerhalb derselben Presentation Source, etwa in einem Fenster. Zwei verschiedene Container trennen diese Gruppe also nicht. Ohne Namen vergleicht Avalonia dagegen logische Geschwister unter demselben Elternobjekt. Eine neue Gruppe darf ohne Auswahl beginnen. Der erneute Klick auf eine ausgewählte Option wählt sie nicht ab.

Wie die Auswahl zum ViewModel und zurück zum Control gelangt, zeigt der Grundlagenartikel [Binding: DataContext und TwoWay](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/).

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **RadioButton**. Wähle **Detailed** rechts: **Compact** links wird abgewählt. Klicke **Detailed** erneut: Die Wahl bleibt. **Export preview** ändert sie nicht. Die beiden A/B-Zeilen arbeiten auch ohne Gruppennamen unabhängig voneinander.

## Die drei Dateien in Lesereihenfolge <!-- casebook:example -->

**ViewModel:** Der Enum `PreviewDensity` hält genau eine Vorschauwahl. `IsCompact` und `IsDetailed` leiten daraus die beiden Bool-Werte ab. Nur `true` bedeutet „diese Option wählen“. Das automatische Abwählen der alten Option löscht die neue Auswahl dadurch nicht.

{{code path="RadioChoiceViewModel.cs"}}

**View und DataContext:** Die View erzeugt das ViewModel. Der `DataContext` gibt dem XAML die Instanz; `x:DataType` allein erzeugt keine.

{{code path="RadioChoiceView.axaml.cs"}}

**XAML:** Die beiden gebundenen Optionen verwenden denselben Namen trotz getrennter Spalten. Die andere benannte Gruppe und die A/B-Paare sind absichtlich ungebunden. Sie dienen nur zum Vergleich des Gruppierungsverhaltens.

{{code path="RadioChoiceView.axaml"}}

[Projekt und Startbefehl](../../../examples/control-basics/README.de.md)

## Gruppenwechsel ist kein Auswahlabgleich <!-- casebook:dynamic-group-selection -->

Ein `GroupName` beschreibt die Zugehörigkeit, aber sein Wechsel normalisiert nicht automatisch die bereits gewählten Zustände. Das ist wichtig, wenn eine Oberfläche dynamisch Optionen aus verschiedenen Gruppen zusammenführt. In den geprüften Originaldateien ruft `RadioButton.OnGroupNameChanged` nur die Registrierung auf; `RadioButtonGroupManager.Add` setzt keine Auswahl zurück. Erst eine wirksame Änderung von `IsChecked` auf `true` stößt die gegenseitige Abwahl an. Die beiden Dateien sind in 12.2.1 und 12.2.2 bytegleich.

| Aktion im tatsächlichen Headless-Test 12.2.1 | A | B | C |
| --- | --- | --- | --- |
| A und B in unterschiedlichen Gruppen anklicken | true | true | false |
| B zur Gruppe von A und C hinzufügen | true | true | false |
| B erneut anklicken (bereits ausgewählt) | true | true | false |
| C anklicken (neue Auswahlflanke) | false | false | true |
| C programmatisch abwählen | false | false | false |
| A anklicken | true | false | false |

Für eine fachliche Einzelauswahl speichere den gewählten Wert als Enum oder eindeutige ID im ViewModel, wie im Beispiel oben. Bei dynamischen Gruppen muss die Anwendung ausdrücklich bestimmen, welche Option gültig bleibt oder ob keine zulässig ist. Ein Klick auf ein bereits gewähltes RadioButton repariert eine widersprüchliche Gruppenzusammenlegung nicht. Nicht mit einer Autorisierungs- oder Datenbankprüfung verwechseln.

Die [Headless-Probe](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) verwendet drei separat instanziierte RadioButtons in einem Fenster und reale Mausklicks. Keine Änderung am gelieferten Beispiel oder seinen Abhängigkeiten; native Tastatur-/Screenreader-/12.2.2-Laufzeit- oder dynamische Datenbindungsprüfung sind nicht erfolgt.

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung deckt Klick, Rückweg vom ViewModel, wiederholte Auswahl sowie benannte und unbenannte Gruppen ab. Native Tastaturbedienung und Screenreader sind separat zu prüfen. Das Beispiel ist MIT-lizenziert und verwendet keine neuen Pakete oder Assets.

## Quellen <!-- casebook:sources -->

- [RadioButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButton.cs)
- [RadioButtonGroupManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButtonGroupManager.cs)
- [Avalonia: RadioButton](https://docs.avaloniaui.net/controls/input/buttons/radiobutton)
- [RadioButton.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/RadioButton.cs)
- [RadioButtonGroupManager.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/RadioButtonGroupManager.cs)
