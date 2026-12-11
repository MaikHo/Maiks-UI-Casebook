# RadioButton: Eine Auswahl pro Gruppe

Nutze RadioButtons für wenige sichtbare Alternativen, von denen höchstens eine gewählt wird. Für mehrere unabhängige Häkchen passt eine [CheckBox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/checkbox/) besser.

Wie die Auswahl zum ViewModel und zurück zum Control gelangt, zeigt der Grundlagenartikel [Binding: DataContext und TwoWay](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/).

## Was gehört zur Gruppe? <!-- casebook:type-and-api -->

Ein nichtleerer `GroupName` gilt in Avalonia 12.2.1 innerhalb derselben Presentation Source, etwa in einem Fenster. Zwei verschiedene Container trennen diese Gruppe also nicht. Ohne Namen vergleicht Avalonia dagegen logische Geschwister unter demselben Elternobjekt. Eine neue Gruppe darf ohne Auswahl beginnen. Der erneute Klick auf eine ausgewählte Option wählt sie nicht ab.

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

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung deckt Klick, Rückweg vom ViewModel, wiederholte Auswahl sowie benannte und unbenannte Gruppen ab. Native Tastaturbedienung und Screenreader sind separat zu prüfen. Das Beispiel ist MIT-lizenziert und verwendet keine neuen Pakete oder Assets.

## Quellen <!-- casebook:sources -->

- [RadioButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButton.cs)
- [RadioButtonGroupManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RadioButtonGroupManager.cs)
- [Avalonia: RadioButton](https://docs.avaloniaui.net/controls/input/buttons/radiobutton)
