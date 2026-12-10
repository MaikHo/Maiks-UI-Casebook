# Button: Click oder Command?

Nutze Click für Verhalten, das zur View gehört. Nutze Command, wenn die Aktion im ViewModel liegt und die Oberfläche anzeigen soll, ob sie gerade möglich ist.

## Typ und API <!-- casebook:type-and-api -->

Avalonia.Controls.Button erbt von ContentControl und implementiert ICommandSource und IClickableControl. Command und CommandParameter sind Styled Properties. IsPressed ist eine schreibgeschützte Direct Property: Sie zeigt einen Zustand an und löst selbst keine Aktion aus.

## Click kommt vor dem Command <!-- casebook:event-order -->

Click wird an übergeordnete Controls weitergereicht. In Avalonia 12.2.1 löst der Button zunächst Click aus. Markiert ein Handler das Ereignis als behandelt, wird der Command übersprungen. Andernfalls prüft der Button CanExecute mit dem übergebenen Parameter, bevor Execute aufgerufen wird. Ein negatives CanExecute wirkt sich auch darauf aus, ob der Button bedienbar ist.

## Die Aktion nur einmal auslösen <!-- casebook:one-action -->

Der Beispiel-Command ist immer verfügbar. Wenn eine echte Aktion zeitweise gesperrt ist, gib das in CanExecute an und signalisiere Änderungen über CanExecuteChanged. Führe dieselbe Aktion nicht zusätzlich in einem Click-Handler aus.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Im Reiter Button steht zuerst „Not saved“. Klicke einmal auf Save: Der Text wechselt zu „Saved 1 time(s)“. Das Beispiel zählt Klicks und speichert keine Datei. Deshalb braucht es kein separates Model.

## Beispiel: SaveCommand vom ViewModel bis zum Button <!-- casebook:example -->

ViewModel: Der öffentliche SaveCommand ist das Objekt, an das sich der Button bindet. Sein Execute ruft die Methode Save auf. Save erhöht den Zähler und meldet, dass sich Status geändert hat.

{{code path="SaveViewModel.cs"}}

Code der View: Hier entsteht das SaveViewModel und wird als DataContext gesetzt. x:DataType im XAML prüft die Bindings; es erstellt das Objekt nicht.

{{code path="SaveView.axaml.cs"}}

View: Command bindet an SaveCommand und der TextBlock an Status. Kein zusätzlicher Click-Handler nötig: Der Button ruft den Command auf.

{{code path="SaveView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Avalonia 12.2.1: .NET-Build und Linux-Headless-Test. Kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [Button.cs: Typ und Properties](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L36-L96>)
- [Effektiver Aktivierungszustand](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L192-L207>)
- [OnClick: Ereignis und Command](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L352-L379>)
- [Avalonia-Dokumentation: Button](<https://docs.avaloniaui.net/controls/input/buttons/button>)
