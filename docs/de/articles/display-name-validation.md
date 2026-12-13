# Texteingabe prüfen und erst dann übernehmen

Im Reiter **Display Name** bearbeitest du einen Anzeigenamen. Die Fehlermeldung erscheint am Eingabefeld, sobald der Text ungültig ist. Der zuletzt übernommene Name bleibt dabei sichtbar und unverändert. Das Beispiel speichert nur im ViewModel: Es schreibt weder in eine Datei noch in eine Datenbank.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Zunächst steht in beiden Anzeigen **Guest**. Gib **Al** ein: Das Eingabefeld meldet die Mindestlänge, **Apply** ist deaktiviert und unten bleibt **Guest** stehen. Ersetze den Entwurf durch **Ada**: Die Meldung verschwindet, aber unten steht erst nach einem Klick auf **Apply** der neue Name. Leere danach das Feld: Jetzt erscheint die Pflichtfeldmeldung, **Ada** bleibt übernommen.

## Vom Eingabefeld zum ViewModel und zurück <!-- casebook:example -->

**ViewModel:** `DisplayNameViewModel` verwaltet zwei Werte: `DraftName` ist der editierbare Text, `AppliedName` der bestätigte Name. Die Prüfung ignoriert Leerzeichen am Rand und verlangt mindestens drei Zeichen im verbleibenden Text. Bei einer geänderten Fehlermeldung signalisiert `ErrorsChanged`, dass Avalonia die Fehler für `DraftName` erneut abrufen soll. `CanExecuteChanged` veranlasst den Button, seine Ausführbarkeit neu zu prüfen. Erst der Command übernimmt einen gültigen Namen und entfernt dabei Rand-Leerzeichen.

{{code path="DisplayNameViewModel.cs"}}

**View-Code:** Der Konstruktor erstellt das ViewModel und weist es dem `DataContext` zu. Ein zusätzliches Model ist für diesen rein lokalen Formularzustand nicht nötig.

{{code path="DisplayNameView.axaml.cs"}}

**XAML:** Beim Tippen schreibt das TwoWay-Binding in `DraftName`. Das Fluent-Theme zeigt den vom Binding gemeldeten Fehler am Textfeld. Der Button verwendet `ApplyCommand` statt eines Click-Handlers. Der untere Textblock liest ausschließlich `AppliedName`. `x:DataType` hilft dem Compiler, die Bindungen zu prüfen, ersetzt aber nicht den `DataContext`.

{{code path="DisplayNameView.axaml"}}


[Start: dotnet run --project examples/control-basics](../../../examples/control-basics/README.de.md)

## Wer meldet den Fehler? <!-- casebook:validation-paths -->

Hier meldet das ViewModel seine Fehler über `INotifyDataErrorInfo`. Deshalb braucht das Beispiel keine zusätzliche Aktivierung für `DataAnnotations`. Die [offizielle Vergleichsdemo](https://github.com/AvaloniaUI/Avalonia.Samples/blob/526924674a536570aaee9b4f2787487b28cbdbeb/src/Avalonia.Samples/MVVM/ValidationSample/README.adoc) zeigt drei Wege nebeneinander: Attribute am ViewModel, die Meldung über `INotifyDataErrorInfo` und Ausnahmen beim Setzen einer Property. Damit die Attribut-Variante direkt durch Avalonia geprüft wird, aktiviert die Demo in [`Program.cs`](https://github.com/AvaloniaUI/Avalonia.Samples/blob/526924674a536570aaee9b4f2787487b28cbdbeb/src/Avalonia.Samples/MVVM/ValidationSample/Program.cs) ausdrücklich `WithDataAnnotationsValidation()`. Seit Avalonia 12 ist diese direkte Attributprüfung standardmäßig aus. Aus demselben Grund musst du sie nicht einschalten, wenn dein ViewModel die Fehler bereits selbst meldet.

Praktische Kontrolle: Tippe erst einen ungültigen und dann einen gültigen Namen. Die Fehlermeldung muss verschwinden, aber der bestätigte Name darf sich erst durch **Apply** ändern. Die Fehleranzeige und das Übernehmen des Werts sind zwei verschiedene Aufgaben.

## Herkunft und Prüfumfang <!-- casebook:verification -->

Eigenes MIT-Beispiel mit Avalonia 12.2.1 und .NET 10; keine neuen Pakete oder Assets. Der Headless-Test tippt einen zu kurzen Namen, prüft sichtbaren Fehler und deaktivierten Button, korrigiert die Eingabe, klickt auf Apply und prüft das Verhalten bei erneut ungültigem Entwurf. Native Darstellung und Screenreader sind nicht Teil dieses Tests.

## Quellen <!-- casebook:sources -->

- [Avalonia: Binding-Validierung](https://docs.avaloniaui.net/docs/data-binding/binding-validation)
- [Avalonia 12.2.1: Plugin für INotifyDataErrorInfo](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia: direkte DataAnnotations-Prüfung ab Version 12](https://docs.avaloniaui.net/docs/app-development/data-validation#enable-dataannotationsvalidationplugin)
