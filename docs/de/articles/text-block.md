# TextBlock: Textumbruch und Ellipse bei begrenzter Breite

Eine Statuszeile enthält mehr Text, als in einen kleinen Bereich passt. Mit `TextBlock` kannst du entscheiden, ob sie mehrere Zeilen belegt oder eine gekürzte Darstellung erhält. Der vollständige String bleibt in beiden Fällen erhalten.

## Welche Eigenschaft wofür? <!-- casebook:type-and-api -->

| Einstellung | Verhalten |
| --- | --- |
| `TextWrapping="NoWrap"` | Kein automatischer Zeilenumbruch. Ohne Kürzung kann Text über die verfügbare Breite hinausreichen. |
| `TextWrapping="Wrap"` | Text wird an der verfügbaren Zeilenbreite umgebrochen. |
| `TextTrimming="CharacterEllipsis"` | Bei Bedarf wird die Layoutzeile an einer Zeichengrenze mit Auslassungszeichen gekürzt. |

Die verfügbare Breite muss begrenzt sein. Ein horizontaler StackPanel kann ein Kind in Stapelrichtung mit unbegrenzter Breite messen; dort allein erzwingt `TextWrapping` noch keinen Umbruch. Gib dem Layout beispielsweise eine feste Breite, eine passende Grid-Spalte oder ein `MaxWidth`. Auch Padding verringert die für Text verfügbare Breite.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **TextBlock**. Die beiden Statusanzeigen verwenden denselben Text und je 140 Layouteinheiten Breite. Die erste Anzeige bricht um, die zweite bleibt einzeilig und zeigt eine Ellipse. Vergrößere beide Breiten im XAML und das Fenster: Bei ausreichend Platz passt der Text in beide Zeilen vollständig.

## Wo gehören die Ausschnitte hin? <!-- casebook:example -->

In `TextWidthView.axaml` steht der vollständige Beispieltext am ersten TextBlock. Die zweite Anzeige liest dessen `Text` über eine ElementName-Bindung. Damit demonstriert das Beispiel zwei Layouts derselben Daten, ohne einen künstlichen ViewModel zu benötigen.

{{code path="TextWidthView.axaml" region="text-width"}}

`TextWidthView.axaml.cs` lädt die View. `Program.cs` erzeugt diese als Inhalt des Reiters **TextBlock**. In einer eigenen Anwendung kann die Quelle stattdessen eine String-Eigenschaft im ViewModel sein.

{{code path="TextWidthView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Linux-Headless-Prüfung mit Avalonia 12.2.1 untersucht `TextLayout.TextLines` und `HasCollapsed` bei 140 und 800 Layouteinheiten. Sie vergleicht außerdem beide `Text`-Eigenschaften mit dem ursprünglichen String. Ein größeres Fenster ist für den breiten Zustand Teil der Testanordnung. Dies ist ein Nachweis des Layouts, keine native Pixel-, Schrift-, Screenreader- oder Kopierprüfung. Für auswählbaren Diagnosetext nutze [SelectableTextBlock](https://maikho.github.io/Maiks-UI-Casebook/de/controls/selectable-text-block/); für Eingabe [TextBox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/text-box/).

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [TextBlock](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBlock.cs) (MeasureOverride, ArrangeOverride, Padding) · [TextLayout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/TextFormatting/TextLayout.cs) (Zeilenerzeugung und Kürzung) · [StackPanel](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/StackPanel.cs) (MeasureOverride).
