# Styled und Direct Properties

Soll ein Style oder Theme den Wert eines Controls bestimmen können, ist eine Styled Property der erste Kandidat. Für Zustand, den das Control in einem Feld hält, kommt eine Direct Property infrage.

## Styled Properties lassen sich stylen <!-- casebook:styled-properties -->

Registriere die Property auf dem besitzenden Typ. Der CLR-Wrapper ruft GetValue und SetValue auf. Ein normal gesetzter lokaler Wert kann Vorrang vor einem Style-Setter haben. Hinterlege einen bloßen Standardwert deshalb in den Metadaten der Property.

## Direct Properties legen Control-Zustand offen <!-- casebook:direct-properties -->

Eine Direct Property registriert einen Zugriff auf einen CLR-Wert. SetAndRaise aktualisiert das Backing Field und meldet die Änderung über Avalonia. Am Button sieht man beides: Command nutzt das Styled-Property-System, IsPressed ist direkt und von außen schreibgeschützt.

## Welcher Wert gewinnt? <!-- casebook:value-precedence -->

Bei einer Styled Property kommen mehrere Werte infrage. In Avalonia 12.2.1 steht Animation vor LocalValue, danach folgen StyleTrigger, Template, Style und Inherited. Der Standardwert aus den Metadaten greift, wenn kein wirksamer Wert gefunden wird. Eine lokale Zuweisung ist deshalb kein neutraler Standard: Sie kann einen Setter verdecken. Entfernt ClearValue diesen lokalen Wert, kommt der weiterhin passende Style wieder zum Zug.

## Bedingte Styles: Reihenfolge statt CSS-Spezifität <!-- casebook:conditional-style-order -->

Bei einem Klassen-Selektor wie `StatusBadge.warning.urgent` ist die zusätzliche Klasse zunächst nur eine weitere Trefferbedingung. Sie erzeugt im geprüften Fall keine höhere Priorität als `StatusBadge.warning`. Wenn beide Styles im selben Style-Host stehen und denselben Setter liefern, kann der später registrierte passende Style gewinnen. Zähle also nicht wie bei CSS Selektorbestandteile.

