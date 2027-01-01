# Expander: Details auf- und zuklappen

Nutze einen Expander für Zusatzinformationen, die nicht ständig Platz belegen sollen. Der Header bleibt sichtbar, auch wenn der Inhalt geschlossen ist.

## Eigenschaften und Zustand <!-- casebook:type-and-api -->

`Header` benennt den Abschnitt. `IsExpanded` öffnet oder schließt ihn und bindet in Avalonia 12.2.1 standardmäßig in beide Richtungen. Das Beispiel schreibt `Mode=TwoWay` ausdrücklich aus. `ExpandDirection` bestimmt die Öffnungsrichtung; `Down` ist der Standard. Styles können den offenen Zustand mit `:expanded` ansprechen.

## Abgebrochener Wechsel und verspätete Ereignisse <!-- casebook:expander-event-order -->

Ein abgewiesener Expander-Wechsel ist keine abgeschlossene Aktion. Expanding und Collapsing werden beim Coercion-Schritt ausgelöst, also wenn Avalonia den angeforderten Property-Wert überprüft. Setzt ein Handler `e.Cancel = true`, gibt Expander den entgegengesetzten Wert zurück und meldet eine korrigierende Property-Änderung. Das Fluent-Template bindet den internen ToggleButton `ExpanderHeader.IsChecked` per TwoWay an IsExpanded. Prüfe bei einem Veto daher auch den Header und das ViewModel; das Vorhandensein der Bindung garantiert nicht, dass alle drei Werte nach jedem Weg gleich sind.

Im vorhandenen Beispiel ist zunächst nach erfolgreicher Tastatureingabe alles geöffnet. Wir deaktivieren für diese Diagnose ausdrücklich ContentTransition, registrieren vier Ereignishandler und verhindern zuerst das Zuklappen per Header-Klick. Eine ursprünglich angenommene Gleichheit aller drei Zustände scheiterte im echten Test: IsExpanded und ShowDetails blieben true, der Header hatte IsChecked false. Danach lassen wir das Zuklappen per SetCurrentValue zu, verhindern einen programmatischen Öffnungsversuch und lassen ihn anschließend zu. Abschließend setzen wir IsExpanded nacheinander auf false und true, ohne dazwischen Dispatcher-Jobs auszuführen.

| Aktion | IsExpanded / ShowDetails / Header.IsChecked | Tatsächlich gemeldete Ereignisse |
| --- | --- | --- |
| Header-Klick, Zuklappen abgewiesen | true / true / false | Collapsing |
| SetCurrentValue(false), zugelassen | false / false / false | Collapsing ×3, Collapsed |
| SetCurrentValue(true), abgewiesen | false / false / false | Expanding |
| SetCurrentValue(true), zugelassen | true / true / true | Expanding ×4, Expanded |
| Schnell false → true, vor Dispatcher | true / true / true | Collapsing ×4, Expanding ×4 |
| Nach Dispatcher | true / true / true | zusätzlich Expanded ×2, kein Collapsed |

Die mehrfache Coercion im gebundenen Beispiel ist keine allgemeine Aufrufzahlgarantie. Selbst ohne Animation stellt Avalonia die Abschlussereignisse über Dispatcher.UIThread.Post in eine Warteschlange: Beim Ausführen liest jeder Callback den dann aktuellen IsExpanded-Wert. Im schnellen Doppelschritt sind deshalb zwei Expanded-Ereignisse beobachtbar, obwohl der erste angeforderte Wechsel ein Zuklappen war.

Für den UI-Zustand beobachte den tatsächlich wirksamen IsExpanded-Wert und bei einem Veto auch die gebundenen Werte; für fachliche Freigaben verwende einen expliziten Command mit eigener Prüfung. Hänge insbesondere keinen Speichervorgang oder irreversible Fachaktion an die Anzahl von Expanded/Collapsed-Ereignissen. Ein eigener synchronisierender Header oder die Behandlung von Animationen ist nicht Bestandteil dieser Probe. [Routed Events](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/routed-events/) erläutert zusätzlich Handled und Ereignisweiterleitung.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Tab **Expander**. **Connection details** ist sichtbar, **Mode: offline** zunächst nicht. Klicke den Header zum Öffnen. Fokussiere ihn und nutze die Leertaste zum erneuten Umschalten.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**ViewModel:** Der Bool-Wert `ShowDetails` hält nur den UI-Zustand. `PropertyChanged` meldet Änderungen an das Binding. Ein separates fachliches Model braucht dieses Beispiel nicht.

{{code path="DetailsViewModel.cs" region="expanded-state"}}

**View und DataContext:** Der Konstruktor erstellt das ViewModel; das XAML erhält es als `DataContext`. `x:DataType` liefert nur den Typ für das kompiliert geprüfte Binding.

{{code path="DetailsView.axaml.cs" region="create-viewmodel"}}

**XAML:** Der Text steht als Inhalt im Expander. Ein Klick ändert `IsExpanded`, das Binding schreibt den Wert zurück; eine Änderung am ViewModel erreicht denselben Expander.

{{code path="DetailsView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test prüft Anfangszustand, Header, ViewModel-Rückweg, Leertaste und sichtbaren Inhalt. Zusätzlich prüft der vorhandene Fluent-12.2.1-Headless-Test die sechs Zustände oben mit deaktivierter ContentTransition. Der Originalcode und das Fluent-Template sind zwischen 12.2.1 und 12.2.2 unverändert; 12.2.2 wurde hier nur anhand der Quellen geprüft. Keine neue Lieferabhängigkeit. Native Tastaturbedienung, Animationen und Screenreader sind nicht durch diese Probe abgedeckt. Aufklappen speichert nichts; Zuklappen ist keine Zugriffsbeschränkung.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: Expander.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Expander.cs)
- [Avalonia: Expander](https://docs.avaloniaui.net/controls/layout/containers/expander)

- [Expander 12.2.1: coercion, transitions, Dispatcher](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Expander.cs#L221-L339)
- [Fluent Expander 12.2.1: TemplateBinding](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/Expander.xaml#L230-L239)

- [Expander 12.2.2: coercion, transitions, Dispatcher](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Expander.cs#L221-L339)
- [Fluent Expander 12.2.2: TemplateBinding](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent/Controls/Expander.xaml#L230-L239)
