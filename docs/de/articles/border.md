# Border: Rahmen, Innenabstand und einzelnes Kind

Ein Hinweis bekommt einen sichtbaren Rahmen. Darin stehen zwei Zeilen. Der Rahmen selbst hat trotzdem nur ein direktes Kind: das StackPanel, in dem beide Texte liegen.

## Welcher Abstand liegt wo? <!-- casebook:type-and-api -->

`Margin` liegt außerhalb des Rahmens. `BorderThickness` ist die Rahmenstärke und `Padding` der Abstand zwischen Rahmen und Kind. Bei vier Zahlen lautet die Reihenfolge links, oben, rechts, unten. Für die Anordnung des Kindes berücksichtigt `Border` Rahmenstärke und Innenabstand gemeinsam.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Border**. Der blaue Rahmen ist rechts und unten stärker als links und oben. Die beiden Texte stehen im gerahmten Bereich. Ändere zum Vergleich nur `Padding`: Dadurch verschiebst du den Inhalt, ohne die Rahmenstärke oder den Außenabstand zu ändern.

## Wo gehört welcher Ausschnitt hin? <!-- casebook:example -->

Der Rahmen und sein direktes Kind stehen in `BorderSpacingView.axaml`. Das StackPanel ist der gemeinsame Container für die beiden Textblöcke. Der Hinweis ist statischer Beispieltext, deshalb braucht er kein Datenmodell, ViewModel oder Binding.

{{code path="BorderSpacingView.axaml" region="framed-note"}}

In `BorderSpacingView.axaml.cs` lädt der Konstruktor das XAML. Der Starter in `Program.cs` erzeugt diese View als Inhalt des Reiters **Border**.

{{code path="BorderSpacingView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Linux-Headless-Test vergleicht die Position des Rahmens im äußeren Grid und das Rechteck des Kindes im Rahmen. Das ist eine Layoutprüfung, keine Abnahme der Bildschirmdarstellung auf einem nativen Desktop. Tastatur, Touch und Screenreader sind nicht geprüft.

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [Border: Measure und Arrange](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Border.cs#L193-L210) · [Decorator: Child und Padding](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Decorator.cs#L11-L25).
