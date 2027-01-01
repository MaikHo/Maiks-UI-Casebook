# MaskedTextBox: Eingabeformat und fachliche Prüfung trennen

Im Beispiel hat eine Prüfkennung zwei Ziffern, einen Bindestrich und mindestens zwei weitere Ziffern. Eine fünfte Ziffer ist optional. Die Kennung darf trotzdem nicht mit `00-` beginnen. Das ist eine Fachregel dieses Beispiels, keine Einstellung der Maske.

## Eigenschaften und Zustand <!-- casebook:type-and-api -->

Im Avalonia-Control 12.2.1 bedeutet `Mask="00-009"`: `0` ist eine Pflichtziffer, `9` eine optionale Stelle. Der Bindestrich ist fest vorgegeben. `MaskCompleted` prüft die Pflichtstellen; `MaskFull` prüft auch die optionale Stelle. Nach Eingabe von `1234` waren im Headless-Test der angezeigte Text und der gebundene Wert `12-34_` (`_` ist das Standardzeichen für eine leere Stelle). Die Pflichtstellen waren ausgefüllt, aber die Maske war noch nicht voll.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **MaskedTextBox**. Tippe `1234` und klicke **Apply code**. Übernommen wird `12-34`. Ergänze die letzte Ziffer zu `12-345`. Ersetze anschließend die erste Zifferngruppe durch `00`: Das Format ist weiterhin vollständig, doch die angezeigte übernommene Kennung ändert sich nicht. Das Beispiel speichert nichts auf der Festplatte.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**ViewModel:** `Draft` enthält den Text aus dem Eingabefeld. `Apply` entfernt nur unbesetzte Stellen am Ende, prüft das vollständige Format und lehnt den reservierten Präfix ab. Erst dann ändert sich `AcceptedCode`. Ein separates Datenmodell ist für diesen Formularzustand nicht nötig.

{{code path="InspectionCodeViewModel.cs" region="code-state"}}

**View und DataContext:** Die View legt das ViewModel an. Die Schaltfläche ruft dort `Apply` auf, statt im Ereignishandler selbst zu validieren.

{{code path="InspectionCodeView.axaml.cs" region="wire-code"}}

**XAML:** TwoWay-Binding verbindet den sichtbaren Eingabeentwurf mit `Draft`. Die zweite Anzeige bindet dagegen an den übernommenen Wert.

{{code path="InspectionCodeView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Vollständige Maske ist keine ASCII-Kennung <!-- casebook:ascii-identifier -->

Die Maskenzeichen `0` und `9` verwenden im .NET-10.0.15-`MaskedTextProvider` die Prüfung `char.IsDigit`; bei `9` ist zusätzlich ein Leerzeichen zulässig. Die Ziffernzweige prüfen `AsciiOnly` nicht. Das Avalonia-Control 12.2.1 reicht die Einstellung an diesen Provider weiter; die Quelldatei ist in 12.2.2 bytegleich. Unsere Fachkennung ist dagegen absichtlich auf `[0-9]` begrenzt. Das ViewModel übernimmt nicht einfach die Anzeige oder `MaskCompleted`, sondern prüft in `Apply` die eigene Syntax und den reservierten Präfix.

| Aktion im tatsächlichen gebundenen Headless-Beispiel | Text / Draft | MaskCompleted / MaskFull | AcceptedCode |
| --- | --- | --- | --- |
| ASCII-Ausgangswert bereits übernommen | `12-345` | true / true | `12-345` |
| Arabisch-indische Ziffern, AsciiOnly=false, Apply | `١٢-٣٤٥` | true / true | `12-345` |
| Dieselbe Eingabe, AsciiOnly=true, Apply | `١٢-٣٤٥` | true / true | `12-345` |
| Fullwidth-Ziffern, AsciiOnly=true, optional leer, Apply | `１２-３４_` | true / false | `12-345` |
| Wieder gültige ASCII-Kennung, Apply | `23-456` | true / true | `23-456` |

Der Benutzer kann also eine vollständige Maske sehen, ohne eine zulässige Fachkennung eingegeben zu haben. Eine Fachregel für internationale Ziffern wäre eine andere Entscheidung: dafür müssten Speicherung, Vergleich und gegebenenfalls eine ausdrücklich definierte Normalisierung gemeinsam festgelegt werden. Dieses Beispiel normalisiert keine Ziffern.

[Ausführbare Gegenprobe](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs): tatsächliche Texteingabe und Apply-Klick im Fluent-Headless-12.2.1-Beispiel; kein Native-/IME-/Clipboard-/allgemeiner Unicode-/12.2.2-Laufzeitnachweis.

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Headless geprüft: leerer Start, unzulässiger Buchstabe an der ersten Ziffernstelle, Teileingabe, Pflichtstellen ohne optionale Ziffer, vollständige Maske und Zurückweisung einer formal vollständigen Kennung mit reserviertem Präfix. Einfügen aus der Zwischenablage, IME, native Desktopfenster und Screenreader sind nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: MaskedTextBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MaskedTextBox.cs)
- [Avalonia-Dokumentation: MaskedTextBox](https://docs.avaloniaui.net/controls/input/text-input/maskedtextbox)

- [.NET 10.0.15: MaskedTextProvider.cs](https://github.com/dotnet/runtime/blob/v10.0.15/src/libraries/System.ComponentModel.TypeConverter/src/System/ComponentModel/MaskedTextProvider.cs)
- [Avalonia 12.2.2: MaskedTextBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Controls/MaskedTextBox.cs)
