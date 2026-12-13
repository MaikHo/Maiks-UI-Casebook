# ToggleButton: Zwei- und Dreizustand unterscheiden

Zwei Schaltflächen starten bei `false`. Eine wechselt nur zwischen ein und aus, die andere kennt zusätzlich einen unbestimmten Zustand.

## Welche Eigenschaft macht was? <!-- casebook:type-and-api -->

`IsChecked` ist ein nullable Boolean: `true`, `false` oder `null`. Mit `IsThreeState="True"` durchläuft die Bedienung ab `false` die Folge `true → null → false`. Ohne Dreizustand bleibt es ab `false` bei `true → false`. Ein unbestimmter UI-Zustand ist keine fachliche Entscheidung.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ToggleButton**. Klicke jede Schaltfläche mehrfach. Welche Darstellung zu den drei Werten gehört, bestimmt das verwendete Theme.

## Wo gehört welcher Ausschnitt hin? <!-- casebook:example -->

Die anfänglichen Werte und Beschriftungen stehen in `ToggleStatesView.axaml`. Die Controls halten ihre Werte hier selbst; es gibt bewusst kein ViewModel und keinen DataContext.

{{code path="ToggleStatesView.axaml" region="toggle-states"}}

Der Konstruktor in `ToggleStatesView.axaml.cs` lädt das XAML. Der Starter erzeugt die View beim Aufbau der Reiter. Wenn die Auswahl außerhalb der View gebraucht wird, binde `IsChecked` an die passende Eigenschaft.

{{code path="ToggleStatesView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Linux-Headless-Test prüft beide Folgen per Klick. Die Darstellung des unbestimmten Zustands, native Tastaturbedienung, Touch und Screenreader sind nicht geprüft.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [ToggleButton](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ToggleButton.cs).
