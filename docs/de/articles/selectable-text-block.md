# SelectableTextBlock: Diagnosetext markieren und kopieren

Eine Diagnose soll sich kopieren lassen, ohne dass jemand den angezeigten Text im Fenster versehentlich überschreibt. Dafür reicht ein `SelectableTextBlock`: Anders als ein einfacher `TextBlock` unterstützt er die Textauswahl. Er ist aber kein Eingabefeld wie eine `TextBox`.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **SelectableTextBlock**. Markiere in „Preview abc-017: Ready“ nur die Kennung `abc-017`. Darunter steht dann „Selected: abc-017“. Nutze das Kopierkürzel deiner Plattform. Ohne Auswahl gibt es nichts zu kopieren; der angezeigte Diagnosetext bleibt unverändert.

## So hängen die beiden Elemente zusammen <!-- casebook:example -->

`Program.cs` fügt `DiagnosticTextView` als Reiter ein. `DiagnosticTextView.axaml.cs` lädt die Ansicht; der Beispieldiagnosetext steht direkt im XAML. Der erste Ausschnitt zeigt die Ausgabe. Das Control verwaltet die Auswahl selbst und stellt den gerade markierten Text als schreibgeschütztes `SelectedText` bereit.

{{code path="DiagnosticTextView.axaml" region="diagnostic-text"}}

Der zweite Ausschnitt steht im selben `StackPanel`. Sein Binding liest `SelectedText` direkt vom Element `DiagnosticLine`; es schreibt nichts zurück und braucht deshalb weder ein Model noch ein ViewModel. Werden die Ausschnitte übernommen, muss der Elementname in beiden übereinstimmen.

{{code path="DiagnosticTextView.axaml" region="selected-text"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Linux Headless prüft Fokus, Strg+A, die sichtbare Rückmeldung zur Teilauswahl, genau eine Kopieranforderung für die Auswahl und keine weitere bei leerer Auswahl. Dabei bleibt die Originalzeile unverändert. Der Test fängt das Kopierereignis ab; er prüft nicht die native Zwischenablage. Zeigerauswahl, plattformspezifische Kürzel und Screenreader sind nicht nativ getestet.

## Auswahlpositionen beim Textwechsel <!-- casebook:selection-after-text-change -->

Eine Auswahl ist ein numerisches Paar von UTF-16-Positionen, keine Kennung des ursprünglich markierten Diagnoseeintrags. Vertauschte Endpunkte markieren denselben Bereich. Wenn sich der Text ändert, kann dadurch eine andere Kennung ausgewählt werden, obwohl niemand erneut markiert hat.

Der tatsächliche Test erweitert die vorhandene Ansicht und liest auch die gebundene Rückmeldung unter dem Diagnosetext. Die Zahl der abgefangenen Kopieranforderungen ist kumulativ; sie beginnt nach dem ursprünglichen Beispiel bei eins.

| Schritt | Start/Ende | SelectedText | CanCopy | Kopieranforderungen |
| --- | --- | --- | --- | --- |
| Rückwärts markieren | 15/8 | abc-017 | true | 2 |
| Gleich langer Ersatz | 15/8 | xyz-999 | true | 3 |
| Text „Short“ | 5/5 | leer | false | 3 |
| Ursprünglicher Text | 15/8 | abc-017 | true | 4 |
| Beide Endpunkte auf 0 setzen | 0/0 | leer | false | 4 |
| Neuer Text nach Reset | 0/0 | leer | false | 4 |

In der geprüften Version erzwingt die Textänderung eine erneute Coercion der Endpunkte. Der kürzere Text klemmt die wirksamen Werte; der ursprüngliche Basiswert kann bei längerem Text erneut wirksam werden. Das Kopierereignis allein bestätigt keinen Eintrag in der Zwischenablage. Bei einem Wechsel des fachlichen Diagnoseobjekts setze die Auswahl bewusst zurück oder ermittle den neuen Bereich anhand der neuen Daten. Das Beispiel prüft explizit beide auf null gesetzten Endpunkte vor einem weiteren Textwechsel; es verspricht keine atomare Aktualisierung für alle möglichen Bindings.

[Reproduzierbare Assertions im Headless-Test](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs). Locked Fluent Headless unter Avalonia 12.2.1; die Originaldatei SelectableTextBlock.cs ist in 12.2.2 bytegleich; die TextBox-Datei unterscheidet sich, aber die verwendete Methode CoerceCaretIndex ist identisch. Keine native Zwischenablage, IME-, Pixel-, Unicode-Graphem- oder 12.2.2-Laufzeitprüfung.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: SelectableTextBlock.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SelectableTextBlock.cs)
- [Offizielle Anleitung](https://docs.avaloniaui.net/controls/data-display/text-display/selectabletextblock)
- [Avalonia 12.2.2: SelectableTextBlock.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/SelectableTextBlock.cs)
- [Avalonia 12.2.1: TextBox.cs (CoerceCaretIndex)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs)
- [Avalonia 12.2.2: TextBox.cs (CoerceCaretIndex)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs)
