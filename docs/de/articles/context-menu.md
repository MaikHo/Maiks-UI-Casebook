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

## Kontextmenü per AutomationPeer: Version und Öffnung unterscheiden <!-- casebook:automation-show-menu -->

Bei Bedienung mit assistiver Software ist nicht jeder Menüaufruf ein Rechtsklick. Der öffentliche `AutomationPeer.ShowContextMenu()` delegiert an die Implementierung des Peers. Der konkrete Pfad von `ControlAutomationPeer` hat sich zwischen 12.2.1 und 12.2.2 geändert:

| Version | Öffnungsweg des Peers |
| --- | --- |
| 12.2.1 | Sucht am Owner und seinen Control-Eltern nach `ContextMenu` und ruft direkt `Open` auf. Dieser Weg umgeht den oben gezeigten `Opening`-Abbruch. |
| 12.2.2 | Löst am Owner ein `ContextRequested`-Routed Event aus und gibt dessen `Handled` zurück. Das normale ContextMenu berücksichtigt wieder den Öffnungsabbruch; der Eventpfad kann auch ein ContextFlyout oder einen Handler am Vorfahren erreichen. |

Dabei bedeutet `Handled` nicht zwingend, dass ein Menü sichtbar ist: Ein eigener Handler kann das Event ohne Anzeige als verarbeitet markieren. In 12.2.2 prüft das interne `HasContextMenu` nur, ob es auf der Eventroute einen Handler gibt. Es garantiert weder ein tatsächlich vorhandenes Menü noch, dass `Opening` es gerade zulässt.

- **macOS 12.2.2:** `accessibilityPerformShowMenu` verweigert die Ausführung bei deaktiviertem Peer. Hat er einen Expand/Collapse-Provider, der ein Menü anbietet, öffnet dieser zuerst sein Dropdown; sonst wird `ShowContextMenu()` aufgerufen. In 12.2.1 war der native Selektor auf den Expand/Collapse-Menüpfad beschränkt.
- **Linux (AT-SPI) 12.2.2:** Ein passender Control-Peer kann die zusätzliche Aktion `show menu` anbieten; diese ruft `ShowContextMenu()` auf. Die AT-SPI-Aktion gibt bei einem gültigen Aktionsindex nach dem Aufruf Erfolg zurück, unabhängig vom booleschen Ergebnis des Peers. Eine erfolgreiche Accessibility-Aktion beweist daher nicht, dass die Öffnungsregel das Menü zugelassen hat.

Für die violette Karte bedeutet das: Beim manuellen Plattformtest mit einer passenden 12.2.2-Anwendung zuerst das Menü per assistiver Software anfordern, den unveränderten Zähler prüfen, dann mit deaktiviertem Angebot wiederholen. Erst die Wahl von **Preview** darf die Vorschau auslösen. Eine alternative sichtbare Aktion bleibt sinnvoll. Ob der konkrete Peer erkannt und das Menü angeboten wird, hängt vom Accessibility-Baum sowie dem tatsächlich verwendeten Plattform-Backend ab. Die bestehende Demo ist weiterhin auf 12.2.1 fixiert; dieser Vergleich ist Quellcodeanalyse, kein nativer 12.2.2-Test. Die ursprünglichen Regressionstests zeigen Menü, Flyout, Vorfahren und einen eigenen Handler; sie wurden hier gelesen, nicht ausgeführt.

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test sendet die Avalonia-Kontextanfrage und prüft Menüstatus, Abbruch des Öffnens und beide Wege zur Vorschau. Der gepinnte Quellcode zeigt: Die Kontextanfrage ruft `Opening` auf; ein direkter Aufruf von `ContextMenu.Open(owner)` nimmt diesen Pfad nicht. Diese Regel für die Anzeige ersetzt keine Prüfung in der Aktion. Native Maus-, Tastatur-, Touch- und Screenreader-Bedienung sind nicht Teil des Headless-Tests.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: ContextRequested](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L419-L432) · [Open](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContextMenu.cs#L248-L265) · [MenuItem](https://maikho.github.io/Maiks-UI-Casebook/de/controls/menu-item/)

[12.2.1 ControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L187-L203) · [12.2.2 ControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L188-L202) · [12.2.2 ContextMenu](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ContextMenu.cs#L419-L434) · [12.2.1 macOS](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/native/Avalonia.Native/src/OSX/automation.mm#L463-L468) · [12.2.2 macOS](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/native/Avalonia.Native/src/OSX/automation.mm#L487-L499) · [12.2.2 macOS selector](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/native/Avalonia.Native/src/OSX/automation.mm#L544-L548) · [12.2.2 AT-SPI action registration](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.cs#L91-L99) · [12.2.2 AT-SPI Action](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/Handlers/AtSpiActionHandler.cs#L76-L129) · [12.2.2 AT-SPI action list](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/Handlers/AtSpiActionHandler.cs#L162-L171) · [12.2.2 ControlAutomationPeerTests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/ControlAutomationPeerTests.cs#L345-L461)
