# MenuFlyout: Menüaktionen an einer Schaltfläche anbieten

Ein Klick auf **Preview actions** öffnet die Auswahl, führt aber noch keine Aktion aus. Anders als ein [Flyout](https://maikho.github.io/Maiks-UI-Casebook/de/controls/flyout/) für freien Inhalt zeigt ein `MenuFlyout` Menüeinträge. Ein [ContextMenu](https://maikho.github.io/Maiks-UI-Casebook/de/controls/context-menu/) passt dagegen, wenn die Ansicht eine Kontextanfrage beantworten soll, etwa per Rechtsklick.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Reiter **MenuFlyout**. Bei **Preview actions** erscheinen zwei Optionen. Der Text darunter bleibt zunächst unverändert. **Show detailed preview** ändert ihn zu **Detailed preview**.

## Dateien in Lesereihenfolge <!-- casebook:example -->

Die Ansicht hängt das Menü an `Button.Flyout`. Die beiden direkt deklarierten `MenuItem`-Elemente stehen in `Items`. Für eine aus Daten erzeugte Liste gibt es stattdessen `ItemsSource` und bei Bedarf `ItemTemplate`. Das Beispiel mischt die beiden Eingabewege nicht.

{{code path="PreviewMenuFlyoutView.axaml" region="preview-menu-flyout-view"}}

Jedes `Click`-Attribut verweist auf eine Methode im Code-behind derselben Ansicht. Diese Methode ändert nur den Text der lokalen Vorschau. Ein eigenes Model oder ViewModel ist für diesen rein visuellen Zustand nicht nötig.

{{code path="PreviewMenuFlyoutView.axaml.cs" region="preview-menu-flyout-actions"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe prüft das Öffnen per Klick und löst den ausgewählten Eintrag anschließend als geroutetes Ereignis aus. Das ist kein nativer Klick auf das Overlay und kein Nachweis für Tastaturbedienung, Touch oder Screenreader.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: MenuFlyout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Flyouts/MenuFlyout.cs) · [Button](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
