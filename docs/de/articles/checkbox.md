# CheckBox: Ja, Nein oder noch nicht entschieden

Mit einer CheckBox kannst du eine Auswahl treffen. Gib ihr nur dann einen dritten Zustand, wenn „noch nicht entschieden“ etwas anderes bedeutet als „Nein“.

## Typ und Eigenschaften <!-- casebook:type-and-api -->

In Avalonia 12.2.1 erbt `CheckBox` von `ToggleButton`. `IsChecked` hat den Typ `bool?`: `true` steht für ein gesetztes Häkchen, `false` für kein Häkchen und `null` für den unbestimmten Zustand. Mit `IsThreeState="True"` ist die Klickfolge ab „Nein“ in dieser Version **Nein → Ja → Unentschieden → Nein**. Diese Reihenfolge steht im gepinnten Quellcode von `ToggleButton.Toggle()`; der allgemeine Leitfaden nennt eine andere Reihenfolge. Ohne `IsThreeState` wechselt ein Klick nur zwischen Ja und Nein. Für eine Einstellung, die direkt ein- oder ausgeschaltet wird, passt eher ein [ToggleSwitch](https://maikho.github.io/Maiks-UI-Casebook/de/controls/toggle-switch/).

## Ausprobieren <!-- casebook:expected-result -->

Starte im Repository `dotnet run --project examples/control-basics` und öffne **CheckBox**. Die Entwurfsauswahl beginnt mit „Nein“. Klicke dreimal darauf und beobachte den englischen Statustext. Die zweite CheckBox wechselt nur zwischen ein und aus. Sie filtert keine echten Daten.

## Die drei Dateien in Lesereihenfolge <!-- casebook:example -->

**ViewModel:** `IncludeDraft` hält die Entscheidung. `DecisionText` erklärt sie in Worten, damit du nicht nur das Häkchen deuten musst. Ändert sich die Entscheidung, meldet das ViewModel beide Eigenschaften. Ein separates Model ist für diesen kleinen Zustand nicht nötig.

{{code path="ReviewChoiceViewModel.cs"}}

**View und DataContext:** Die View erstellt das ViewModel und weist es dem `DataContext` zu. Auf dieser Instanz sucht das Binding nach den Eigenschaften.

{{code path="ReviewChoiceView.axaml.cs"}}

**XAML:** Durch `TwoWay` gelangen Klicks ins ViewModel. Änderungen im ViewModel werden auch in der View sichtbar. `x:DataType` ermöglicht die Prüfung der Bindings beim Build, erzeugt aber keine Instanz. Die zweite CheckBox bleibt bewusst ohne Binding.

{{code path="ReviewChoiceView.axaml"}}

[Vollständiges Projekt und Startbefehl](../../../examples/control-basics/README.de.md)

## Binärer Klickzyklus ist keine Wertvalidierung <!-- casebook:binary-null -->

`IsThreeState` steuert in 12.2.1 nur den Wechsel beim Klick. Es ist keine Regel, die einen bereits gesetzten oder gebundenen `bool?`-Wert automatisch auf `false` korrigiert. Die beiden Originaldateien `CheckBox.cs` und `ToggleButton.cs` sind zwischen 12.2.1 und 12.2.2 bytegleich. Die folgende Laufzeitprobe verwendet ausschließlich 12.2.1.

| Aktion im Headless-Test | Wert in Control und ViewModel | Pseudoklasse / Änderung |
| --- | --- | --- |
| Ausgangszustand unentschieden | `null` | `:indeterminate` |
| `IsThreeState = false` | `null` | Kein neues `IsCheckedChanged` |
| Erster Klick | `false` | `:unchecked`, 1 Änderung |
| Zweiter Klick | `true` | `:checked`, 2 Änderungen |
| Dritter Klick | `false` | 3 Änderungen |
| ViewModel setzt wieder `null` | `null` | `:indeterminate`, 4 Änderungen |
| `IsThreeState = true` | `null` | Keine weitere Änderung |

Wenn fachlich kein unbestimmter Wert zulässig ist, verwende eine passende nicht-nullbare Eigenschaft im ViewModel oder eine ausdrückliche Validierung beziehungsweise Umstellung des Zustands. Verlasse dich nicht auf die Einstellung des Controls. Der Test zählt das geroutete `IsCheckedChanged` am Control, nicht fachliche Speichervorgänge oder native Accessibility-Ereignisse.

## Was der Test abdeckt <!-- casebook:verification -->

Der Headless-Test klickt beide Controls in der echten View. Er prüft die Zustände und das Binding in beide Richtungen. Er prüft weder ein natives Fenster noch die Ausgabe eines Screenreaders. Das Beispiel ist unter MIT lizenziert und benötigt keine neuen Abhängigkeiten oder Assets.

## Quellen <!-- casebook:sources -->

- [CheckBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/CheckBox.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
- [CheckBox.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/CheckBox.cs)
- [ToggleButton.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ToggleButton.cs)
- [Avalonia-Leitfaden: CheckBox](https://docs.avaloniaui.net/controls/input/selectors/checkbox)
