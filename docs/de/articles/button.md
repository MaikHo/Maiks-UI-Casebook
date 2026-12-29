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

## Pointer Capture und Hover unterscheiden <!-- casebook:pointer-capture -->

Ein gedrückter Button kann Pointer-Ereignisse weiterhin erhalten, wenn der Zeiger den Bereich verlässt. `e.Pointer.Captured` gibt das Element an, das den Pointer eingefangen hat. Der Hit-Test ermittelt dagegen, welches sichtbare Element am Zeigerpunkt liegt. `IsPointerOver` ist der daraus berechnete Zustand; `IsPressed` und der ausgeführte Command sind nochmals andere Dinge.

In 12.2.1 löscht die Pointer-Over-Logik beim eingefangenen Pointer den Zustand, sobald Hit-Test-Element und eingefangenes Element nicht genau dasselbe Objekt sind. Bei einem Button mit mehreren Template-Teilen kann das passieren, obwohl der Mauszeiger den Button gar nicht verlassen hat.

Ab 12.2.2 (Korrektur #22657) bleibt der nächste gemeinsame **visuelle** Vorfahr von Hit und eingefangenem Element samt seiner Input-Vorfahren Pointer-Over. Ohne Capture gilt weiterhin der normale Hit-Test. Beispiel eines gedachten visuellen Baums: Ein gemeinsames Panel enthält den eingefangenen Border A mit Text A und einen zweiten Border B. Bei aktiver Capture auf A ergibt sich:

| Hit-Test-Element | Effektives Pointer-Over-Element in 12.2.2 |
| --- | --- |
| A selbst oder ein Kind von A | A; das Kind wird nicht zusätzlich als Pointer-Over markiert. |
| Gemeinsames Panel | Panel; A ist nicht mehr Pointer-Over. |
| B in der anderen Verzweigung | Panel; weder A noch B reagiert als Pointer-Over. |
| Kein Hit oder ein Element in einem anderen visuellen Root | Kein Pointer-Over-Element. |

Das ist kein Wechsel der Capture. Der Cursor folgt während der Capture weiterhin dem eingefangenen Element; beim Freigeben folgt er dem aktuellen Pointer-Over-Element, auch wenn dieses unverändert bleibt. Wird lediglich der Style anders, darfst du daraus nicht auf einen ausgeführten oder abgebrochenen Command schließen.

Bei eigener Drag-Logik: Verfolge den eingefangenen Pointer und beende bzw. verwerfe den Entwurf passend zu `PointerReleased` oder `PointerCaptureLost`. Ein `PointerExited` oder ein falsches `IsPointerOver` allein ist kein Nachweis dafür, dass der Drag beendet wurde. Vor einer fachlichen Übernahme müssen die dafür vorgesehenen Bedingungen separat erfüllt sein. Siehe auch [Slider: Pointer Capture beim Ziehen](https://maikho.github.io/Maiks-UI-Casebook/de/controls/slider/#pointer-drag).

Wenn ein Button eine externe Adresse automatisch öffnen soll, siehe [HyperlinkButton: Click und Launcher unterscheiden](https://maikho.github.io/Maiks-UI-Casebook/de/controls/hyperlink-button/#click-vs-launch).

## Prüfnachweis <!-- casebook:verification -->

Avalonia 12.2.1: Linux-Headless-Test prüft regulären Command und dass ein behandeltes Click-Ereignis ihn nicht nochmals ausführt. Flyout, Fokus, Themes und native Fenster wurden dabei nicht geprüft.

Zusätzlicher Versionsbefund: Originalquellcode 12.2.1/12.2.2 und Originaltests #22657 verglichen; diese Pointer-Capture-Fälle wurden nicht selbst auf 12.2.2 oder nativ ausgeführt. Die Versionsbeschreibung ist nicht Teil des bestehenden 12.2.1-Beispieltests.

## Quellen <!-- casebook:sources -->

- [Button.cs: Typ und Properties](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L36-L96>)
- [Effektiver Aktivierungszustand](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L192-L207>)
- [OnClick: Ereignis und Command](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L352-L379>)
- [Avalonia-Dokumentation: Button](<https://docs.avaloniaui.net/controls/input/buttons/button>)
- [Button: Pseudoklassen](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L32-L52>)
- [Button: UpdatePseudoClasses](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L723-L729>)
- [ContentControl: Standardtemplate](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs#L18-L59>)
- [Avalonia: Command-Status bei CanExecuteChanged](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L606-L631)

- [Pointer-Over-Logik 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L121-L124)
- [Pointer-Over-Logik 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L122-L136)
- [Original-Headless-Tests: Button und Slider](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/InputTests.cs#L72-L171)
- [Vorfahren und getrennte Roots: Originaltests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Input/PointerOverTests.cs#L122-L272)
- [Cursorwechsel nach Capture-Freigabe](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/PresentationSourceTests.cs#L276-L331)
- [IPointer: Capture und Captured](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/IPointer.cs#L21-L39)
- [InputElement: PointerReleased und PointerCaptureLost](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/InputElement.cs#L389-L413)
