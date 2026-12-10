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

## Prüfnachweis <!-- casebook:verification -->

Die Headless-Probe prüft Startzustand, Klick in beide Zustände und Änderungen vom ViewModel zurück zur View. Kein Nachweis für native Fenster, Drag-Gesten, alternative Themes oder Screenreader.

## Quellen <!-- casebook:sources -->

- [ToggleSwitch.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ToggleSwitch.cs)
- [ToggleButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs)
