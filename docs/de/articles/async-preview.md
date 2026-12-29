# Asynchrone Vorschau: Alte Ergebnisse verwerfen

Eine Person klickt erst auf **Preview A**, dann auf **Cancel preview** und anschließend auf **Preview B**. Selbst wenn A später fertig wird, soll B auf dem Bildschirm bleiben. Ein Abbruchsignal allein genügt dafür nicht: Der aufgerufene Dienst kann es ignorieren oder bereits zu weit fortgeschritten sein.

## Ergebnis ausprobieren <!-- casebook:expected-result -->

Vom Repository-Stamm aus `dotnet run --project examples/control-basics` starten und **Async Preview** öffnen. Beim Start sieht man `Loading A` oder `Loading B`, nach einem Erfolg `Ready` und das Ergebnis. **Cancel preview** blendet die Vorschau aus und zeigt `Canceled`. Die Demo wartet kurz, um einen Vorgang zu simulieren. Sie liest keine Datei und ruft keinen Dienst auf. Das verspätete Ergebnis lässt sich zuverlässig im Headless-Test nachvollziehen, nicht durch schnelles Klicken.

## Die drei Dateien in Lesereihenfolge <!-- casebook:example -->

**ViewModel:** Der Eingabewert ist hier nur `A` oder `B`. Der Loader liefert einen Vorschautext, daher braucht das Beispiel kein separates Model. Das ViewModel hält den Zustand und eine eindeutige Referenz zur aktiven Anfrage. `Cancel` entfernt diese Referenz, bevor es den Token abbricht. Auch ein zweiter Start ersetzt die aktive Anfrage. Sobald der Loader liefert, prüft das ViewModel direkt vor der Anzeige auf dem UI-Thread die Identität erneut.

{{code path="AsyncPreviewViewModel.cs"}}

**View und Aufruf:** Der Konstruktor erstellt das ViewModel und weist es dem `DataContext` zu. Die beiden Start-Buttons rufen dieselbe Methode mit unterschiedlichem Wert auf. `LastRequest` gibt dem Test den vom Klick tatsächlich gestarteten Task, damit er das verspätete Ergebnis bis zum Ende verfolgen kann.

{{code path="AsyncPreviewView.axaml.cs"}}

**XAML:** Die Klick-Handler starten oder stoppen den Vorgang. Bindings lesen Status und Ergebnis aus dem ViewModel. `x:DataType` erlaubt die Prüfung der Bindings beim Build, erzeugt aber kein ViewModel.

{{code path="AsyncPreviewView.axaml"}}

[Beispielprojekt und Startbefehl](../../../examples/control-basics/README.de.md)

## Async bedeutet nicht Hintergrund-Thread <!-- casebook:async-thread -->

Der Button startet `StartAsync` auf dem UI-Thread. Auch der Aufruf von `load(option, request.Token)` beginnt dort. `ConfigureAwait(false)` verzichtet darauf, die Fortsetzung an den erfassten Kontext zu binden; es verschiebt weder den Loader-Aufruf noch garantiert es einen Threadwechsel. Liefert der Loader sofort einen bereits abgeschlossenen Task, kann der Code nach dem ersten `await` direkt auf dem UI-Thread weiterlaufen. Auch `Ready` bedeutet nur, dass der aktuelle Loader erfolgreich war, nicht dass bereits ein Bildschirmbild gerendert wurde.

| Situation | Was im Beispiel gilt |
| --- | --- |
| Asynchrones Warten auf Datei oder Netzwerk | Einen wirklich asynchronen Dienst awaiten; das Demo-`Task.Delay` simuliert nur das Warten. |
| Teure CPU-Arbeit, etwa große Bildberechnung | Ausdrücklich auf einem Worker ausführen, etwa mit `Task.Run` und kooperativem Abbruch. Keine Controls oder UI-gebundenen Zustände dort verändern. |
| Neues Ergebnis oder Fehler einer alten Anfrage | Erst im Dispatcher-Callback prüfen, ob diese Anfrage noch aktiv ist. Zwischen Queue-Eintrag und Ausführung kann eine neue Anfrage begonnen haben. |

`Cancel()` ist zudem kein Warten auf das Ende des Loaders. Registrierte Cancellation-Callbacks können synchron auf dem aufrufenden Thread ausgeführt werden. Im Demo-Aufbau sollten sie daher kurz bleiben, nicht werfen und keine reentranten Start-/Cancel-Aktionen auslösen. Eine teure oder fehlerhafte Cancellation-Implementierung wäre eine zusätzliche Produktanforderung, die dieses Lehrbeispiel nicht abdeckt.

Versionsbezug: [Avalonia 12.2.1: Dispatcher.InvokeAsync](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs), [.NET 10.0.0: TaskAwaiter](https://github.com/dotnet/runtime/blob/60629d14374c56f1cb51819049ad1fa529307f8d/src/libraries/System.Private.CoreLib/src/System/Runtime/CompilerServices/TaskAwaiter.cs), [.NET 10.0.0: CancellationTokenSource](https://github.com/dotnet/runtime/blob/60629d14374c56f1cb51819049ad1fa529307f8d/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationTokenSource.cs).

## Was der Test abdeckt <!-- casebook:verification -->

Der Headless-Test klickt die echten Buttons. Er hält A gezielt an, bricht ab, lässt B zuerst liefern und schließt erst danach A ab. Der Fake-Loader ignoriert das Abbruchsignal absichtlich. Der Test wartet auf beide abgeschlossenen Tasks und prüft, dass B sichtbar bleibt. Fehler und kooperativer Abbruch erscheinen ebenfalls nicht als fertige Vorschau. Die Reihenfolge kommt aus kontrollierten Tasks, nicht aus Wartezeiten. Kein Test nativer Fenster oder Screenreader. Zusätzlich ersetzen zwei echte Button-Klicks A direkt durch B, ohne vorher Cancel zu klicken; ein späterer Fehler von A darf B nicht überschreiben. Ein sofort abgeschlossener Loader prüft außerdem den UI-Thread beim Aufruf und die sichtbare erfolgreiche Vorschau.

## Quellen <!-- casebook:sources -->

[Avalonia: UI-Thread](https://docs.avaloniaui.net/docs/app-development/threading), [.NET: kooperativer Abbruch](https://github.com/dotnet/docs/blob/main/docs/standard/threading/cancellation-in-managed-threads.md).
