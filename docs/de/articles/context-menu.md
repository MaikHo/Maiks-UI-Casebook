# ContextMenu: Das Öffnen führt noch keine Aktion aus

Das Kontextmenü gehört zur violetten Karte. Das Öffnen verändert den Zähler nicht. Erst der Menüeintrag **Preview** oder die sichtbare Schaltfläche **Open preview** erhöht ihn.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ContextMenu**. Rechtsklick auf die Karte: Das Menü öffnet sich ohne Vorschau. Wähle **Preview**. Entferne das Häkchen **Offer the context menu**: Jetzt öffnet ein Rechtsklick kein Menü. Die sichtbare Schaltfläche funktioniert weiterhin.

## Dateien in Lesereihenfolge <!-- casebook:example -->

`ContextPreviewView.axaml` hängt das Menü direkt an den `Border`. Menüeintrag und Schaltfläche verwenden denselben Click-Handler. Es gibt keine Auswahl und kein separates Datenobjekt.

{{code path="ContextPreviewView.axaml" region="context-preview-view"}}

`ContextPreviewView.axaml.cs` hält nur einen flüchtigen Zähler in der Ansicht. `Opening` entscheidet, ob das Menü bei der Kontextanfrage erscheint. `OnPreview` führt erst danach die getrennte Aktion aus. Dafür ist kein ViewModel nötig.

{{code path="ContextPreviewView.axaml.cs" region="context-preview-events"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test sendet die Avalonia-Kontextanfrage und prüft Menüstatus, Abbruch des Öffnens und beide Wege zur Vorschau. Der gepinnte Quellcode zeigt: Die Kontextanfrage ruft `Opening` auf; ein direkter Aufruf von `ContextMenu.Open(owner)` nimmt diesen Pfad nicht. Diese Regel für die Anzeige ersetzt keine Prüfung in der Aktion. Native Maus-, Tastatur-, Touch- und Screenreader-Bedienung sind nicht Teil des Headless-Tests.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: ContextRequested](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L419-L432) · [Open](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L248-L265) · [MenuItem](https://maikho.github.io/Maiks-UI-Casebook/de/controls/menu-item/)
