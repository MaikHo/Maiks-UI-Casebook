# Button: Click oder Command?

Nutze Click für Verhalten, das zur View gehört. Nutze Command, wenn die Aktion im ViewModel liegt und die Oberfläche anzeigen soll, ob sie gerade möglich ist.

## Typ und API <!-- casebook:type-and-api -->

Avalonia.Controls.Button erbt von ContentControl und implementiert ICommandSource und IClickableControl. Command und CommandParameter sind Styled Properties. IsPressed ist eine schreibgeschützte Direct Property: Sie zeigt einen Zustand an und löst selbst keine Aktion aus.

## Aussehen ändern, Verhalten behalten <!-- casebook:appearance -->

Die Vererbungskette beginnt bei Button → ContentControl → TemplatedControl → Control. Beschriftung, Icon und andere Inhalte gehören in Content; das Theme bestimmt, wie sie erscheinen. Button setzt `:pressed` aus IsPressed und `:flyout-open` aus dem Flyout-Zustand. Benutze diese Pseudoklassen in Styles für visuelles Feedback. Sie lösen selbst keinen Command aus.

## Wann eine Unterklasse sinnvoll ist <!-- casebook:extension -->

Für andere Farben, Inhalte oder Aktionen reichen in der Regel Style, Content oder Command. Erst wenn sich das Verhalten jedes Buttons dieses Typs ändern soll, ist eine Unterklasse mit OnClick sinnvoll. Ein Override ohne base.OnClick übernimmt bewusst die Verantwortung für das ausgelassene Standardverhalten, einschließlich Click-Ereignis, Command, Flyout und Plattformfeedback.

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

## Wenn der Button nichts tut <!-- casebook:command-checks -->

| Was du siehst | Wo du zuerst nachsiehst |
| --- | --- |
| Der Button reagiert, aber `Save` wird nie aufgerufen. | Prüfe in `SaveView.axaml.cs`, ob die angezeigte View das richtige ViewModel als `DataContext` erhält. In `SaveView.axaml` muss `Command` an `SaveCommand` gebunden sein. `x:DataType` allein erzeugt kein ViewModel. |
| Der Button ist deaktiviert oder bleibt nach einer Eingabe deaktiviert. | Prüfe zuerst, ob der Button oder ein übergeordnetes Element deaktiviert ist. Prüfe dann `CanExecute` mit dem tatsächlich gebundenen `CommandParameter`. Wenn sich die Bedingung ändert, muss der Command `CanExecuteChanged` melden. Das Save-Beispiel hat keinen Parameter und liefert immer `true`. |
| Ein `Click`-Handler läuft, der Command aber nicht. | Prüfe, ob ein Handler am Button oder weiter oben `e.Handled = true` setzt. Ein behandeltes Ereignis überspringt in dieser Avalonia-Version den Command. Verschiebe die eigentliche Aktion nicht zusätzlich in den Handler. |
| `Save` läuft, aber „Not saved“ bleibt stehen. | Prüfe, ob `Save` den Zähler erhöht und `PropertyChanged` für `Status` meldet. Der TextBlock bindet `Status`, nicht das private Zählerfeld. |

## Prüfnachweis <!-- casebook:verification -->

Avalonia 12.2.1: Linux-Headless-Test prüft regulären Command und dass ein behandeltes Click-Ereignis ihn nicht nochmals ausführt. Flyout, Fokus, Themes und native Fenster wurden dabei nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Button.cs: Typ und Properties](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L36-L96>)
- [Effektiver Aktivierungszustand](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L192-L207>)
- [OnClick: Ereignis und Command](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L352-L379>)
- [Avalonia-Dokumentation: Button](<https://docs.avaloniaui.net/controls/input/buttons/button>)
- [Button: Pseudoklassen](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L32-L52>)
- [Button: UpdatePseudoClasses](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L723-L729>)
- [ContentControl: Standardtemplate](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs#L18-L59>)
- [Avalonia: Command-Status bei CanExecuteChanged](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L606-L631)
