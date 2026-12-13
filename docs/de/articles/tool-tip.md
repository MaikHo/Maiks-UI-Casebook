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

## Prüfung und Grenzen <!-- casebook:verification -->

Das Headless-Beispiel prüft das Öffnen und Schließen über `ToolTip.IsOpen`, den Hinweistext, den weiterhin sichtbaren Status und den getrennten Button-Klick. Es prüft weder Hover-Verzögerung noch native Platzierung, Touch oder Screenreader. Wichtige Informationen bleiben deshalb direkt sichtbar. `ToolTip.ShowOnDisabled` ist in 12.2.1 standardmäßig ausgeschaltet; das Beispiel schaltet es nicht um.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: ToolTip-Properties](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L20-L82) · [Popup öffnen und schließen](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToolTip.cs#L377-L489) · [Property-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/property-system/)
