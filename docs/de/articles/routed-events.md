# Routed Events: Source, sender und Handled

Ein Handler an einem Container kann ein Ereignis beobachten, das ein untergeordnetes Control auslöst. Verwechsle den Sender des Handler-Aufrufs nicht mit der Source des Ereignisses und Handled nicht mit dem Abbruch einer Fachaktion. Das ist besonders wichtig beim Zusammensetzen von Controls, bei Diagnosen und bei der Verarbeitung von Tastatur- oder Zeigereingaben.

## Der Ereignisweg ist keine neue Fachaktion <!-- casebook:route -->

Avalonias Interactive baut den Ereignisweg über InteractiveParent auf, normalerweise den visuellen Elternknoten. Die Ereignisregistrierung bestimmt, ob Tunnel, Bubble oder Direct unterstützt werden. Die Registrierung des einzelnen Handlers wählt die Phasen aus, die ihn interessieren. Dasselbe kombinierte Ereignis läuft im Tunnel vom äußeren Element zur Quelle und danach im Bubble von der Quelle nach außen. Im Beispiel bleibt Source der Button. Der Parameter sender bezeichnet das Element, an dem der Handler aufgerufen wird.

Im Beispiel enthält ein StackPanel (root) einen Border (middle), in dem sich ein Button (leaf) befindet. Wir registrieren ein eigenes Ereignis mit beiden Phasen und ein separates Direct-Ereignis. Die Controls entstehen im Programm auf dem Headless-Dispatcher; dafür ist kein Model oder ViewModel nötig. In einer Anwendung kann die View nach der Initialisierung einen entsprechenden Handler an einem vorhandenen benannten Container registrieren. Die eigentliche Fachaktion gehört in einen Command, nicht in jede beobachtete Ereignisphase.


## Erwartetes Ergebnis und tatsächlicher Ereignisweg <!-- casebook:expected-result -->

Derselbe Handler wird an drei Controls registriert und hört ausdrücklich auf beide Phasen. Jeder Aufruf prüft dieselbe Source-Referenz und zeichnet den tatsächlichen sender, Route und Handled auf. RaiseEvent wird am Kind aufgerufen; es entsteht keine native Eingabe.


| Phase | Sender der Handler-Aufrufe | Source |
| --- | --- | --- |
| Tunnel | root → middle → leaf | leaf |
| Bubble | leaf → middle → root | leaf |
| Direct (separates Ereignis) | nur leaf | leaf |

## Handled ist eine Markierung, kein Rollback <!-- casebook:handled-route -->

Der Border markiert das Ereignis während des Tunnels als Handled. Der vorherige Handler am StackPanel wurde bereits aufgerufen. Normale Handler am Button und spätere reguläre Bubble-Handler erhalten dieses Ereignis nicht mehr. Ein ausdrücklich registrierter Beobachter mit handledEventsToo: true wird während Bubble trotzdem aufgerufen, Handled bleibt true. Nutze das Flag nicht zur Rücknahme eines Commands oder zum Abbruch eines Tasks. handledEventsToo sollte nicht unüberlegt eine weitere Fachaktion auslösen.


## Standardregistrierung und direktes Ereignis <!-- casebook:default-direct -->

AddHandler ohne routes-Argument verwendet Direct | Bubble, nicht Tunnel | Bubble. Der standardmäßig registrierte Handler am StackPanel erhält bei diesem kombinierten Ereignis deshalb genau einen Bubble-Aufruf. Beim separat registrierten Direct-Ereignis wird nur der Handler der Quelle aufgerufen, auch wenn die Eltern dafür Handler registriert haben.


## Vollständiger Beispielcode <!-- casebook:example -->

Die Registrierung definiert die beiden Ereignisse. CreateTree verbindet die drei Controls über Child und Children.

{{code path="Program.cs" region="setup"}}

Der Handler überprüft die Source und protokolliert den tatsächlichen sender und die Route. Die Registrierung erfolgt vor RaiseEvent.

{{code path="Program.cs" region="handlers"}}

Im zweiten Baum markiert der mittlere Handler Handled. Nur der Bubble-Beobachter erhält danach noch den Aufruf.

{{code path="Program.cs" region="handled"}}

Ein neuer Baum zeigt die Standardregistrierung sowie den direkten Aufruf als getrennte Kontrollfälle.

{{code path="Program.cs" region="direct-default"}}

[Vollständiges Beispielprojekt](../../../examples/routed-events/README.de.md)

## Ausführung und Grenzen <!-- casebook:verification -->

Beide gesperrten Varianten mit .NET 10 ausführen: Die Ausgabe enthält sechs geordnete Aufrufe für das kombinierte Ereignis, zwei reguläre Aufrufe gefolgt vom Beobachter des behandelten Ereignisses, einen Standard-Bubble-Aufruf und einen Direct-Aufruf. Das Programm prüft die Folgen sowie die exakte Source-Referenz. Die EventRoute-Implementierungen von Avalonia 12.2.1 und 12.2.2 sind identisch; lediglich die Sichtbarkeit von Interactive.BuildEventRoute ändert sich von protected zu protected internal, nicht der Routingalgorithmus. Das Beispiel nutzt nur öffentliche APIs. Tatsächliche Linux-Headless-Objektereignisse, keine Prüfung nativer Eingaben, von Popup-Template-Routen, der Reihenfolge von Klassenhandlern oder Screenreadern. 17 Paket-/Versionspaare aus bestehenden Lockfiles, alle 17 lokalen NuSpec-Lizenzdeklarationen MIT; keine neuen ausgelieferten Paket-/Versionspaare oder kopierten Fremdquelltexte.

## Quellen <!-- casebook:sources -->

- [Interactive 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Interactivity/Interactive.cs)
- [EventRoute 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Interactivity/EventRoute.cs)
- [Interactive 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Interactivity/Interactive.cs)
- [EventRoute 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Interactivity/EventRoute.cs)
- [Originaltests zu Interactive 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Interactivity/InteractiveTests.cs)
- [RoutedEvent-Registrierung 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Interactivity/RoutedEvent.cs)
