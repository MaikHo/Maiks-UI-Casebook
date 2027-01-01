# MenuItem: Menüaktion und Tastenkürzel verbinden

Ein `MenuItem` kann ein Untermenü öffnen oder eine Aktion ausführen. In diesem Beispiel öffnet **File** nur das Untermenü. **Preview** erhöht einen Zähler, schreibt aber keine Dateien.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Reiter **MenuItem**. Klicke **File → Preview**. Unter dem Menü erscheint **Preview opened: 1**. Setze den Tastaturfokus auf **Allow preview**, ohne das Häkchen zu ändern, und drücke **Ctrl+P** bei geschlossenem Menü. Jetzt erscheint **Preview opened: 2**. Entferne das Häkchen: Der Menüeintrag ist deaktiviert, und auch das Tastenkürzel lässt den Zähler unverändert.

## So hängen die Dateien zusammen <!-- casebook:example -->

`MenuPreviewViewModel.cs` hält den Zähler und die Freigabe. Sein `ICommand` prüft die Freigabe mit `CanExecute`. Ändert sich das Häkchen, signalisiert `CanExecuteChanged` dem Menüeintrag, dass er den Aktivzustand neu prüfen soll. Für den flüchtigen Vorschauzustand ist kein eigenes Model nötig.

{{code path="MenuPreviewViewModel.cs" region="menu-preview-state"}}

`MenuPreviewView.axaml.cs` erzeugt das ViewModel und weist es als `DataContext` zu. Daher finden sowohl der Menüeintrag als auch das `KeyBinding` dasselbe Command-Objekt.

{{code path="MenuPreviewView.axaml.cs" region="wire-menu-preview"}}

`InputGesture` schreibt **Ctrl+P** neben den Menüeintrag. Es registriert die Taste nicht. Das separate `KeyBinding` führt den Command aus, wenn der Tastaturfokus in dieser View liegt und der Tastendruck das Binding erreicht. Verwende nicht gleichzeitig ein zweites Binding für dasselbe Kürzel. Wenn ein anderes Control die Taste zuerst verarbeitet, prüfe Fokus und Geltungsbereich, statt nur die Anzeige zu ändern.

{{code path="MenuPreviewView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->
[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/) · [Button und Command](https://maikho.github.io/Maiks-UI-Casebook/de/controls/button/)


Der Linux-Headless-Test klickt den echten Menüeintrag, prüft **Ctrl+P** bei geschlossenem Menü und entfernt dann das `KeyBinding`: Der Hinweis bleibt sichtbar, aber der Tastendruck führt nichts aus. Eine weitere Gegenprobe sperrt den Command. Das Beispiel verwendet ein Avalonia-`Menu` im Fenster, kein `NativeMenu`. Native Menüleisten, betriebssystemspezifische Kürzel und Screenreader sind nicht durch diesen Test belegt.

Für dasselbe Menü in Systemleiste und Fenster siehe [NativeMenu](https://maikho.github.io/Maiks-UI-Casebook/de/controls/native-menu/).

Zum Menüzustand, Opened und Untermenü siehe [Menu](https://maikho.github.io/Maiks-UI-Casebook/de/controls/menu/).

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: MenuItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MenuItem.cs)
- [Avalonia: Menüs und Tastenkürzel](https://docs.avaloniaui.net/docs/how-to/menu-how-to)
