# ToolTip: Zusatzhinweis ist kein Ersatz für sichtbaren Text

Das Format der Vorschau steht immer im Reiter: **Preview format: text only**. Der Tooltip ergänzt nur, dass keine Datei geschrieben wird. Die Schaltfläche führt die Vorschau aus, nicht das Öffnen des Hinweises.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Reiter **ToolTip**. Fahre mit der Maus auf **Open preview**, bleibe kurz stehen und bewege den Zeiger wieder weg. Der Hinweis verschwindet; das Vorschauformat bleibt sichtbar. Fokussiere und betätige die Schaltfläche alternativ mit der Tastatur.

## Dateien in Lesereihenfolge <!-- casebook:example -->

`PreviewTipView.axaml` setzt `ToolTip.Tip` am Button. Das Objekt darin ist ein `TextBlock`, der erst beim Anzeigen in den Popup-Inhalt gelangt. Der Text zum Vorschauformat ist ein zweiter, normaler `TextBlock` in der Ansicht. `Placement` sitzt als Attached Property ebenfalls am Button; `ShowDelay` gibt die Verzögerung für den Zeiger in Millisekunden an.

{{code path="PreviewTipView.axaml" region="preview-tip-view"}}

`PreviewTipView.axaml.cs` ändert erst beim Klick den flüchtigen Ergebnistext. Es gibt keine zu speichernden Daten und keinen benötigten DataContext.

{{code path="PreviewTipView.axaml.cs" region="preview-tip-action"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Öffnungsabbruch, Closing und Popup-Host unterscheiden <!-- casebook:tooltip-lifecycle -->

`ToolTip.Tip` enthält den Hinweis. `ToolTip.IsOpen` beschreibt dessen angeforderten Öffnungszustand. `ToolTipOpening` und `ToolTipClosing` sind direkte Routed Events am Control, das den Hinweis trägt, nicht am ViewModel. Für einen Abbruch des Öffnens verwendet der Handler `CancelRoutedEventArgs.Cancel = true`; `Handled = true` allein ist kein Abbruchsignal. Die Ausführung der Schaltfläche gehört weiterhin zum eigenen Click bzw. Command.

Bei der Fehlersuche im Event-Log ist die Paketversion wichtig:

| Beobachtung | Avalonia 12.2.1 | Avalonia 12.2.2 |
| --- | --- | --- |
| `ToolTipClosing` direkt nach `ToolTipOpening` | Kann beim internen `Close()` vor dem Öffnen auftreten: es prüft noch den angeforderten `IsOpen`-Wert. | `Close()` prüft, ob der interne Popup bereits offen ist. |
| Explizites Schließen mit `ToolTip.SetIsOpen(control, false)` | Der Bezug zum Control wird schon vor `Close()` gelöscht; das Closing-Event kann fehlen. | Der Bezug bleibt bis nach `Close()` erhalten. Der neue Originaltest erwartet Closing erst beim Schließen. |
| `ToolTip.ShouldUseOverlayLayer` ist nicht gesetzt | Eine lokale Bindung des internen Popup an den Standardwert des ToolTip kann den Popup-Style überdecken. | Ist die Property gesetzt, wird ihr effektiver Wert übernommen; andernfalls wird der lokale Wert des Popup gelöscht. Sein Style kann wieder wirken. |

`ToolTipClosing` ist eine Benachrichtigung, kein abbrechbarer Schließdialog. Wichtige fachliche Aktionen (z. B. Speichern oder Bestätigen) dürfen deshalb nicht von einer solchen Ereignisfolge abhängen. Prüfe für Diagnose getrennt `Opening`, `Closing`, den `IsOpen`-Wert und die tatsächliche Anzeige. Bei einem Overlay ist der Hinweis innerhalb des Elternfensters; `ShouldUseOverlayLayer = false` garantiert dagegen kein separates natives Fenster: `Popup` wählt den Host plattformabhängig. Änderungen der Host-Wahl sind für den nächsten Öffnungsvorgang belegt, nicht für das Umschalten eines bereits offenen Popup.

Die 12.2.2-Originaltests unterscheiden die Ereigniszeitpunkte, den Popup-Style, explizite Attached-Property-Werte und deren Entfernen zwischen zwei Öffnungen. Die lokale Beispielbasis bleibt 12.2.1; hier prüfen wir `Cancel` gegenüber `Handled`, nicht die 12.2.2-Korrektur oder native Overlay-Darstellung.

## Prüfung und Grenzen <!-- casebook:verification -->

Das Headless-Beispiel prüft das Öffnen und Schließen über `ToolTip.IsOpen`, den Hinweistext, den weiterhin sichtbaren Status, `Cancel` gegenüber `Handled` am Öffnungsereignis und den getrennten Button-Klick. Es prüft weder Hover-Verzögerung noch native Platzierung, Touch oder Screenreader. Wichtige Informationen bleiben deshalb direkt sichtbar. `ToolTip.ShowOnDisabled` ist in 12.2.1 standardmäßig ausgeschaltet; das Beispiel schaltet es nicht um.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: ToolTip-Properties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L20-L82) · [Popup öffnen und schließen](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L377-L489) · [Property-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/property-system/)

Weitere Originalbelege: [12.2.1: Öffnungsabbruch, Open und Close](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L377-L483) · [12.2.2: IsOpenChanged](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ToolTip.cs#L378-L417) · [12.2.2: Open, Overlay und Close](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ToolTip.cs#L430-L497) · [Originaltests zu Closing und Cancel](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/ToolTipTests.cs#L662-L704) · [Originaltests zu Overlay und Styles](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/ToolTipTests.cs#L81-L184) · [Popup-Host-Auswahl](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/OverlayPopupHost.cs#L169-L183).
