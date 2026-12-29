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


## Dynamische Rahmenfarben: Color.TryParse ist keine Bereichsprüfung <!-- casebook:border-color-parse -->

Bei einer HMI-Oberfläche könnte die Rahmenfarbe beispielsweise als Text in einer Konfiguration stehen. Die View setzt anschließend einen `SolidColorBrush` als `BorderBrush`. Der Alpha-Kanal bestimmt die Deckkraft. In `rgba(r,g,b,a)` ist Alpha ein normierter Wert von 0 bis 1 (oder ein Prozentwert), kein Byte von 0 bis 255. Bei `#AARRGGBB` steht dagegen das Alpha-Byte an erster Stelle.

Für die hier untersuchten kommagetrennten Formen wurden echte Farb-/Brush-Werte auf Linux x64 mit .NET 10.0.15 geprüft. In der Tabelle ist jeweils ARGB als Hexwert angegeben:

| Eingabe | Avalonia 12.2.1 | Avalonia 12.2.2 |
|---|---|---|
| `#80FF0000` | `80FF0000` | `80FF0000` |
| `rgba(255,0,0,0.5)` | `80FF0000` | `80FF0000` |
| `rgba(255,0,0,255)` | `01FF0000` | `FFFF0000` |
| `rgba(0,0,0,-0.5)` | `80000000` | `00000000` |
| `rgb(150%,0,0)` | `FF7E0000` | `FFFF0000` |
| `rgb(-50%,0,0)` | `FF800000` | `FF000000` |
| `rgb(256,0,0)` | abgelehnt | abgelehnt |

**Warum das wichtig ist:** Ein vertauschtes Alpha-Byte kann unter 12.2.1 einen fast durchsichtigen statt deckenden Alarmrahmen ergeben. 12.2.2 begrenzt normierte Alpha- und RGB-Prozentkomponenten vor der Byteumwandlung auf 0 bis 1. Numerische RGB-Komponenten ohne Prozentzeichen werden weiterhin als Byte geparst. Die alten Werte sind Beobachtungen dieser Runtime, kein versionsübergreifender Konvertierungsvertrag.

Für anwendungseigene Einstellungen sollten zulässige Werte im Model bzw. beim Einlesen der Konfiguration explizit validiert werden. `Color.TryParse` beantwortet nur die Frage, ob Avalonia eine Farbe erzeugen konnte. Ein gültiger Farbwert ist auch kein Nachweis ausreichenden Kontrasts; wichtige Zustände müssen zusätzlich verständlich beschriftet sein.

[Reproduzierbare Entwicklerdiagnose mit zehn Fällen je Paket](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/color-parse/README.de.md) · [12.2.1 Color.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Color.cs#L371-L435) · [12.2.2 Color.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Color.cs#L371-L442) · [12.2.2 Originaltests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Media/ColorTests.cs#L340-L361). Keine eigene Fenster-, Rendering-, Native- oder vollständige CSS-Prüfung.

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [Border: Measure und Arrange](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Border.cs#L193-L210) · [Decorator: Child und Padding](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Decorator.cs#L11-L25).
