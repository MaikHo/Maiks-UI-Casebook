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

## Logischer Owner, visuelle Platzierung und Binding-Quelle <!-- casebook:logical-visual-context -->

Ein Control kann im logischen Baum einem anderen Element gehören als im visuellen Baum. Bei einem ContentControl kommt noch eine dritte Beziehung hinzu: die Vererbung des DataContext. Prüfe deshalb bei einer unerwarteten Binding-Quelle nicht nur Parent oder die visuelle Hierarchie.

Die eigene Fluent-Headless-Probe unter Avalonia 12.2.1 erzeugt ein ContentControl mit einem NameViewModel (Name = Owner) als DataContext und einem TextBlock als direktem Content. Der TextBlock bindet Name über eine OneWay-ReflectionBinding. Nach dem Anzeigen ist ContentControl der logische Owner (Parent), aber dessen tatsächlich erzeugter ContentPresenter ist der visuelle Parent (GetVisualParent). Die drei Beziehungen werden im Prüfprogramm direkt an denselben Objektinstanzen überprüft.

| Aktion im Prüffall | Logischer Parent | Visueller Parent | Effektive Anzeige |
| --- | --- | --- | --- |
| Direktes Control als Content | ContentControl | ContentPresenter | Owner |
| Presenter.DataContext = eigenes Objekt | ContentControl | ContentPresenter | Presenter |
| Owner.Name ändert sich | ContentControl | ContentPresenter | Presenter |
| Presenter.ClearValue(DataContextProperty) | ContentControl | ContentPresenter | Owner changed |
| Content = Item mit DataTemplate | ContentControl | ContentPresenter | Item |
| Item.Name ändert sich | ContentControl | ContentPresenter | Item changed |

Der ContentPresenter verwendet für sein Kind die logischen Kinder des registrierten Hosts, setzt aber den Vererbungs-Parent auf sich selbst und fügt das Kind seinen visuellen Kindern hinzu. Bei direktem Control-Inhalt ohne ContentTemplate entfernt er seinen lokalen DataContext; bei Dateninhalt mit ContentTemplate setzt er den Kontext auf das dargestellte Objekt. Darum kann sich die Binding-Quelle ändern, ohne dass sich die logische oder visuelle Zuordnung ändert. Die Aktion Presenter.DataContext dient hier ausdrücklich als Diagnose, nicht als Empfehlung, interne Theme-Elemente zu manipulieren: Ein erneuter Aufbau des Templates oder des Contents kann diesen Kontext ersetzen.

