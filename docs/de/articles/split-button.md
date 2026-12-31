# SplitButton: Eine Hauptaktion und weitere Optionen

Ein SplitButton ist sinnvoll, wenn eine Aktion im Vordergrund steht und verwandte Varianten im Menü liegen. Hier ist PDF die Hauptaktion und Text eine Alternative. Die Vorschau ist fiktiv: Das Beispiel schreibt keine Dateien.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **SplitButton**. Klicke **Preview PDF**: Der Status zeigt **Preview pdf: 1**. Öffne das Menü über den Pfeil: Der Status bleibt unverändert. Klicke **Preview text**: Jetzt steht dort **Preview txt: 2**.

## So hängen die Dateien zusammen <!-- casebook:example -->

`ExportFormat` hält ID und sichtbaren Namen. Das ViewModel stellt beide Formate und zwei Befehle bereit. Beide benutzen dieselbe Vorschaufunktion, übergeben ihr aber unterschiedliche Objekte. Der Status meldet das zuletzt verwendete Format.

{{code path="ExportActionsViewModel.cs" region="export-actions"}}

Die View erstellt das ViewModel und weist es als `DataContext` zu. Daher finden die Bindings die Formatnamen, Commands und den Status.

{{code path="ExportActionsView.axaml.cs" region="wire-export-actions"}}

`Command` gehört zur Hauptaktion. Der Pfeil öffnet `Flyout`; erst der Button darin führt den anderen Command aus. Beim Referenzstand 12.2.1 geht `CanExecute` des Hauptbefehls in den Aktivzustand des gesamten SplitButton ein. Wenn die Alternative erreichbar bleiben muss, während die Hauptaktion gesperrt ist, sind getrennte Controls eindeutiger.

{{code path="ExportActionsView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test trennt Startzustand, Klick auf die Hauptaktion, Öffnen des Flyouts und Auswahl der Textvorschau. Er prüft zusätzlich F4 und den Aktivzustand bei gesperrtem Hauptbefehl. Native Popup-Fenster und Screenreader sind nicht Gegenstand dieses Tests.

Für einen persistenten booleschen Hauptzustand statt einer reinen Hauptaktion siehe [ToggleSplitButton](https://maikho.github.io/Maiks-UI-Casebook/de/controls/toggle-split-button/).

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: SplitButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitButton/SplitButton.cs)
- [Offizielle SplitButton-Dokumentation](https://docs.avaloniaui.net/controls/input/buttons/splitbutton)
