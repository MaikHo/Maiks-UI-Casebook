# DockPanel: Kanten, Reihenfolge und freie Fläche

Eine Kopfzeile liegt oben, eine Werkzeugleiste links und der Bericht im übrigen Platz. Das DockPanel platziert seine direkten Kinder in der Reihenfolge, in der sie im XAML stehen.

## Wer belegt welchen Platz? <!-- casebook:type-and-api -->

`DockPanel.Dock` steht am Kind und bestimmt die Kante. Das erste Kind zieht seine Fläche ab, das nächste bekommt nur den Rest. Weil die Kopfzeile zuerst kommt, reicht sie über die volle Breite, auch über die Werkzeugleiste. `LastChildFill` steht am Panel und ist standardmäßig aktiv. Dann füllt das letzte Kind den Rest; sein eigenes `DockPanel.Dock` bestimmt dabei nicht die Kante. Mit `False` gilt die normale Dock-Regel auch für dieses Kind.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **DockPanel**. Unter der Kopfzeile stehen links die Werkzeuge und rechts der Bericht. Setze `LastChildFill` auf `False`: Der Bericht belegt nur noch seinen gewünschten linken Streifen. Wenn du stattdessen die Werkzeugleiste vor die Kopfzeile setzt, nimmt sie zuerst die volle Höhe der linken Seite ein.

## Wo gehören XAML und C# hin? <!-- casebook:example -->

`DockLayoutView.axaml` enthält das Panel und alle drei Bereiche. Die Texte sind statisch; deshalb braucht es kein künstliches ViewModel oder Binding.

{{code path="DockLayoutView.axaml" region="dock-layout"}}

Der Konstruktor in `DockLayoutView.axaml.cs` lädt das XAML. `Program.cs` erstellt die View und zeigt sie im Reiter **DockPanel**.

{{code path="DockLayoutView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Linux-Headless-Test vergleicht Position und Größe aller drei Bereiche. Er prüft Layout, nicht die Darstellung auf einem nativen Desktop oder die Bedienung mit Touch und Screenreader.

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

## Quelle <!-- casebook:sources -->

Avalonia 12.2.1: [DockPanel.cs: Eigenschaften und Layout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DockPanel.cs).
