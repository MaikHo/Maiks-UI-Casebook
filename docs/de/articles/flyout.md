# Flyout: Zusatzinhalt direkt an einen Button hängen

Wenn ein Button eine kleine Vorschau öffnen soll, brauchst du dafür nicht selbst `Popup.IsOpen` zu setzen. Der Button öffnet das Flyout, das du ihm in XAML zuordnest.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und wechsle zum Reiter **Flyout**. Wähle **Show preview**. Das Flyout zeigt einen kurzen Hinweis, ohne die Ansicht zu wechseln oder etwas zu speichern.

## Dateien in Lesereihenfolge <!-- casebook:example -->

In `PreviewFlyoutView.axaml` steht das `Flyout` in der Eigenschaft `Button.Flyout`. Der `TextBlock` ist sein Inhalt, nicht der Inhalt des Buttons. Die Schaltfläche zeigt deshalb weiterhin **Show preview**. Der Klick lässt Avalonia das Flyout am Button öffnen; ein eigener Click-Handler, ein Model oder ein ViewModel ist hier nicht nötig.

{{code path="PreviewFlyoutView.axaml" region="preview-flyout-view"}}

Ein [Popup](https://maikho.github.io/Maiks-UI-Casebook/de/controls/popup/) passt besser, wenn die Ansicht Öffnungszustand und Ziel selbst steuern soll. Wähle ein `MenuFlyout`, wenn du Menüeinträge statt freien Inhalts anzeigen willst.

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe prüft die Inhaltszuordnung, den Start im geschlossenen Zustand, das Öffnen per Klick und das Schließen über `Hide()`. Das ist kein Test eines Klicks außerhalb, der nativen Platzierung, von Touch oder Screenreadern.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: Flyout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Flyouts/Flyout.cs) · [Button](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
