# NativeMenu: ein Menü für System und Fenster

`NativeMenu.Menu` hängt die Menüstruktur an ein Fenster. `NativeMenuBar` stellt dieselben Einträge im Fenster dar, wenn Avalonia für dieses Fenster keinen nativen Export meldet. Ein normales `Menu` bleibt dagegen ein eigenständiges Avalonia-Menü im Fenster. Für ein Rechtsklickmenü siehe [ContextMenu](https://maikho.github.io/Maiks-UI-Casebook/de/controls/context-menu/).

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics -- --native-menu`. Öffne **File → Preview** und achte auf den Text unter dem Menü: Aus `No preview` wird `Preview: local-preview`. Das Beispiel ändert nur den Text im Fenster und speichert nichts. Wo **File** erscheint, hängt vom Export für das Fenster ab.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**ViewModel:** Der Command erwartet einen Textparameter, aktualisiert den Status und meldet die Änderung an das Binding. Ein separates Model ist für diese Vorschau nicht nötig.

{{code path="NativePreviewViewModel.cs"}}

**Fenster-Code:** Der Konstruktor setzt das ViewModel als `DataContext` und verbindet dessen Command direkt mit dem Menüeintrag. `NativeMenu.SetMenu(this, windowMenu)` ist das C#-Gegenstück zur angehängten Eigenschaft `NativeMenu.Menu`. Es gibt nur eine Menüstruktur, nicht je eine Kopie für System und Fenster.

{{code path="NativePreviewWindow.axaml.cs"}}

**XAML:** Die `NativeMenuBar` ist der Platz für das Menü im Fenster. Das Textfeld liest den Status aus demselben ViewModel. `x:DataType` prüft das Binding; der Konstruktor liefert das tatsächliche Objekt.

{{code path="NativePreviewWindow.axaml"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Das normale Avalonia-Menü mit Tastenkürzel zeigt [MenuItem](https://maikho.github.io/Maiks-UI-Casebook/de/controls/menu-item/). [Zum Control-Inventar](https://maikho.github.io/Maiks-UI-Casebook/de/inventory/).

Die Headless-Probe prüft den Fenster-Fallback ohne nativen Export. Sie klickt den gerenderten Eintrag an, prüft den Command samt Parameter und liest den geänderten Text im Fenster zurück. Ein nativer Export, die Tastaturbedienung und Screenreader sind nicht geprüft. Keine neuen Lieferabhängigkeiten.

## Quellen <!-- casebook:sources -->

Die offiziellen Anleitungen sind zur Linux-Unterstützung unterschiedlich formuliert: Der [Menüleitfaden](https://docs.avaloniaui.net/docs/how-to/menu-how-to#nativemenu-macos) nennt macOS, die [NativeMenu-Referenz](https://docs.avaloniaui.net/controls/menus/nativemenu) auch bestimmte Linux-Umgebungen. Für 12.2.1 zeigt der Quellcode, dass `NativeMenuBar` den Exportstatus des Fensters auswertet, nicht den Betriebssystemnamen. Der FreeDesktop-Exporter ist kein Nachweis für eine bestimmte Desktop-Konfiguration.

[Avalonia 12.2.1: NativeMenuBar](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NativeMenuBar.cs) · [Presenter mit Command und Parameter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NativeMenuBarPresenter.cs) · [FreeDesktop-Exporter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.FreeDesktop/DBusMenuExporter.cs) · [Nativer Avalonia-Exporter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Native/AvaloniaNativeMenuExporter.cs)