Für einen Fehler in einer eigenen View prüfe die Quellinstanz des Bindings, die Wertquelle des DataContext und die beiden Parent-Beziehungen getrennt. Das vorhandene Binding-Beispiel sowie der [ContentControl-Artikel](https://maikho.github.io/Maiks-UI-Casebook/de/controls/content-control/) zeigen die reguläre Verwendung. Die Prüfung deckt dieses konkrete Fluent-Template, einen direkten TextBlock und einen mit FuncDataTemplate erzeugten TextBlock ab; sie beweist keine allgemeine Gleichheit oder Ungleichheit der Bäume, keine bestimmte RelativeSource-Auswertung und keinen nativen Layout- oder Rendering-Nachweis.

[Eigenes vollständiges Prüfprogramm](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)

## RelativeSource: Welcher Baum wird durchsucht? <!-- casebook:relative-source-tree -->

Ein Binding mit `RelativeSource` und `FindAncestor` sucht ein Steuerelement relativ zum Ziel, nicht das ViewModel direkt. Erst der Pfad `DataContext.Name` liest vom gefundenen Steuerelement das Modell und dessen Name. Das ist hilfreich, wenn ein Steuerelement innerhalb einer Vorlage seinen eigenen DataContext hat, aber gezielt auf einen übergeordneten Kontext zugreifen soll.

Die vorherige Headless-Probe wird um zwei gleichzeitig aktive ReflectionBindings am direkten TextBlock erweitert: `Tag` sucht ausdrücklich `ContentControl` mit `Tree = TreeType.Logical`; `ToolTip.Tip` sucht den `ContentPresenter` mit dem Standardbaum (Visual). Beide lesen `DataContext.Name`. Ein drittes Binding sucht den Presenter absichtlich im logischen Baum.

| Zustand | Erbliches Text-Binding | Logischer Owner (Tag) | Visueller Presenter (Tip) |
| --- | --- | --- | --- |
| Start | Owner | Owner | Owner |
| Presenter.DataContext = Presenter | Presenter | Owner | Presenter |
| Owner.Name = Owner changed | Presenter | Owner changed | Presenter |
| Tip sucht Presenter im logischen Baum | Presenter | Owner changed | Missing presenter (FallbackValue) |

`TreeType.Visual` ist der Standard von RelativeSource. Die ausdrückliche Auswahl von `TreeType.Logical` verwendet einen anderen Ancestor-Tracker. Der angegebene AncestorType ist daher nicht automatisch in beiden Bäumen vorhanden. Im Beispiel ist der ContentPresenter nur der visuelle Parent. Das fehlende Ergebnis führt zur konfigurierten FallbackValue, nicht zur Suche im anderen Baum. Das explizite Binding an den logischen ContentControl bleibt trotz des lokalen Presenter-Kontexts beim gewünschten Owner. Die Probe benutzt Tag und Tip nur als getrennt beobachtbare Ziel-Properties, nicht zur Gestaltung eines Tooltips.

Das ist eine tatsächliche ReflectionBinding-Prüfung mit Fluent 12.2.1; die vier herangezogenen Originaldateien sind in 12.2.2 bytegleich. Keine eigene 12.2.2-Laufzeit-, CompiledBinding-, XAML-Parser-, native Tooltip- oder Screenreader-Prüfung. Das bestehende Beispiel bleibt unverändert. [Prüfprogramm](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs).

## Konverter: DoNothing, UnsetValue und null <!-- casebook:converter-return-values -->

Ein Konverter sitzt zwischen dem Quellwert (hier Name im vorhandenen NameViewModel) und der Ziel-Property. Convert läuft zur Anzeige, ConvertBack beim Rückschreiben einer TwoWay-Bindung. Verwechsle dabei nicht drei unterschiedliche Ergebnisse: einen echten null-Wert, einen fehlenden verwertbaren Wert und die ausdrückliche Anweisung, diese Aktualisierung auszulassen.

Die eigene Headless-Probe bindet einen TextBlock per ReflectionBinding an ein NameViewModel und verwendet zwei bewusst unterscheidbare Ersatztexte. Ein separater TextBox-Prüffall bindet ein zweites NameViewModel mit TwoWay und UpdateSourceTrigger.PropertyChanged. Beide verwenden einen kleinen Testkonverter; das veröffentlichte NameView-Beispiel selbst bleibt unverändert.

| Rückgabe bzw. Aktion | Beobachtetes Ergebnis in Avalonia 12.2.1 |
| --- | --- |
| Convert: gültiger Wert Ready | TextBlock zeigt Ready |
| Convert: BindingOperations.DoNothing | Anzeige bleibt Ready, Quelle enthält hold |
| Convert: AvaloniaProperty.UnsetValue | Anzeige wird Unavailable (FallbackValue) |
| Convert: null | Anzeige wird No name (TargetNullValue) |
| Convert: später wieder gültig | Anzeige wird Recovered |
| ConvertBack: DoNothing bei draft | TextBox zeigt draft; Name bleibt Accepted |
| ConvertBack: BindingNotification mit DataValidationError | Name bleibt Accepted |
| ConvertBack: UnsetValue bei missing | MissingMethodException; Name bleibt Accepted |
| ConvertBack: später gültiger Wert Next | Name wird Next |

Die Richtung ist entscheidend. Beim Hinweg prüft BindingExpression zuerst DoNothing (keine neue Veröffentlichung), dann den echten null-Wert, und zuletzt UnsetValue (FallbackValue, falls konfiguriert). Beim Rückweg kann DoNothing vor der Typkonvertierung abbrechen, ohne die Quelle oder den aktuellen Eingabeentwurf zu ersetzen. Es handelt sich nicht um eine Validierungsfehlermeldung. Ist die Eingabe ungültig, kann ein Konverter entsprechend dem IValueConverter-Vertrag eine BindingNotification mit Fehler zurückgeben; die Probe prüft nur das unterbliebene Rückschreiben, nicht die Darstellung einer Fehlermeldung.

**Achtung bei ReflectionBinding:** UnsetValue im Rückweg ist nicht einfach das Synonym für DoNothing. In der geprüften Version ruft der ReflectionConverter für UnsetValue Activator.CreateInstance(type) auf. Bei einer String-Property löst das eine MissingMethodException aus, bevor der Fallback- oder Setter-Pfad erreicht wird. Die Probe hat diesen Ausnahmefall zunächst ungefangen reproduziert und fängt die erwartete Ausnahme danach gezielt als negative Regression ab. Auch der gepinnte 12.2.2-Quellcode enthält diesen Pfad; mit 12.2.2 wurde diese Probe nicht ausgeführt. Andere Quelltypen, CompiledBinding und native Eingabe sind von diesem Nachweis nicht erfasst.

Für einen absichtlich noch nicht übernommenen Entwurf verwende DoNothing im ConvertBack, wenn wirklich nur der Schreibvorgang entfallen soll. Für fachliche Fehler plane eine separate Validierung und sichtbare Rückmeldung. FallbackValue ist kein universeller Schutz vor dem Überschreiben des ViewModels. Prüfe immer beide Richtungen mit dem tatsächlichen Property-Typ; allein eine unveränderte Anzeige beweist nicht, dass die Quelle unverändert blieb.

[Eigenes vollständiges Prüfprogramm](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)

## Warum sich der zweite Text ändert <!-- casebook:notify -->

PropertyChanged als UpdateSourceTrigger schreibt beim Ändern des Textfelds in Name, nicht erst beim Verlassen des Felds. Der Setter meldet Name und Greeting getrennt. Würde er nur Name melden, wüsste die Grußzeile nicht, dass ihr abgeleiteter Text neu gelesen werden muss.

## Änderungszeitpunkt und UI-Thread trennen <!-- casebook:update-thread -->

UpdateSourceTrigger bestimmt den Zeitpunkt der Übernahme, nicht den Thread. Die BindingExpression behandelt PropertyChanged und LostFocus getrennt. Im Beispiel wird die Name-Property sofort beim Tippen geändert. Rechenarbeit darf im Hintergrund laufen; für direkte Zugriffe auf Controls das Ergebnis über Dispatcher.UIThread zurück an die UI geben. Post stellt die Aktion in die Warteschlange und wartet nicht auf ihre Ausführung. Daraus folgt keine pauschale Garantie für Ereignisse auf fremden Threads oder alle Binding-Varianten.

## LostFocus und Explicit schützen keinen getrennten Eingabeentwurf <!-- casebook:delayed-binding-draft -->

Bei einer TwoWay-Bindung mit `UpdateSourceTrigger=LostFocus` wird die momentan sichtbare Ziel-Property beim Fokusverlust zurückgeschrieben. Mit `Explicit` ist dafür ein ausdrückliches `UpdateSource()` notwendig. In der geprüften `BindingExpression` gibt es hierfür unterschiedliche Rückschreibpfade; die Aktualisierung vom Modell zur Anzeige bleibt in beiden Fällen aktiv. `BindingOperations.GetBindingExpressionBase(control, property)` liefert die aktive Expression, deren `UpdateTarget()` die Quelle erneut liest. Der Trigger ist weder eine eigene Kopie des Entwurfs noch eine fachliche Speichern- oder Abbruchregel.

Die separate Headless-Diagnose verwendet das vorhandene `NameViewModel` mit zwei per `ReflectionBinding` gebundenen TextBoxen und einer Schaltfläche als anderem Fokusziel. Beim Context-Wechsel wird ein neues, separat erzeugtes ViewModel gesetzt.

| Ausgeführte Aktion | Sichtbarer Zieltext | Fachlicher Quellwert |
| --- | --- | --- |
| LostFocus-Feld: Original durch Draft ersetzen, Fokus bleibt | Draft | Original |
| Fokus auf die Schaltfläche setzen | Draft | Draft; Explicit-Feld zeigt ebenfalls Draft |
| LostFocus-Feld: Unsaved tippen, Quelle auf External setzen | External trotz Fokus | External |
| Pending old tippen, DataContext auf New context wechseln, dann Fokus abgeben | New context | altes Modell External, neues New context |
| Explicit-Feld: Explicit draft tippen, Fokus abgeben | Explicit draft | New context |
| Aktive Expression: UpdateTarget() | New context | New context |
| Commit tippen, UpdateSource() aufrufen | Commit; LostFocus-Feld zeigt ebenfalls Commit | Commit |

Ein sichtbarer Text kann also zunächst unübernommen sein und trotzdem durch eine Änderung von außen verschwinden. Wer einen Entwurf über eine Kontextänderung hinweg bewahren oder Abbrechen mit Wiederherstellung anbieten will, modelliert den Entwurf und den bestätigten Wert als getrennte Properties bzw. Objekte und definiert die Konfliktregel ausdrücklich. Auch `UpdateSource()` ist eine Binding-Rückschreibung, kein Datenbank-Commit.

[Ausführbare Prüfung](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs): sieben Zustandsgruppen am echten Fluent-Headless-12.2.1-Pfad, programmatisch erzeugte ReflectionBinding. Drei Originaldateien 12.2.1/12.2.2 sind bytegleich. Keine native Fokus-/IME-/CompiledBinding-/12.2.2-Laufzeit- oder Datenbankprüfung.

## Objektfehler sind nicht automatisch Feldfehler <!-- casebook:validation-scope -->

Bei `INotifyDataErrorInfo` kann `HasErrors` auf einen Fehler im gesamten Objekt hinweisen. Die für ein einzelnes Binding zuständige Avalonia-Komponente fragt dagegen `GetErrors(propertyName)` für genau dessen Quellproperty ab. Ein `ErrorsChanged` mit leerem oder null-Namen veranlasst auch ein einzelnes Binding zur erneuten Abfrage; es bedeutet nicht, dass die Fehler des gesamten Objekts automatisch in jedes Eingabefeld kopiert werden.

Die getrennte Headless-Diagnose benutzt ein kleines Prüfobjekt mit unverändertem Text `Draft`, einer Objektfehlerliste und einer getrennten Property-Fehlerliste. Das echte ReflectionBinding der TextBox ist TwoWay. Die Fehlerlisten und Benachrichtigungen werden kontrolliert unabhängig verändert.

| Aktion | HasErrors am Modell | Fehler am TextBox-Binding |
| --- | --- | --- |
| Anfang ohne Fehler | false | keiner |
| Nur Objektfehler, ErrorsChanged(null) | true | keiner |
| Property-Fehler ergänzen, fremden Namen melden | true | keiner |
| ErrorsChanged("") | true | Field conflict |
| Beide Fehler löschen, richtige Property melden | false | keiner |
| Property-Fehler bei absichtlich falschem HasErrors=false, ErrorsChanged(null) | false | New field conflict |

In allen sechs Fällen bleibt der Text exakt `Draft`. Die absichtlich inkonsistente letzte Zeile ist eine Negativkontrolle: Die Feldanzeige hängt von der Property-Fehlerliste ab und ersetzt nicht den fachlichen Vertrag von `HasErrors`. Halte beide Signale im ViewModel konsistent, zeige Objektfehler getrennt an und prüfe beim Übernehmen alle fachlichen Regeln statt nur die rote Feldmarkierung. Siehe auch das [Formularbeispiel](https://maikho.github.io/Maiks-UI-Casebook/de/examples/display-name-validation/).

[Ausführbare Prüffälle](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs) mit Avalonia 12.2.1/Fluent Linux Headless; drei Originaldateien 12.2.1/12.2.2 bytegleich. Keine allgemeine Formular-, native, Nebenläufigkeits-, CompiledBinding- oder Persistenzprüfung.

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

Zusätzlicher Linux-Headless-Fall: logischer Owner, visuelle Platzierung und tatsächliche DataContext-Vererbung in sechs Schritten am ContentControl, Avalonia 12.2.1. Kein zusätzlicher nativer Test.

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

- [BindingExpression: Signale zur Anzeige](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L449-L497>)
- [BindingExpression: Rückschreiben](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L310-L365>)
- [BindingExpression: Fehlermeldung beim Rückschreiben](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs#L606-L639>)
- [ReflectionConverter: konkreter UnsetValue-Pfad](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/TargetTypeConverter.cs#L147-L174>)
- [IValueConverter-Vertrag](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Converters/IValueConverter.cs#L19-L39>)
- [12.2.2-Quellvergleich: Rückschreiben](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/BindingExpression.cs#L310-L365>)
- [12.2.2-Quellvergleich: ReflectionConverter](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/TargetTypeConverter.cs#L147-L174>)

- [ContentControl: logische Kinder und registrierter Presenter](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs#L140-L163>)
- [ContentPresenter: Vererbungs-Parent, visuelle/logische Kinder und DataContext](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Presenters/ContentPresenter.cs#L525-L588>)
- [StyledElement: expliziter Vererbungs-Parent](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledElement.cs#L509-L512>)

- [RelativeSource 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/RelativeSource.cs)
- [RelativeSource 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/RelativeSource.cs)
- [ReflectionBinding 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/ReflectionBinding.cs)
- [ReflectionBinding 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/ReflectionBinding.cs)
- [LogicalAncestorElementNode 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/ExpressionNodes/LogicalAncestorElementNode.cs)
- [LogicalAncestorElementNode 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/ExpressionNodes/LogicalAncestorElementNode.cs)
- [VisualAncestorElementNode 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/ExpressionNodes/VisualAncestorElementNode.cs)
- [VisualAncestorElementNode 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/ExpressionNodes/VisualAncestorElementNode.cs)

- [Avalonia 12.2.1: BindingExpression](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.2: BindingExpression](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.1: BindingOperations](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/Data/BindingOperations.cs)
- [Avalonia 12.2.2: BindingOperations](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Base/Data/BindingOperations.cs)
- [Avalonia 12.2.1: BindingExpressionBase](https://github.com/AvaloniaUI/Avalonia/blob/12.2.1/src/Avalonia.Base/Data/BindingExpressionBase.cs)
- [Avalonia 12.2.2: BindingExpressionBase](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Base/Data/BindingExpressionBase.cs)

- [Avalonia 12.2.1: IndeiValidationPlugin.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia 12.2.1: BindingExpression.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.1: DataValidationErrors.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DataValidationErrors.cs)
- [Avalonia 12.2.2: IndeiValidationPlugin.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia 12.2.2: BindingExpression.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Data/Core/BindingExpression.cs)
- [Avalonia 12.2.2: DataValidationErrors.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/DataValidationErrors.cs)
