# PathIcon: Eine Vektorform, zwei Farben

Ein Dreieck soll neben zwei Schaltflächenbeschriftungen erscheinen. Beide `PathIcon`-Controls verwenden dieselbe Form. `Data` bestimmt die Geometrie, `Foreground` ihre Füllfarbe im Fluent-Theme. Die sichtbare Beschriftung sagt, wofür die Schaltfläche da ist; das Dreieck allein ist kein Command.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **PathIcon**. Neben „Preview A“ siehst du ein blaues Dreieck, neben „Preview B“ ein orangefarbenes. Das Beispiel zeigt die Darstellung, nicht die Ausführung eines Befehls.

## Dateien in Lesereihenfolge <!-- casebook:example -->

`PathIconPreviewView.axaml` definiert das Dreieck als `StreamGeometry` in den Ressourcen des `UserControl`. `M` setzt den Anfangspunkt, `L` zeichnet Linien, `Z` schließt die Form. Die Koordinaten beschreiben die Geometrie, nicht Gerätepixel.

{{code path="PathIconPreviewView.axaml" region="path-icon-geometry"}}

In derselben Datei holt `StaticResource` die Form für beide Icons. Die Beschriftung ist je ein separates `TextBlock`; der `Button` trägt den passenden Automation-Namen. `PathIconPreviewView.axaml.cs` lädt die Ansicht, und `Program.cs` hängt sie als Reiter ein. Es braucht keinen DataContext und kein ViewModel.

{{code path="PathIconPreviewView.axaml" region="path-icon-buttons"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Probe prüft, ob beide Icons dieselbe Dreiecksgeometrie auflösen, das Fluent-Template die beiden Füllfarben anwendet und die separate Beschriftung Platz im sichtbaren Layout hat. Das ersetzt keine Pixelprüfung, keinen Kontrasttest und keinen Test mit einem nativen Screenreader.

Geometrien gemeinsam zu verwenden ist nicht gleichbedeutend mit beliebigen parallelen Änderungen. Siehe die [Versionsgrenze bei Skia-Pfadinitialisierung und Hit Testing](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/#geometry-path-initialization).

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: PathIcon](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/PathIcon.cs) · [Fluent-Template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/PathIcon.xaml) · [Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)
