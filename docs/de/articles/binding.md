# Binding: Vom Textfeld ins ViewModel und zurück

Beim Tippen soll sich ein Gruß ändern. Das Beispiel zeigt, wo Avalonia den Namen sucht, wann er im ViewModel ankommt und warum sich auch der zweite Text aktualisiert.

## Wer liest und wer schreibt? <!-- casebook:source-target -->

Das Textfeld ist das Binding-Ziel, Name im ViewModel ist die Quelle. TwoWay lässt Änderungen in beide Richtungen laufen. Die Grußzeile liest Greeting mit OneWay, weil sie nichts zurückschreibt.

## DataContext und x:DataType sind nicht dasselbe <!-- casebook:data-context -->

Der DataContext ist das Objekt zur Laufzeit. Hier erzeugt NameView.axaml.cs ein NameViewModel und setzt es als DataContext der View. x:DataType teilt dem Compiler nur mit, auf welchem Typ er die Property-Namen prüfen soll.

## Warum sich der zweite Text ändert <!-- casebook:notify -->

PropertyChanged als UpdateSourceTrigger schreibt beim Ändern des Textfelds in Name, nicht erst beim Verlassen des Felds. Der Setter meldet Name und Greeting getrennt. Würde er nur Name melden, wüsste die Grußzeile nicht, dass ihr abgeleiteter Text neu gelesen werden muss.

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

Geprüft mit Avalonia 12.2.1: .NET-Build und Linux-Headless-Eingabe ohne Fokuswechsel, Update aus dem ViewModel und leeres Feld. Kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [Avalonia: Data binding syntax](<https://docs.avaloniaui.net/docs/data-binding/data-binding-syntax>)
- [Avalonia: Compiled bindings](<https://docs.avaloniaui.net/docs/data-binding/compiled-bindings>)
