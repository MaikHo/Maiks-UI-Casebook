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

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Headless geprüft: leerer Start, unzulässiger Buchstabe an der ersten Ziffernstelle, Teileingabe, Pflichtstellen ohne optionale Ziffer, vollständige Maske und Zurückweisung einer formal vollständigen Kennung mit reserviertem Präfix. Einfügen aus der Zwischenablage, IME, native Desktopfenster und Screenreader sind nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: MaskedTextBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MaskedTextBox.cs)
- [Avalonia-Dokumentation: MaskedTextBox](https://docs.avaloniaui.net/controls/input/text-input/maskedtextbox)
