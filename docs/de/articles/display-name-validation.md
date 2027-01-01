# Texteingabe prüfen und erst dann übernehmen

Im Reiter **Display Name** bearbeitest du einen Anzeigenamen. Die Fehlermeldung erscheint am Eingabefeld, sobald der Text ungültig ist. Der zuletzt übernommene Name bleibt dabei sichtbar und unverändert. Das Beispiel speichert nur im ViewModel: Es schreibt weder in eine Datei noch in eine Datenbank.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Zunächst steht in beiden Anzeigen **Guest**. Gib **Al** ein: Das Eingabefeld meldet die Mindestlänge, **Apply** ist deaktiviert und unten bleibt **Guest** stehen. Ersetze den Entwurf durch **Ada**: Die Meldung verschwindet, aber unten steht erst nach einem Klick auf **Apply** der neue Name. Leere danach das Feld: Jetzt erscheint die Pflichtfeldmeldung, **Ada** bleibt übernommen.

## Vom Eingabefeld zum ViewModel und zurück <!-- casebook:example -->

**ViewModel:** `DisplayNameViewModel` verwaltet zwei Werte: `DraftName` ist der editierbare Text, `AppliedName` der bestätigte Name. Die Prüfung ignoriert Leerzeichen am Rand und verlangt mindestens drei Unicode-Textbestandteile (erweiterte Graphemcluster) im verbleibenden Text. Bei einer geänderten Fehlermeldung signalisiert `ErrorsChanged`, dass Avalonia die Fehler für `DraftName` erneut abrufen soll. `CanExecuteChanged` veranlasst den Button, seine Ausführbarkeit neu zu prüfen. Erst der Command übernimmt einen gültigen Namen und entfernt dabei Rand-Leerzeichen.

{{code path="DisplayNameViewModel.cs"}}

**View-Code:** Der Konstruktor erstellt das ViewModel und weist es dem `DataContext` zu. Ein zusätzliches Model ist für diesen rein lokalen Formularzustand nicht nötig.

{{code path="DisplayNameView.axaml.cs"}}

**XAML:** Beim Tippen schreibt das TwoWay-Binding in `DraftName`. Das Fluent-Theme zeigt den vom Binding gemeldeten Fehler am Textfeld. Der Button verwendet `ApplyCommand` statt eines Click-Handlers. Der untere Textblock liest ausschließlich `AppliedName`. `x:DataType` hilft dem Compiler, die Bindungen zu prüfen, ersetzt aber nicht den `DataContext`.

{{code path="DisplayNameView.axaml"}}


[Start: dotnet run --project examples/control-basics](../../../examples/control-basics/README.de.md)

## Wer meldet den Fehler? <!-- casebook:validation-paths -->

