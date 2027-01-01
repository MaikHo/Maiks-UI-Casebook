# TextBox: Zeilenwechsel, sichtbaren Umbruch und Nur-Lesen unterscheiden

**Title** ist einzeilig, **Notes** kann mehrere Zeilen aufnehmen und **Reference** zeigt einen Wert an, den man nicht bearbeiten kann.

## Welche Eigenschaft macht was? <!-- casebook:type-and-api -->

Enter verändert den gespeicherten Text nur, wenn `AcceptsReturn` einen Zeilenwechsel erlaubt. `TextWrapping` steuert die Darstellung von langem Text. Ein sichtbarer Umbruch fügt kein Zeilenwechselzeichen in `Text` ein. `IsReadOnly` verhindert die Bearbeitung in diesem Control; es ersetzt keine Validierung oder Berechtigungsprüfung.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **TextBox**. Tippe in beiden Eingabefeldern A, Enter und B. In Title steht AB, in Notes stehen A und B auf zwei Zeilen. Beim Tippen in Reference bleibt der Wert erhalten.

## Wo gehört welcher Ausschnitt hin? <!-- casebook:example -->

Die drei Felder und ihre Beschriftungen stehen in `TextEntryView.axaml`. Für diesen Vergleich halten die Controls ihren Text selbst. Der View-Konstruktor lädt das XAML; dafür braucht es weder ein ViewModel noch einen DataContext. Wenn der Wert außerhalb der View gebraucht wird, binde ihn an die fachlich zuständige Eigenschaft.

{{code path="TextEntryView.axaml" region="text-entry-fields"}}

Der Konstruktor in `TextEntryView.axaml.cs` lädt diese Felder aus dem XAML. Der vorhandene Starter erzeugt die View beim Aufbau der Reiter.

