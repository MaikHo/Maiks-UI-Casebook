# RelativePanel: Ein Control neben einem benannten Geschwister platzieren

Die drei direkten Kinder bilden eine kleine Statusansicht: links oben die Überschrift, darunter der Status und rechts neben dem Status eine Aktion.

## Wo steht welche Beziehung? <!-- casebook:type-and-api -->

`RelativePanel.Below="HeaderBlock"` steht am Status, nicht an der Überschrift. Der Wert verweist mit `x:Name` auf die Überschrift. `RightOf` legt die linke Kante der Aktion an die rechte Kante des Status. `AlignTopWith` richtet ihre Oberkanten aus. Die Controls müssen direkte Geschwister im selben Panel sein; ein darin verschachteltes Control ersetzt den Nachbarn nicht. Wenn feste Zeilen und Spalten im Vordergrund stehen, ist ein Grid meist klarer. Ein Control darf nicht auf sich selbst verweisen. Beziehungen dürfen auch über mehrere Kinder keinen Kreis bilden.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **RelativePanel**. Der Status beginnt 30 geräteunabhängige Pixel unter der Oberkante. Die Aktion beginnt in derselben Höhe und 100 Pixel vom linken Rand des Panels. Der Button dient nur als Layoutbeispiel und hat keinen Command.

## In welche Dateien gehört was? <!-- casebook:example -->

`RelativeStatusView.axaml` enthält das Panel und die benannten Kinder. Es gibt keine Datenbindung, deshalb braucht das Beispiel kein ViewModel.

{{code path="RelativeStatusView.axaml" region="relative-status"}}

`RelativeStatusView.axaml.cs` lädt das XAML. `Program.cs` erzeugt die View für den Beispiel-Tab.

{{code path="RelativeStatusView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test soll die Lage der drei Controls prüfen. Wird `RightOf` entfernt, muss die Prüfung der Aktionsposition fehlschlagen. Die tatsächlichen Prüfergebnisse stehen im zugehörigen Pull Request. Native Darstellung, Touch und Screenreader deckt dieser Test nicht ab.

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

## Quelle <!-- casebook:sources -->

Avalonia 12.2.1: [Layoutbeziehungen im RelativePanel-Quellcode](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RelativePanel.cs#L33-L85), [Dokumentation zum Control](https://docs.avaloniaui.net/controls/layout/panels/relativepanel).
