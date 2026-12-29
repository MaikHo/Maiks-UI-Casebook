# ToggleSwitch: einen Zustand ein- und ausschalten

Nutze einen ToggleSwitch für eine Einstellung, die unmittelbar im Fenster wirken soll. Wenn ein Klick ausdrücklich speichern oder veröffentlichen soll, gib dieser Aktion einen eigenen Button.

## Typ und Zustände <!-- casebook:type-and-api -->

ToggleSwitch erbt in Avalonia 12.2.1 von ToggleButton. Die geerbte Eigenschaft `IsChecked` ist ein `bool?`. Beim Aktivieren durch Klicken wechselt der Standard mit `IsThreeState="False"` zwischen Aus und Ein. Aktivierst du den dritten Zustand, schaltet der geerbte Klickpfad von Aus zu Ein, dann zu unbestimmt (`null`) und zurück zu Aus. Führe diesen Zustand nur ein, wenn er fachlich etwas bedeutet.

`:checked`, `:unchecked` und `:indeterminate` kennzeichnen diese Zustände für Styles. `OnContent` und `OffContent` beschriften Ein und Aus; sie sind nicht die Datenquelle. Andere Beschriftungen brauchen kein neues ControlTemplate. Die Verweise unten beziehen sich auf den geprüften Quellstand; ein eigenes Theme kann die sichtbare Darstellung ändern.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Öffne im Beispiel den Reiter **ToggleSwitch**. Schalte die Vorschau ein und wieder aus. Die Zeile darunter zeigt den Zustand in diesem Fenster. Das Beispiel speichert weder eine Datei noch eine Einstellung, und nach einem Neustart beginnt es wieder bei Aus.

## Beispiel: Zustand und Anzeige verbinden <!-- casebook:example -->

**ViewModel:** `PreviewEnabled` enthält den Zustand. Bei einer Änderung meldet das ViewModel auch `Status`. Ein separates Model ist für diesen einen Wert nicht nötig.

{{code path="PreviewSwitchViewModel.cs"}}

**Code der View:** Erst hier entsteht das ViewModel und wird zum `DataContext`. `x:DataType` im XAML prüft die Bindings; es erstellt kein Objekt.

{{code path="PreviewSwitchView.axaml.cs"}}

**View:** Das TwoWay-Binding liest und schreibt `PreviewEnabled`. Die Textzeile darunter liest nur `Status`. Wenn sich die Beschriftung des Schalters ändert, folgt daraus keine Dateispeicherung.

{{code path="PreviewSwitchView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Typische Fehler <!-- casebook:diagnosis -->

Springt der Schalter nach einem Klick zurück oder ändert sich nur sein Aussehen? Prüfe den tatsächlichen `DataContext`, den Setter und das TwoWay-Binding. Stimmt der Wert, aber der Text bleibt alt? Prüfe, ob das ViewModel auch die Änderung von `Status` meldet.

## Zustand und Knobposition getrennt prüfen <!-- casebook:reentrant-ischecked -->

Ein Schalter kann fachlich wieder auf Aus stehen, während der bewegliche Knopf (Knob) noch Ein anzeigt. Unterscheide daher:

- den ViewModel-Wert `PreviewEnabled` und das tatsächlich gebundene `IsChecked`,
- die Pseudoklasse, die Styles auswählt,
- die Position des Knobs im Template und einen eventuell noch laufenden Übergang.

In [Avalonia 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToggleSwitch.cs#L28-L46) übergibt der `IsChecked`-ClassHandler den neuen Wert **dieses Änderungsereignisses** an die Knobposition. Ein Handler für `IsCheckedChanged` kann aber während dieser Verarbeitung `IsChecked` erneut ändern (Reentranz). Der [ToggleButton](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ToggleButton.cs#L130-L148) setzt Pseudoklassen und löst das Routed Event aus. Beispielsweise kann eine Abweisung im Handler den Wert noch vor dem Ende der ursprünglichen Änderungsverarbeitung auf Aus zurücksetzen. Der äußere ClassHandler kann in 12.2.1 trotzdem mit seinem ursprünglichen Ein-Wert die Knobposition aktualisieren.

[Ab 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ToggleSwitch.cs#L28-L46) liest der ClassHandler stattdessen den dann **aktuellen** `IsChecked`-Wert. [Upstream-Regressionsprüfungen #22839](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/ToggleSwitchTests.cs#L12-L72) prüfen normale Wechsel, das Rückgängigmachen in beide Richtungen und das Rückgängigmachen eines Clicks mit `SetCurrentValue`. `Canvas.Left` des beweglichen Template-Parts wird separat vom logischen Zustand geprüft. Das ist eine konkrete Korrektur des Frameworks, nicht automatisch ein Fehler im ViewModel oder ein Versprechen für alle eigenen Themes.

Für eine fachlich bestätigungspflichtige Einstellung (zum Beispiel eine Anlagenfunktion) empfiehlt sich weiterhin der explizite Button mit getrenntem Entwurfs- und bestätigtem Zustand. Verwende nicht einen rekursiv zurücksetzenden UI-Event-Handler als Domänenprüfung. Wenn eine direkte Zwei-Wege-Bindung gewünscht ist, prüfe Zustandswert und Benachrichtigung unabhängig von der Optik. Für eine eigene Layout-Diagnose erst den Übergang ablaufen lassen oder im Test deaktivieren. Die [Fluent-Vorlage in 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/ToggleSwitch.xaml) nutzt eine `Canvas.Left`-Transition; die Knob-Geometrie gehört zur View, nicht ins ViewModel. Das bisherige Vorschau-Beispiel bleibt unverändert, es enthält keinen rücksetzenden Event-Handler.

**Tatsächliche Diagnose in 12.2.1:** Führe im Repository-Stamm `dotnet run --project tests/control-basics-headless --configuration Release -- --toggle-switch-reentrancy` aus. Die Option erstellt einen separaten ungebundenen Fluent-ToggleSwitch mit deaktivierter Transition, setzt Ein, und ein einmalig bedingter Handler setzt Aus zurück. Auf Linux mit .NET SDK 10.0.404 beobachteten wir `State=False; Unchecked=True; Left=20; Travel=20`. Der Knob steht damit auf der Ein-Position, obwohl Wert und Pseudoklasse Aus melden. Die Diagnose behauptet nicht, dass die sichtbaren Pixel jedes Themes identisch sind; ihr Soll ist der logische Rückwechsel, die Geometrie wird bewusst als Befund ausgegeben. Kein produktives Event-Handler-Muster.

## Prüfnachweis <!-- casebook:verification -->

Die Headless-Probe unter Avalonia 12.2.1 prüft Startzustand, Klick in beide Zustände und Änderungen vom ViewModel zurück zur View. Bei deaktivierter Knob-Transition im Test werden für diese fünf Schritte auch die Pseudoklasse und die tatsächliche `Canvas.Left`-Position des Fluent-Template-Parts geprüft (Aus 0, Ein Breite von `PART_SwitchKnob`). Die neuen 12.2.2-Regressionsprüfungen wurden im Casebook nicht selbst ausgeführt. Kein Nachweis für native Fenster, Animationsdauer, Drag-Gesten, alternative Themes oder Screenreader.

## Quellen <!-- casebook:sources -->

- [ToggleSwitch.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToggleSwitch.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
