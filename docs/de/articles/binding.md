# Binding: Vom Textfeld ins ViewModel und zurück

Beim Tippen soll sich ein Gruß ändern. Das Beispiel zeigt, wo Avalonia den Namen sucht, wann er im ViewModel ankommt und warum sich auch der zweite Text aktualisiert.

## Wer liest und wer schreibt? <!-- casebook:source-target -->

Das Textfeld ist das Binding-Ziel, Name im ViewModel ist die Quelle. TwoWay lässt Änderungen in beide Richtungen laufen. Die Grußzeile liest Greeting mit OneWay, weil sie nichts zurückschreibt.

## DataContext und x:DataType sind nicht dasselbe <!-- casebook:data-context -->

Der DataContext ist das Objekt zur Laufzeit. Hier erzeugt NameView.axaml.cs ein NameViewModel und setzt es als DataContext der View. x:DataType teilt dem Compiler nur mit, auf welchem Typ er die Property-Namen prüfen soll.

## DataContext: null setzen oder Vererbung wiederherstellen <!-- casebook:context-null-clear -->

Ein Kind ohne eigenen DataContext übernimmt normalerweise das Objekt seines Vererbungs-Parents. Ein **lokal gesetztes** `DataContext = null` ist dagegen ein wirksamer Wert. Es bedeutet nicht, dass das Control wieder nach dem Objekt im Parent suchen soll. Auch ein späterer Wechsel des Parent-DataContext hebt den lokalen Override nicht auf. Erst `ClearValue(StyledElement.DataContextProperty)` entfernt diesen Override; im einfachen Parent-Kind-Baum gilt danach der **aktuelle** geerbte Wert. Styles oder andere verbleibende Wertquellen können den effektiven Wert ebenfalls beeinflussen.

So lässt sich eine vermeintlich leere Anzeige unterscheiden: Gibt es ein Quellobjekt, dessen Property gerade null ist, oder kann der Binding-Pfad gar nicht ausgewertet werden? Das vorhandene NameViewModel besitzt eine nullable Name-Property. Die eigene OneWay-Headless-Probe bindet einen TextBlock in einem Border an Name. Der StackPanel-Parent stellt das erste Objekt bereit; der Border kann einen eigenen Kontext setzen. Das Binding ist absichtlich mit beiden Ersatztexten konfiguriert.

| Aktion im Prüffall | Tatsächliche Anzeige |
| --- | --- |
| Border ohne lokalen Kontext, Parent Name = First | First |
| Border mit eigenem NameViewModel, Name = null | No name (TargetNullValue) |
| Dieses lokale Name ändert sich auf Local | Local |
| Border.DataContext = null | No source (FallbackValue) |
| Parent ersetzt sein Objekt durch Name = Second | No source |
| Border.ClearValue(StyledElement.DataContextProperty) | Second |
| Name des neuen Parent-Objekts ändert sich | Current changed |

`FallbackValue` wird in diesem Fall verwendet, weil der Pfad Name ohne Quellobjekt keinen Wert liefert. `TargetNullValue` ersetzt dagegen das tatsächlich gelesene null. Eine Zuweisung von null an den DataContext kann daher gewollt sein. Wenn ein UserControl seine Elternbindung versehentlich überschreibt, prüfe zuerst die effektive Quellinstanz statt wahllos Ersatztexte zu setzen. Eine fehlende Property oder ein Konvertierungsfehler kann ebenfalls FallbackValue auslösen; die Ersatztexte selbst sind kein vollständiger Diagnosebeweis. Die Probe ändert keine Modellwerte durch das OneWay-Binding und trifft keine Aussage über explizite Source-Bindings, TwoWay-Quellupdates oder andere Vererbungsbäume.

## Warum sich der zweite Text ändert <!-- casebook:notify -->

PropertyChanged als UpdateSourceTrigger schreibt beim Ändern des Textfelds in Name, nicht erst beim Verlassen des Felds. Der Setter meldet Name und Greeting getrennt. Würde er nur Name melden, wüsste die Grußzeile nicht, dass ihr abgeleiteter Text neu gelesen werden muss.

## Änderungszeitpunkt und UI-Thread trennen <!-- casebook:update-thread -->

UpdateSourceTrigger bestimmt den Zeitpunkt der Übernahme, nicht den Thread. Die BindingExpression behandelt PropertyChanged und LostFocus getrennt. Im Beispiel wird die Name-Property sofort beim Tippen geändert. Rechenarbeit darf im Hintergrund laufen; für direkte Zugriffe auf Controls das Ergebnis über Dispatcher.UIThread zurück an die UI geben. Post stellt die Aktion in die Warteschlange und wartet nicht auf ihre Ausführung. Daraus folgt keine pauschale Garantie für Ereignisse auf fremden Threads oder alle Binding-Varianten.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Im Reiter Binding steht zuerst Guest im Feld und Hello, Guest! darunter. Ersetze Guest durch Ada: Noch während das Feld den Fokus hat, steht darunter Hello, Ada!. Wenn das Feld leer ist, erscheint Enter a name. Es werden keine Daten gespeichert.

## Beispiel: Textfeld und Gruß verdrahten <!-- casebook:example -->

ViewModel: Name ist der bearbeitbare Zustand. Greeting wird daraus berechnet. Der Setter informiert beide Bindings über Änderungen; ein eigenes Datenmodell ist für dieses Beispiel nicht nötig.

{{code path="NameViewModel.cs"}}

Code der View: Lädt das XAML und erzeugt das Objekt, an das sich die Steuerelemente binden.

{{code path="NameView.axaml.cs"}}

View: Das Textfeld bearbeitet Name. Die Grußzeile liest Greeting. Die unterschiedlichen Binding-Modi sind bewusst ausgeschrieben.

{{code path="NameView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Geprüft mit Avalonia 12.2.1: .NET-Build und Linux-Headless-Eingabe ohne Fokuswechsel, Update aus dem ViewModel und leeres Feld. Separater Headless-Fall: Ein direkter Control-Zugriff vom Worker wird abgewiesen; eine über den Dispatcher eingereihte Aktualisierung wird auf dem UI-Thread übernommen. Kein nativer Fenstertest.

Der zusätzliche Linux-Headless-Prüffall mit Avalonia 12.2.1 nutzt das vorhandene NameViewModel und kontrollierte Parent-/Child-Controls; die sieben oben aufgeführten Anzeigezustände sowie das Abkoppeln alter Quellen sind tatsächlich geprüft. [Prüfprogramm und vollständige Assertions](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs). Keine Änderung am ausgelieferten Beispiel, kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [Avalonia: Data binding syntax](<https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax>)
- [Avalonia: Compiled bindings](<https://docs.avaloniaui.net/docs/data-binding/compiled-bindings>)
- [BindingExpression: UpdateSourceTrigger](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L378-L426>)
- [AvaloniaObject: Thread-Zugriff](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L114-L148>)
- [Dispatcher.CheckAccess und VerifyAccess](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.cs#L60-L87>)
- [Dispatcher.Post](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs#L606-L625>)

- [StyledElement: vererbbarer DataContext](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs#L43-L52>)
- [StyledElement: lokaler Setter](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs#L193-L200>)
- [ValueStore: ClearValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L192-L200>)
- [ValueStore: effektive, geerbte und Standardwerte](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L292-L309>)
- [DataContextNode](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/ExpressionNodes/DataContextNode.cs#L7-L33>)
- [BindingExpression: TargetNullValue und FallbackValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L449-L497>)
