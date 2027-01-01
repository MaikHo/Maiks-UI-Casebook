# Menu: Menüzustand, Untermenü und Command

Ein Avalonia-`Menu` ist die Menüleiste innerhalb einer View oder eines Fensters. Das Öffnen des Menüs ist nicht dasselbe wie das Öffnen eines bestimmten Untermenüs oder die Ausführung eines fachlichen Commands. Das bestehende MenuItem-Beispiel zeigt alle drei Aspekte mit einem lokalen Zähler.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Reiter MenuItem. Klicke File: Das Untermenü erscheint, der Status bleibt No preview. Klicke außerhalb des Menüs, ohne Preview auszuwählen: Der Zähler bleibt unverändert. Öffne File erneut und wähle Preview: Das Untermenü schließt sich, und der Status zeigt Preview opened: 1. Das Kontrollkästchen und Ctrl+P verwenden dieselbe Freigabe und denselben Command. Details stehen in der [MenuItem-Tastenkürzel-Referenz](https://maikho.github.io/Maiks-UI-Casebook/de/controls/menu-item/).

## Zustand und Ereignisweg trennen <!-- casebook:menu-state -->

Menu erbt von MenuBase, das die öffentlich nur lesbare Eigenschaft IsOpen als DirectProperty bereitstellt. MenuItem besitzt IsSubMenuOpen für sein eigenes Untermenü. Die Menüleiste hat standardmäßig ein horizontales ItemsPanel. Beim tatsächlichen Standard-InteractionHandler setzt Menu.Open() den Menüzustand, löst Opened aus und wählt den ersten Haupteintrag aus; es öffnet aber nicht automatisch dessen Untermenü. Menu.Close() schließt untergeordnete Menüs, setzt die Auswahl zurück und löst Closed aus. Wiederholte Open- oder Close-Aufrufe im bereits passenden Zustand lösen das jeweilige Ereignis nicht erneut aus.

Der Weg zum Untermenü ist entscheidend: Die Zeigerbedienung öffnet zuerst das Hauptmenü und dann das Untermenü. OnSubmenuOpened kann IsOpen des Hauptmenüs ebenfalls direkt setzen. Wird im geprüften Fall File.IsSubMenuOpen auf true gesetzt, öffnen sich Haupt- und Untermenü, ohne erneut Menu.Opened auszulösen. Menu.Opened ist daher kein allgemeiner Benachrichtigungsweg für jede Änderung von IsOpen. Beobachte den passenden Zustand über die Eigenschaft; die Fachaktion gehört in ihren Command. Siehe [Routed Events](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/routed-events/).

| Headless-Aktion (in Reihenfolge) | IsOpen des Hauptmenüs | IsSubMenuOpen von File | Ereignisse / Vorschauzähler |
| --- | --- | --- | --- |
| Anfang | false | false | Opened 0 / Closed 0 / Preview 0 |
| Zweimal Open() | true | false | 1 / 0 / 0 |
| Zweimal Close() | false | false | 1 / 1 / 0 |
| File anklicken | true | true | 2 / 1 / 0 |
| Close() | false | false | 2 / 2 / 0 |
| File, dann Preview anklicken | false | false | 3 / 3 / 1 |
| File.IsSubMenuOpen = true setzen | true | true | 3 / 3 / 1 |
| Close() | false | false | 3 / 4 / 1 |

Der erste Open-Aufruf wählt beim Standard-Handler den Index 0 aus. Jeder tatsächliche Close-Aufruf setzt SelectedIndex des Hauptmenüs auf −1 zurück. Das sind UI-Zustände, keine Bestätigung einer Speicherung und keine allgemeine Garantie für eigene InteractionHandler.

## Wie die Dateien zusammenhängen <!-- casebook:example -->

Das ViewModel hält den Vorschauzähler und die Freigabe, nicht den Lebenszyklus des Menüs. CanExecute verhindert die gemeinsame Vorschauaktion, wenn die Freigabe aus ist. Für diesen temporären Beispielzustand ist kein separates fachliches Model nötig.

{{code path="MenuPreviewViewModel.cs" region="menu-preview-state"}}

Die View erzeugt beim Instanziieren das ViewModel und setzt den DataContext. Dadurch verwenden der gebundene Command und die Freigabe dieselbe Instanz.

{{code path="MenuPreviewView.axaml.cs" region="wire-menu-preview"}}

Das XAML benennt die Menüleiste als PreviewMenu und das File-Untermenü. Nur der Eintrag PreviewEntry und das optionale Tastenkürzel referenzieren OpenPreview. Das Hauptmenü gehört weiterhin zur Oberfläche.

{{code path="MenuPreviewView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Das bestehende Linux-Headless-Programm mit Fluent 12.2.1 öffnet, schließt und klickt tatsächlich Haupt- und Untermenü. Es prüft die Source-Identität von Opened/Closed, die Auswahl, die gebundene Statusanzeige sowie wiederholte Aufrufe. Zusätzlich prüft es die direkte Untermenüänderung, einen Klick außerhalb des Menüs und die vorhandenen Fälle mit deaktiviertem Command und Tastenkürzel. Die Quellen von Menu, MenuBase und DefaultMenuInteractionHandler sind in 12.2.1 und 12.2.2 unverändert; kein 12.2.2-Headless-Lauf und keine native Fenster-, Systemmenü- oder Screenreader-Prüfung behauptet. Keine neue Paketversion ausgeliefert. Für nativen Plattformexport und Menüleiste im Fenster siehe die separate [NativeMenu-Referenz](https://maikho.github.io/Maiks-UI-Casebook/de/controls/native-menu/).

## Quellen <!-- casebook:sources -->

- [Menu 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Menu.cs)
- [MenuBase 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MenuBase.cs)
- [DefaultMenuInteractionHandler 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Platform/DefaultMenuInteractionHandler.cs)
- [MenuItem 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MenuItem.cs)
- [Menu 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Menu.cs)
- [MenuBase 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/MenuBase.cs)
- [DefaultMenuInteractionHandler 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Platform/DefaultMenuInteractionHandler.cs)
