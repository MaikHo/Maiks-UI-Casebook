# SelectableTextBlock: Diagnosetext markieren und kopieren

Eine Diagnose soll sich kopieren lassen, ohne dass jemand den angezeigten Text im Fenster versehentlich überschreibt. Dafür reicht ein `SelectableTextBlock`: Anders als ein normales `TextBlock` unterstützt er die Textauswahl. Er ist aber kein Eingabefeld wie eine `TextBox`.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **SelectableTextBlock**. Markiere in „Preview abc-017: Ready“ nur die Kennung `abc-017`. Darunter steht dann „Selected: abc-017“. Nutze das Kopierkürzel deiner Plattform. Ohne Auswahl gibt es nichts zu kopieren; der angezeigte Diagnosetext bleibt unverändert.

## So hängen die beiden Elemente zusammen <!-- casebook:example -->

`Program.cs` fügt `DiagnosticTextView` als Reiter ein. `DiagnosticTextView.axaml.cs` lädt die Ansicht; der Beispieldiagnosetext steht direkt im XAML. Der erste Ausschnitt zeigt die Ausgabe. Das Control verwaltet die Auswahl selbst und stellt den gerade markierten Text als schreibgeschütztes `SelectedText` bereit.

{{code path="DiagnosticTextView.axaml" region="diagnostic-text"}}

Der zweite Ausschnitt steht im selben `StackPanel`. Sein Binding liest `SelectedText` direkt vom Element `DiagnosticLine`; es schreibt nichts zurück und braucht deshalb weder ein Model noch ein ViewModel. Werden die Ausschnitte übernommen, muss der Elementname in beiden übereinstimmen. Für allgemeine Binding-Grundlagen siehe [Binding](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/).

{{code path="DiagnosticTextView.axaml" region="selected-text"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Linux Headless prüft Fokus, Strg+A, die sichtbare Rückmeldung zur Teilauswahl, genau eine Kopieranforderung für die Auswahl und keine weitere bei leerer Auswahl. Dabei bleibt die Originalzeile unverändert. Der Test fängt das Kopierereignis ab; er prüft nicht die native Zwischenablage. Zeigerauswahl, plattformspezifische Kürzel und Screenreader sind nicht nativ getestet.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: SelectableTextBlock.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SelectableTextBlock.cs)
- [Offizielle Anleitung](https://docs.avaloniaui.net/controls/data-display/text-display/selectabletextblock)