{{code path="TextEntryView.axaml.cs" region="load-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test sendet Tastatureingaben und prüft das gespeicherte Zeilenwechselzeichen sowie den unveränderten Nur-Lesen-Wert. Sichtbarer Umbruch, native Eingabemethoden, Touch und Screenreader sind nicht geprüft.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Wenn Undo nach einer verzögerten Bindung verschwindet <!-- casebook:delayed-binding-undo -->

Bei einer `TwoWay`-Bindung mit `Delay` kann die Eingabe im TextBox schon sichtbar sein, während der Wert im ViewModel erst später aktualisiert wird. Meldet das ViewModel denselben Text zurück, handelt es sich nicht um eine neue Benutzereingabe. In Avalonia 12.2.1 konnte dieses verzögerte Echo jedoch als externe Textersetzung behandelt werden und dadurch die Undo/Redo-Historie löschen.

Avalonia 12.2.2 unterscheidet hier anhand des exakten Textvergleichs: Ein identisches Echo löscht die Historie nicht; eine tatsächlich abweichende externe Ersetzung wird weiterhin wie zuvor behandelt. Der [Regressionsfall](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/TextBoxTests.cs#L1475-L1512) bindet den Text an eine Eigenschaft mit 300 ms Verzögerung, bearbeitet ihn, löst den Timer aus und prüft, dass Undo weiterhin zum vorherigen Bearbeitungszustand zurückkehrt.

Bei der Fehlersuche also zunächst prüfen, ob der gebundene Wert nur zurückgemeldet oder tatsächlich verändert wird (etwa durch Normalisierung im Setter). Die Korrektur betrifft nur das identische Echo; sie verspricht keine unveränderte Historie für beliebige externe Textänderungen. Das Casebook-Beispiel bleibt auf 12.2.1 und demonstriert diese Bindung nicht. Der Befund stammt aus dem Versionsvergleich und dem Upstream-Test; dieser Test wurde hier nicht selbst ausgeführt.

## Passwortfelder: Maskierung ist nicht dieselbe Information wie die Accessibility-Rolle <!-- casebook:password-accessibility -->

Ein Passwortfeld besteht weiterhin aus einem `TextBox`. `PasswordChar` legt das Maskierungszeichen fest; `RevealPassword` schaltet die sichtbare Maskierung ab. Der tatsächliche Wert bleibt in `Text`. Deshalb dürfen echte Passwörter weder in Diagnoseprotokolle noch in Beispieldateien gelangen.

In 12.2.1 liefert der [TextBoxAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/Peers/TextBoxAutomationPeer.cs) einen maskierten Wert mit einem Zeichen pro UTF-16-Codeeinheit. Das ist keine gesonderte Kennzeichnung als Passwortfeld. Ab 12.2.2 gibt der [Peer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/TextBoxAutomationPeer.cs) zusätzlich `IsPassword()` zurück und meldet eine Änderung dieser Eigenschaft nur, wenn sich der Maskierungszustand tatsächlich ändert.

Mit dem ausschließlich künstlichen Testtext A1B2:

| PasswordChar | RevealPassword | Peer-Value (beide Versionen) | IsPassword() ab 12.2.2 |
| --- | --- | --- | --- |
| nicht gesetzt | false | A1B2 | false |
| `*` | false | `****` | true |
| `*` | true | A1B2 | false |

Die Kombination aus nicht leerem Maskierungszeichen und deaktiviertem Reveal bestimmt die Rolle, nicht der Inhalt oder der Name des Controls. Der Peer-Wert ist nicht gleich der plattformspezifischen Accessibility-Ausgabe:

| Plattform | Änderung ab 12.2.2 |
| --- | --- |
| Windows (Win32 UIA) | [IsPassword-Eigenschaft](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs); der [Value-Getter](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.Value.cs) liefert bei Maskierung eine leere Zeichenfolge statt der Sternchen aus [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Windows/Avalonia.Win32.Automation/AutomationNode.Value.cs). |
| macOS | [Secure Text Field-Subrole](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/native/Avalonia.Native/src/OSX/automation.mm); der Value-Zugriff über den Peer wird dadurch nicht pauschal entfernt. |
| Linux (AT-SPI) | [PasswordText statt Entry](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.RoleMapping.cs) bei maskiertem Edit-Control. |
| Android | [Password-Kennzeichen](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Android/Avalonia.Android/AvaloniaAccessHelper.cs) und [leerer Node-Text mit Label als Hint](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Android/Avalonia.Android/Automation/ValueNodeInfoProvider.cs) bei Maskierung. |

Bei einer eigenen Passwort-Eingabe zuerst prüfen, ob der passende TextBox-Peer vorhanden ist und ob beim Umschalten der Anzeige die Rolle wie erwartet wechselt. Anschließend auf der tatsächlichen Zielplattform mit einer künstlichen Zeichenfolge den Accessibility-Baum sowie Screenreader-Verhalten prüfen. Keine echten Zugangsdaten und keine Geheimnisse in Logs verwenden. Ein maskierter Peer-Value kann weiterhin die Länge verraten; die Kennzeichnung ist weder Verschlüsselung noch eine Garantie gegen jeden Zugriff auf `Text`.

Die Originaltests für [Peer und Zustandswechsel](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/TextBoxAutomationPeerTests.cs), [AT-SPI-Rollen](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/AtSpiAccessibleHandlerTests.cs) und [Win32-Property und Value](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.IntegrationTests.Win32/Automation/AutomationNodeTests.cs) stützen den Versionsbefund ([PR #23190](https://github.com/AvaloniaUI/Avalonia/pull/23190)). Die Tabelle beschreibt den Quellvertrag, keine eigene native Messung. Das unveränderte Control-Basics-Beispiel nutzt 12.2.1 und enthält kein Passwortfeld; die Upstream-Tests wurden hier nicht selbst ausgeführt.

## MaxLength begrenzt Eingaben, nicht den fachlichen Textwert <!-- casebook:max-length-input -->

Eine TextBox mit MaxLength = 3 lässt beim Tippen von ABCDE nur ABC zu. Aber die Zuweisung Text = "ABCDE" bleibt möglich. MaxLength verhindert also nicht, dass ein ViewModel, ein geladener Datensatz oder anderer Code einen längeren Wert liefert. Auch das nachträgliche Senken von MaxLength verändert den vorhandenen Text in der geprüften Version nicht.

Die [Headless-Probe #438](https://github.com/MaikHo/Maiks-UI-Casebook/issues/438) erzeugt eine eigenständige TextBox im Fenster, setzt den Fokus und übergibt künstliche Text-Input-Ereignisse. Für die Auswahlersetzung wird die Auswahl explizit auf BC gesetzt. Die Längengrenze wird anhand der UTF-16-Codeeinheiten des vorhandenen Textes, der ausgewählten Einheiten und der eingefügten Einheiten berechnet.

| Aktion | MaxLength | Tatsächlicher Text |
| --- | --- | --- |
| ABCDE in leeres Feld eingeben | 3 | ABC |
| Text direkt auf ABCDE setzen | 3 | ABCDE |
| Grenze bei bestehendem ABCDE senken | 2 | ABCDE |
| BC in ABC auswählen, XYZ eingeben | 3 | AXY |
| Emoji U+1F600 in leeres Feld eingeben | 1 | nur hoher Surrogatwert U+D83D |
| e + U+0301 in leeres Feld eingeben | 1 | e |
| ABCDE mit ausgeschalteter Grenze eingeben | 0 | ABCDE |

Das Emoji besteht in UTF-16 aus zwei Einheiten; das Eingabelimit kann es in diesem Pfad mitten im Surrogatpaar abschneiden. Ein einzelner hoher Surrogatwert ist **kein** gültiger Unicode-Skalar. Auch eine Kombination aus Grundbuchstabe und Akzent kann aufgelöst werden. Verwende daher MaxLength für die UI-Eingabegrenze, aber prüfe den fachlichen Wert separat. Wenn sichtbare Zeichen gezählt werden sollen, definiere den Vertrag ausdrücklich, zum Beispiel mit Textbestandteilen in .NET StringInfo; validiere ungültige Unicode-Folgen gesondert vor Persistenz oder Kodierung. Siehe das [Praxisbeispiel Anzeigename](https://maikho.github.io/Maiks-UI-Casebook/de/examples/display-name-validation/).

Der Test erfasst tatsächliche Textwerte nach Headless-KeyTextInput, keinen Pixel- oder nativen IME-/Clipboard-/Screenreader-Pfad. In 12.2.2 wurde die Textersetzungs-/Undo-Behandlung geändert (siehe oben); der MaxLength-Berechnungs- und Abschneidepfad ist unverändert. Kein 12.2.2-Laufzeitnachweis, keine neue Lieferabhängigkeit. Die vollständige Entwicklerprobe steht in [Program.cs](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs).

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [TextBox](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs).

Avalonia 12.2.2: [TextBox-Validator](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs#L678-L689) · [PR #22518](https://github.com/AvaloniaUI/Avalonia/pull/22518).

- [Avalonia 12.2.1: TextBox MaxLength](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs#L600-L608)
- [Avalonia 12.2.1: TextBox input truncation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs#L1217-L1225)
- [Avalonia 12.2.2: TextBox input truncation](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs#L1223-L1231)