Hier meldet das ViewModel seine Fehler über `INotifyDataErrorInfo`. Deshalb braucht das Beispiel keine zusätzliche Aktivierung für `DataAnnotations`. Die [offizielle Vergleichsdemo](https://github.com/AvaloniaUI/Avalonia.Samples/blob/526924674a536570aaee9b4f2787487b28cbdbeb/src/Avalonia.Samples/MVVM/ValidationSample/README.adoc) zeigt drei Wege nebeneinander: Attribute am ViewModel, die Meldung über `INotifyDataErrorInfo` und Ausnahmen beim Setzen einer Property. Damit die Attribut-Variante direkt durch Avalonia geprüft wird, aktiviert die Demo in [`Program.cs`](https://github.com/AvaloniaUI/Avalonia.Samples/blob/526924674a536570aaee9b4f2787487b28cbdbeb/src/Avalonia.Samples/MVVM/ValidationSample/Program.cs) ausdrücklich `WithDataAnnotationsValidation()`. Seit Avalonia 12 ist diese direkte Attributprüfung standardmäßig aus. Aus demselben Grund musst du sie nicht einschalten, wenn dein ViewModel die Fehler bereits selbst meldet.

Praktische Kontrolle: Tippe erst einen ungültigen und dann einen gültigen Namen. Die Fehlermeldung muss verschwinden, aber der bestätigte Name darf sich erst durch **Apply** ändern. Die Fehleranzeige und das Übernehmen des Werts sind zwei verschiedene Aufgaben.

## Drei Zeichen sind nicht zwangsläufig drei UTF-16-Codeeinheiten <!-- casebook:unicode-length -->

C# speichert einen String als UTF-16. `string.Length` zählt dessen Codeeinheiten, nicht unbedingt die vom Benutzer als zusammengehörig wahrgenommenen Textbestandteile. Vor der Korrektur akzeptierte das ViewModel bereits `😀a`: drei Codeeinheiten, aber lediglich zwei Textbestandteile. Die Mindestlänge war damit nicht wie beschrieben umgesetzt.

Die Regel verwendet nun `new StringInfo(text).LengthInTextElements` nach `Trim()`. Die .NET-Implementierung bestimmt dabei erweiterte Graphemcluster. Im ViewModel bleibt der originale Entwurf erhalten; bei Apply wird wie bisher nur Rand-Leerraum entfernt.

| Entwurf (nach Trim) | UTF-16-Codeeinheiten | Textbestandteile | Apply |
| --- | ---: | ---: | --- |
| 😀a | 3 | 2 | gesperrt |
| a + U+0301 + b | 3 | 2 | gesperrt |
| 👩‍💻 | 5 | 1 | gesperrt |
| 😀ab | 4 | 3 | erlaubt |
| a + U+0301 + bc | 4 | 3 | erlaubt |
| 👩‍💻ab (ursprünglich mit Rand-Leerraum) | 7 | 3 | erlaubt |

U+0301 ist das kombinierende Akutzeichen. Die Folge `a\u0301` bleibt bei der Übernahme in die Name-Property exakt erhalten; keine Unicode-Normalisierung findet statt. Auch der direkte Aufruf eines deaktivierten Commands wird weiterhin abgefangen. Ein anderer fachlicher Vertrag, etwa ein Byte-Limit, erlaubte Zeichen oder die sichtbare Breite in einer Schrift, benötigt eine eigene Regel. Die Textbestandteilzahl allein ist keine allgemeine Sicherheits-, Identitäts- oder Namensvalidierung.

## Herkunft und Prüfumfang <!-- casebook:verification -->

Eigenes MIT-Beispiel mit Avalonia 12.2.1 und .NET 10; keine neuen Pakete oder Assets. Der Headless-Test tippt einen zu kurzen Namen, prüft sichtbaren Fehler und deaktivierten Button, korrigiert die Eingabe, klickt auf Apply und prüft das Verhalten bei erneut ungültigem Entwurf. Zusätzlich prüft die Headless-Gegenprobe die sechs Unicode-Eingaben mit echter Texteingabe, sichtbarem Entwurf, Fehlerzustand, Button, Command und bestätigtem exakt getrimmtem Text. Der erste Fall war am früheren ViewModel tatsächlich rot ([Issue und Prüfnachweis #416](https://github.com/MaikHo/Maiks-UI-Casebook/issues/416)). Native Darstellung, IME-Eingabe und Screenreader sind nicht Teil dieses Tests.

## Quellen <!-- casebook:sources -->

- [Avalonia: Binding-Validierung](https://docs.avaloniaui.net/docs/data-binding/binding-validation)
- [Avalonia 12.2.1: Plugin für INotifyDataErrorInfo](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia: direkte DataAnnotations-Prüfung ab Version 12](https://docs.avaloniaui.net/docs/app-development/data-validation#enable-dataannotationsvalidationplugin)
- [.NET 10.0.15: StringInfo und erweiterte Graphemcluster](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.Private.CoreLib/src/System/Globalization/StringInfo.cs)
