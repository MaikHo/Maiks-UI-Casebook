# Binding: Vom Textfeld ins ViewModel und zurück

Beim Tippen soll sich ein Gruß ändern. Das Beispiel zeigt, wo Avalonia den Namen sucht, wann er im ViewModel ankommt und warum sich auch der zweite Text aktualisiert.

## Wer liest und wer schreibt? <!-- casebook:source-target -->

Das Textfeld ist das Binding-Ziel, Name im ViewModel ist die Quelle. TwoWay lässt Änderungen in beide Richtungen laufen. Die Grußzeile liest Greeting mit OneWay, weil sie nichts zurückschreibt.

## DataContext und x:DataType sind nicht dasselbe <!-- casebook:data-context -->

Der DataContext ist das Objekt zur Laufzeit. Hier erzeugt NameView.axaml.cs ein NameViewModel und setzt es als DataContext der View. x:DataType teilt dem Compiler nur mit, auf welchem Typ er die Property-Namen prüfen soll.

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

## Quellen <!-- casebook:sources -->

- [Avalonia: Data binding syntax](<https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax>)
- [Avalonia: Compiled bindings](<https://docs.avaloniaui.net/docs/data-binding/compiled-bindings>)
- [BindingExpression: UpdateSourceTrigger](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L378-L426>)
- [AvaloniaObject: Thread-Zugriff](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L114-L148>)
- [Dispatcher.CheckAccess und VerifyAccess](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.cs#L60-L87>)
- [Dispatcher.Post](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs#L606-L625>)