Die [reproduzierbare Entwicklerprobe #460](https://github.com/MaikHo/Maiks-UI-Casebook/issues/460) erzeugt eine zweite, unveränderte PropertiesView und ergänzt deren Styles vor dem Anzeigen des Fensters. Das bestehende XAML erzeugt das Badge und stellt den unbedingten Setter „From style“ sowie das Template bereit. Der erste neue Style passt auf beide Klassen und liefert „Specific“, der zweite passt allein auf warning und liefert „Later“. Im letzten Schritt wird ein dritter Style für beide Klassen hinzugefügt. Das Template liest Caption und CaptionLength des tatsächlichen Controls; ein ViewModel ist für diese Darstellung nicht erforderlich.

| Aktion | Sichtbare Caption | CaptionLength |
| --- | --- | --- |
| Keine Klassen | From style | 10 |
| warning hinzufügen | Later | 5 |
| urgent zusätzlich hinzufügen | Later | 5 |
| Caption lokal auf Local setzen | Local | 5 |
| ClearValue(CaptionProperty) | Later | 5 |
| warning entfernen | From style | 10 |
| Dritten Style für beide Klassen anhängen, warning erneut hinzufügen | Last specific | 13 |

In 12.2.1 liefert `StyleInstance.GetPriority` bei vorhandenem Activator StyleTrigger statt Style. `StyledElement.ApplyStyles` wendet die Style-Liste in Reihenfolge an; der ValueStore bewertet die wirksamen Frames in umgekehrter Reihenfolge und unterscheidet Prioritäten. Bei gleichen bedingten Prioritäten im selben Host gewinnt hier nicht der spezifischere Selektor. Ein lokaler Wert ist weiterhin vorrangig; ClearValue gibt die Auswahl wieder an die passenden Styles zurück. Lege zusammengehörige Zustands-Styles bewusst in geeigneter Reihenfolge an und teste Kombinationen, statt aus der Zahl der Klassen auf das Ergebnis zu schließen.

Die [Testdatei](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) prüft sieben Zustände mit echten Caption-/DirectProperty-Werten und den Template-Texten unter Locked Linux Fluent Headless 12.2.1. Die fünf betrachteten Originaldateien sind zwischen 12.2.1 und 12.2.2 bytegleich. Nicht geprüft: XAML-Parser für die programmatisch erstellten Styles, alle Style-Host-Hierarchien, ContainerQuery, ControlTheme, Pixel-/Native-Darstellung und 12.2.2-Laufzeit. Der Prüffall ändert keine ausgelieferten Abhängigkeiten.

## SetCurrentValue behält die Wertquelle <!-- casebook:current-value -->

Wenn ein Control selbst einen sichtbaren Wert ändern muss, ist eine Zuweisung über den CLR-Wrapper nicht immer passend: Sie ruft hier SetValue auf und setzt einen lokalen Wert. `SetCurrentValue(StatusBadge.CaptionProperty, "Temporary")` ändert dagegen den effektiven Wert bei der aktuellen Priorität, ohne die bestehende Wertquelle abzuschalten. Es ist weder ein neuer Standardwert noch ein eigener Prioritätsrang.

Der Headless-Prüffall ergänzt das bestehende StatusBadge-Beispiel, ohne dessen XAML zu verändern. Eine zweite StatusBadge-Instanz liefert über ein OneWay-Binding den Text „Source“ an das angezeigte Badge. SetCurrentValue zeigt „Temporary“ mitsamt Länge 9 an, während der Quelltext „Source“ bleibt. Ändert sich die Quelle anschließend auf „Changed“, erscheinen dieser Text und Länge 7. CaptionLength wird weiterhin von OnPropertyChanged berechnet. Das belegt den Fortbestand dieser Bindung, nicht das Verhalten eines TwoWay-Quellupdates.

Der aktuelle Wert ist keine dauerhafte Sperre gegen weitere Bindungs- oder Style-Änderungen. SetCurrentValue ist auch kein Ersatz für einen fachlichen Speichervorgang im ViewModel. Soll ein lokaler Override bewusst entfernt werden, bleibt ClearValue die passende Operation.

## Animierter Wert und maskierter Basiswert <!-- casebook:animation-base-value -->

Wenn das Control vorübergehend einen anderen Wert anzeigt, ist der wirksame Wert nicht unbedingt der lokale Basiswert. `GetValue` (hier über den CLR-Wrapper Caption) liest den wirksamen Wert; `GetBaseValue` liefert ein Optional ohne animierte Werte. Vererbte Werte und Metadaten-Defaults sind laut API-Vertrag nicht enthalten. `IsAnimating` prüft die wirksame Animation-Priorität, nicht, ob gerade ein Bild gerendert wurde.

Wir verwenden das zweite StatusBadge im vorhandenen PropertiesView: Es wird in XAML erzeugt, der Style liefert „From style“, und sein Template bindet Caption und CaptionLength. Der Test setzt mit der öffentlichen SetValue-Überladung bewusst einen temporären Wert bei BindingPriority.Animation. Er startet keine zeitgesteuerte Animation.

| Aktion | Caption (wirksam) | GetBaseValue | CaptionLength |
| --- | --- | --- | --- |
| Lokaler Wert | Local | Local | 5 |
| SetValue mit Animation-Priorität | Overlay | Local | 7 |
| Lokaler Wert geändert | Overlay | Changed base | 7 |
| ClearValue während Overlay | Overlay | Changed base | 7 |
| Dispose des temporären Werts | Changed base | Changed base | 12 |
| ClearValue danach | From style | From style | 10 |

Im geprüften Fall entfernt ClearValue den verdeckten lokalen Wert **nicht**, solange Animation-Priorität wirksam ist. Die Implementierung von ValueStore.ClearValue prüft die aktuelle Priorität auf LocalValue oder einen SetCurrentValue-Override. Die nichtlokale SetValue-Überladung liefert ein IDisposable für ihren eigenen Eintrag. Beende zuerst den temporären Wert über seinen Handle; entferne anschließend den jetzt wirksamen lokalen Override, falls du zum Style zurückkehren willst. Der Standardwert „Ready“ einer neuen, nicht eingebundenen StatusBadge ist wirksam, aber GetBaseValue.HasValue ist false.

Die [reproduzierbare Entwicklerprobe](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) prüft 12.2.1 mit Stil, TemplateBinding, dem angezeigten Text und berechneter Länge. Vier relevante Originaldateien sind zwischen 12.2.1 und 12.2.2 bytegleich. Das ist keine 12.2.2-Laufzeitprüfung und kein Nachweis des Zeitablaufs oder des Renderings einer Animation. Für eine echte Animation verwende deren eigene Start-/Abbruchmechanismen; ein sichtbarer Zwischenwert ist kein bestätigter Fachzustand im ViewModel.

## Threadbindung: TextDecorations sind keine globalen unveränderlichen Werte <!-- casebook:text-decoration-affinity -->

`TextDecorations.Underline` liefert eine Sammlung mit einem `TextDecoration`-Objekt. Dieses Objekt erbt von `AvaloniaObject` und besitzt einen Dispatcher. In Avalonia 12.2.1 wird die vordefinierte Sammlung einmal statisch angelegt, in 12.2.2 dagegen pro Thread. Das ist bei Anwendungen mit mehreren Dispatchern und bei isolierten UI-Tests wichtig.

Die [optionale Entwicklerprobe](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/tests/text-decoration-affinity) verwendet zwei echte Threads ohne Fenster. Der erste liest die vordefinierte Sammlung; ein zweiter liest dieselbe Property erneut, versucht den Zugriff auf ein Objekt des ersten Threads und erstellt eine eigene Dekoration.

| Beobachtung | 12.2.1 | 12.2.2 |
| --- | --- | --- |
| Mehrfacher Abruf auf demselben Thread | dieselbe Sammlung | dieselbe Sammlung |
| Abruf auf zweitem Thread | dieselbe Sammlung | neue Sammlung |
| Zweiter Thread liest seine abgerufene Location | InvalidOperationException | Underline |
| Zugriff auf fremdes AvaloniaObject | abgelehnt | abgelehnt |
| Eigene Dekoration auf zweitem Thread | lesbar | lesbar |
| Änderung der Vorgabe auf demselben Thread | für weitere Abrufe sichtbar | für weitere Abrufe sichtbar |

Die Thread-spezifische Vorgabe ist weiterhin **veränderbar und innerhalb eines Threads geteilt**. Passe sie deshalb nicht für ein einzelnes Control an. Erstelle im UI-Thread des Controls eine eigene Sammlung und eigene Dekoration:

```csharp
var text = new TextBlock { Text = "Status" };
text.TextDecorations = new TextDecorationCollection
{
    new TextDecoration { Location = TextDecorationLocation.Underline, StrokeThickness = 2 }
};
```

Der Ausschnitt gehört beispielsweise in die View nach `InitializeComponent()` oder in eine Control-Factory, die auf dem zuständigen Dispatcher aufgerufen wird. Ein Hintergrund-Task sollte nur einfache Daten wie den gewünschten Text und die Dicke liefern; die View erzeugt die Avalonia-Objekte auf ihrem Dispatcher. Es ist kein allgemeiner Freibrief, Controls über Threadgrenzen weiterzugeben.

Zwei gesperrte Paketprofile prüfen tatsächliche Objektzugriffe, nicht Rendering, XAML-Parsing, native Fenster oder parallele Änderungen an einer Sammlung. Der bestehende StatusBadge-Test und seine Abhängigkeiten bleiben unverändert.

## DynamicResource: nachschlagen, beobachten und fehlende Werte <!-- casebook:dynamic-resource-lifetime -->

Eine Ressourcenabfrage mit `TryFindResource` liefert den gerade gefundenen Wert. Wenn du diesen String einmal an die Caption eines Controls zuweist, beobachtet die Zuweisung den Schlüssel nicht weiter. Eine `DynamicResourceExtension` bleibt dagegen als Binding aktiv und reagiert auf Ressourcenänderungen. Bei veränderlichen Ressourcenobjekten bedeutet eine einmalige Zuweisung nicht, dass auch das Objekt selbst unveränderlich ist.

Die [Entwicklerprobe #430](https://github.com/MaikHo/Maiks-UI-Casebook/issues/430) benutzt die zwei vorhandenen StatusBadge-Instanzen des PropertiesView. Die View hält die künstliche ResourceDictionary-Definition, das zweite Badge beobachtet den Schlüssel über `local.Bind(StatusBadge.CaptionProperty, new DynamicResourceExtension(captionKey))`. Das erste Badge bekommt einen einmalig nachgeschlagenen String. Ein ViewModel ist hierfür nicht nötig; der Control-Wrapper und TemplateBinding bleiben unverändert. Der ursprüngliche Test erwartete bei fehlendem Schlüssel den Style-Wert und schlug fehl.

| Aktion | Beobachtendes Badge | Einmalig zugewiesener String |
| --- | --- | --- |
| Schlüssel in der View definiert | Parent (6) | Parent |
| Wert in der View ersetzt | Changed (7) | Parent |
| Näherer Schlüssel am Badge | Near (4) | Parent |
| Verdeckten Wert in der View ersetzen | Near (4) | Parent |
| Näherer Schlüssel mit null | Ready (5) | Parent |
| Näheren Schlüssel entfernen | Later (5) | Parent |
| Letzten Schlüssel entfernen | Ready (5) | Parent |
| Schlüssel wieder anlegen | Restored (8) | Parent |
| Binding beenden, Ressource erneut ändern | From style (10) | Parent |

Die Zahl ist die zugleich im Template geprüfte CaptionLength. Der näher liegende Schlüssel mit null ist bei `TryFindResource` vorhanden; er verhindert die weitere Suche nach dem äußeren Wert. `DynamicResourceExpression` übergibt null und einen fehlenden Schlüssel als `AvaloniaProperty.UnsetValue`. `UntypedBindingExpressionBase.GetValueOrDefault` kann den Metadatenstandard liefern. Genau hier zeigt die noch aktive lokale Bindung „Ready“, nicht den Style „From style“. Erst Dispose beendet den Binding-Eintrag, sodass der bestehende Style wieder wirksam wird. Prüfe deshalb Schlüssel, Suchbereich und die Lebensdauer des Bindings getrennt, statt den fehlenden Schlüssel mit ClearValue gleichzusetzen.

Sechs Originaldateien sind in 12.2.1 und 12.2.2 bytegleich. Die eigene Linux-Headless-Probe prüft das programmgesteuerte Binding und tatsächlich angezeigte Template-Texte mit 12.2.1. Sie prüft weder den XAML-Parser für StaticResource oder DynamicResource noch Theme-Umschaltung, veränderliche Brush-Objekte, Pixel oder native Bedienung. Keine neue Lieferabhängigkeit.

## Lokale Freigabe und tatsächlicher Eingabezustand <!-- casebook:effective-enabled -->

Warum bleibt ein Button deaktiviert, obwohl sein IsEnabled true ist? IsEnabled ist eine Styled Property, die du selbst setzen oder binden kannst. IsEffectivelyEnabled ist eine schreibgeschützte Direct Property und berücksichtigt zusätzlich den wirksamen Zustand des visuellen Elternteils. Ein Button kombiniert in IsEnabledCore seinen eigenen IsEnabled-Wert außerdem mit dem zuletzt ausgewerteten CanExecute des Commands. Die Pseudoklasse :disabled folgt dem wirksamen Zustand.

Die [reproduzierbare Headless-Prüfung](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) erzeugt auf dem Avalonia-UI-Thread einen Border mit einem Button und einem kleinen ICommand, dessen CanExecuteChanged bei einer Freigabeänderung ausgelöst wird. Show hängt den Border in ein echtes Headless-Fenster ein. Der Prüfer liest beide Eigenschaften und :disabled und klickt anschließend tatsächlich in die Mitte des Buttons. Die kumulierte Aufrufzahl zählt die Ausführung des Test-Commands.

| Zustand vor Klick | Button.IsEnabled | IsEffectivelyEnabled | CanExecute | :disabled | Aufrufe |
| --- | --- | --- | --- | --- | --- |
| Alles frei | true | true | true | nein | 1 |
| Elternteil deaktiviert | true | false | true | ja | 1 |
| Elternteil frei, Command gesperrt | true | false | false | ja | 1 |
| Button deaktiviert, Command frei | false | false | true | ja | 1 |
| Button wieder frei | true | true | true | nein | 2 |
| Elternteil aus/an, Button bleibt aus | false | false | true | ja | 2 |
| Button wieder frei | true | true | true | nein | 3 |

Das Umschalten des Elternteils überschreibt den Wert am Kind nicht. Setze IsEnabled am Rahmen, wenn du einen ganzen Bereich für Eingaben sperren willst; die einzelnen Control-Werte bleiben bestehen. Ändert sich die fachliche Ausführbarkeit einer Aktion, muss die zugehörige Command-Implementierung die Änderung signalisieren. Lies IsEffectivelyEnabled für die UI-Diagnose statt IsEnabled als alleinige Erklärung zu verwenden. Weder der sichtbare Zustand noch CanExecute sind eine Sicherheits- oder Autorisierungsgrenze: Die fachliche Operation muss ihre eigenen Voraussetzungen prüfen.

Originaldateien InputElement.cs und Button.cs sind in 12.2.1 und 12.2.2 bytegleich. Die sieben Zustände wurden tatsächlich mit Avalonia 12.2.1 und Fluent Headless unter Linux geprüft; keine native Eingabe, keine Fokus-/Screenreaderprüfung, kein 12.2.2-Lauf und kein Beleg für fachliche Berechtigungen.

## Fokusanforderung, tatsächliches Ziel und Fokusbereich <!-- casebook:focus-request-region -->

Ein Control mit Tastaturfokus (`IsFocused`) ist nicht dasselbe wie ein Container, in dessen visuellem Teilbaum ein Control fokussiert ist (`IsKeyboardFocusWithin`, Pseudoklasse `:focus-within`). `GotFocus` und `LostFocus` sind Bubble-Ereignisse. Ein Container kann sie deshalb auch bei einem Wechsel zwischen seinen eigenen Kindern empfangen, obwohl der Fokusbereich nie verlassen wurde.

Die [Headless-Entwicklerprobe #454](https://github.com/MaikHo/Maiks-UI-Casebook/issues/454) erzeugt auf dem UI-Thread zwei Buttons A/B in einem StackPanel sowie einen dritten Button C außerhalb. `Show` hängt beide Bereiche in ein Testfenster ein. Die View beziehungsweise ein dünner UI-Adapter kann nach einer Fokusanforderung `TopLevel.GetTopLevel(control)?.FocusManager?.GetFocusedElement()` lesen; ein ViewModel benötigt keinen Fenster- oder Control-Verweis. Die Probe zählt die am inneren StackPanel empfangenen Ereignisse und vergleicht den tatsächlichen Fokus mit allen drei Button-Eigenschaften.

| Aktion | Rückgabe Focus() | Tatsächliches Ziel | Fokus im inneren Bereich | GotFocus/LostFocus am Bereich, kumuliert |
| --- | --- | --- | --- | --- |
| A fokussieren | true | A | ja | 1/0 |
| B fokussieren | true | B | ja | 2/1 |
| C, GettingFocus bricht mit TryCancel ab | false | B | ja | 2/1 |
| C, GettingFocus leitet mit TrySetNewFocusedElement(A) um | false | A | ja | 3/2 |
| C ohne Handler fokussieren | true | C | nein | 3/3 |
| A erneut fokussieren | true | A | ja | 4/3 |
| Inneren Bereich ausblenden | keine Anforderung | kein Fokus | nein | 4/4 |

Der gemeinsame Container ist in allen sieben Zuständen nicht selbst fokussiert; seine Pseudoklasse `:focus-within` stimmt mit `IsKeyboardFocusWithin` überein. `FocusManager.FocusCore` liefert true nur, wenn das effektiv fokussierte Element dem angefragten Element entspricht. False heißt daher nicht zwingend „der alte Fokus ist unverändert“: Im Umleitungsfall wechselte B tatsächlich zu A. Die Bestätigung einer Fachaktion (z. B. das Speichern eines Feldes) darf nicht allein auf `LostFocus` des Containers oder einer erfolgreichen Fokusanforderung beruhen. Frage für eine Bereichsmarkierung den Zustand des Bereichs ab und für die tatsächliche Weiterverarbeitung das Fokusziel; halte die fachliche Entscheidung separat.

Vier Originaldateien sind in 12.2.1 und 12.2.2 bytegleich. Die sieben Zustände werden unter Locked-Fluent-Headless 12.2.1 geprüft, ohne zusätzliche ausgelieferte Abhängigkeit. Das ist keine Prüfung von Tab-Navigation, nativer Fokusvergabe, Fokuswiederherstellung in anderen Fenstern, Screenreadern, zeitlicher Reihenfolge einzelner PropertyChanged-Callbacks oder Laufzeit 12.2.2. Das Ausblenden im isolierten Aufbau lieferte keinen Fokus; daraus folgt keine allgemeine Regel, dass das Ausblenden eines beliebigen Controls stets den Fokus löscht.

## Attached Properties: Der Wert gehört zum Kind <!-- casebook:attached-properties -->

Eine Attached Property hat einen registrierenden Typ und einen Host-Typ. Grid.Column wird vom Grid definiert, steht aber am Kind, das die Spaltenposition trägt. Am Grid selbst stellst du die Spaltendefinitionen ein. Beim eigenen Control solltest du eine Attached Property nur dann einführen, wenn die Information wirklich auf anderen Objekten stehen soll. Für den internen Zustand des StatusBadge genügt hier die Direct Property.

## So liest du das Beispiel <!-- casebook:using-the-example -->

StatusBadge besitzt seine eigenen Eigenschaften. Seine View setzt die Werte und definiert das Template. Die Dateien unten zeigen die vollständige Verbindung.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Im Reiter Property System steht in der ersten Zeile „From style“, in der zweiten „Local“. Der zweite Wert wurde direkt im XAML gesetzt und hat Vorrang. Daneben zeigt jedes Badge die Länge des aktuellen Texts.

## Beispiel: Styled und Direct Property im selben Control <!-- casebook:example -->

Control: Caption ist ein von außen setzbarer Text mit dem Standardwert Ready. CaptionLength ist eine schreibgeschützte Direct Property und wird bei Änderungen im Control neu berechnet.

{{code path="StatusBadge.cs" region="property-declarations"}}

Code der View: Lädt das XAML. Ein ViewModel würde hier nichts beitragen: Das Badge besitzt seinen Zustand selbst.

{{code path="PropertiesView.axaml.cs"}}

View: Der Style setzt Caption und liefert das Template. Eine Instanz übernimmt den Style, die andere setzt Caption direkt. TemplateBinding liest Eigenschaften des jeweiligen Badge, nicht den DataContext.

{{code path="PropertiesView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Avalonia 12.2.1: .NET-Build und Linux-Headless-Test, einschließlich des beschriebenen OneWay-Prüffalls mit SetCurrentValue und sichtbaren Template-Werten. Kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [StyledProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledProperty.cs>)
- [DirectProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/DirectProperty.cs>)
- [AvaloniaObject.SetAndRaise](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L749-L774>)
- [Button: Registrierung von IsPressed](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L83-L96>)
- [BindingPriority](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/BindingPriority.cs#L9-L49>)
- [RegisterAttached](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaProperty.cs#L336-L377>)
- [Grid: Column](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L27-L68>)
- [ClearValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L130-L148>)
- [Grid.ColumnProperty](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L2734-L2746>)
- [ValueStore.GetValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L282-L310>)
- [AvaloniaObject.SetCurrentValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L377-L422>)
- [ValueStore: SetCurrentValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L235-L247>)
- [ValueStore: priority and reevaluation](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L1204-L1224>)

- [Avalonia 12.2.1: TextDecorations.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/TextDecorations.cs)
- [Avalonia 12.2.1: AvaloniaObject.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs)
- [Avalonia 12.2.2: TextDecorations.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/TextDecorations.cs)
- [Avalonia 12.2.2: AvaloniaObject.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/AvaloniaObject.cs)
- [Avalonia 12.2.2: TextDecorationTests.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Media/TextDecorationTests.cs)

- [Avalonia 12.2.2: TextDecoration.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/TextDecoration.cs)
- [AvaloniaObject.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs>)
- [ValueStore.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs>)
- [EffectiveValue%601.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs>)
- [BindingPriority.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/BindingPriority.cs>)
- [AvaloniaObject.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/AvaloniaObject.cs>)
- [ValueStore.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/ValueStore.cs>)
- [EffectiveValue%601.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs>)
- [BindingPriority.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/BindingPriority.cs>)

- [DynamicResourceExtension.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Markup/Avalonia.Markup.Xaml/MarkupExtensions/DynamicResourceExtension.cs>)
- [DynamicResourceExpression.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Markup/Avalonia.Markup.Xaml/Data/DynamicResourceExpression.cs>)
- [ResourceDictionary.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Controls/ResourceDictionary.cs>)
- [ResourceNodeExtensions.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Controls/ResourceNodeExtensions.cs>)
- [StyledElement.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs>)
- [UntypedBindingExpressionBase.cs (f82550b9)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/UntypedBindingExpressionBase.cs>)
- [DynamicResourceExtension.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Markup/Avalonia.Markup.Xaml/MarkupExtensions/DynamicResourceExtension.cs>)
- [DynamicResourceExpression.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Markup/Avalonia.Markup.Xaml/Data/DynamicResourceExpression.cs>)
- [ResourceDictionary.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Controls/ResourceDictionary.cs>)
- [ResourceNodeExtensions.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Controls/ResourceNodeExtensions.cs>)
- [StyledElement.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/StyledElement.cs>)
- [UntypedBindingExpressionBase.cs (544998ee)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/UntypedBindingExpressionBase.cs>)

- [Avalonia 12.2.1: InputElement.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/InputElement.cs)
- [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)
- [Avalonia 12.2.2: InputElement.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/InputElement.cs)
- [Avalonia 12.2.2: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Button.cs)

- [Avalonia 12.2.1: FocusManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/FocusManager.cs)
- [Avalonia 12.2.1: KeyboardDevice.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/KeyboardDevice.cs)
- [Avalonia 12.2.1: FocusChangingEventArgs.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/FocusChangingEventArgs.cs)
- [Avalonia 12.2.2: FocusManager.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/FocusManager.cs)
- [Avalonia 12.2.2: KeyboardDevice.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/KeyboardDevice.cs)
- [Avalonia 12.2.2: FocusChangingEventArgs.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/FocusChangingEventArgs.cs)

- [Avalonia 12.2.1: Style.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Styling/Style.cs)
- [Avalonia 12.2.1: StyleInstance.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Styling/StyleInstance.cs)
- [Avalonia 12.2.1: Selector.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Styling/Selector.cs)
- [Avalonia 12.2.2: Style.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Styling/Style.cs)
- [Avalonia 12.2.2: StyleInstance.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Styling/StyleInstance.cs)
- [Avalonia 12.2.2: Selector.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Styling/Selector.cs)
