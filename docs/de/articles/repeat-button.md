# RepeatButton: Eine Aktion beim Gedrückthalten wiederholen

Mit einem normalen [Button](https://maikho.github.io/Maiks-UI-Casebook/de/controls/button/) löst du eine Aktion einmal aus. Ein `RepeatButton` kann dieselbe Aktion beim Gedrückthalten wiederholen. Das eignet sich zum Weiterschalten einer Vorschau, aber nicht für Funktionen, die nur einmal ausgelöst werden sollen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **RepeatButton**. Ein kurzer Druck erhöht die Anzeige um einen Schritt. Beim Halten läuft sie nach einer kurzen Pause weiter; Loslassen beendet die Wiederholung. Die Vorschau endet spätestens bei Schritt 8. Öffne das Programm für einen neuen Versuch erneut.

## So hängen die Dateien zusammen <!-- casebook:example -->

`Program.cs` fügt `PreviewStepView` als Reiter ein. `PreviewStepView.axaml` verbindet das Click-Ereignis mit `Advance`. `ClickMode="Press"` löst den ersten Schritt beim Drücken aus, `Delay` wartet 450 ms bis zur Wiederholung und `Interval` setzt den Abstand der folgenden Wiederholungen auf 125 ms. Die Werte sind Einstellungen des Controls, keine gemessenen Zeitgarantien.

{{code path="PreviewStepView.axaml" region="step-view"}}

`PreviewStepView.axaml.cs` lädt die Ansicht. `Advance` speichert den aktuellen Schritt lokal und begrenzt ihn auf 8. Die Begrenzung ist bewusst Teil der Aktion und nicht Teil des Timers. Die Vorschau braucht dafür weder Model noch ViewModel und speichert nichts dauerhaft.

{{code path="PreviewStepView.axaml.cs" region="step-action"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Linux Headless prüft echte Zeigereingabe: Der erste Schritt erfolgt beim Drücken, beim Loslassen endet der gedrückte Zustand ohne weiteren Schritt, und mehrere Eingaben überschreiten das Ende nicht. Das Stoppen des Wiederholungstimers beim Loslassen ist am festgeschriebenen Quellstand geprüft. Zeitgenaue Wiederholung beim Halten, native Tastatur- und Screenreader-Bedienung sowie Touch wurden nicht gemessen.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: RepeatButton.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/RepeatButton.cs)
- [Offizielle RepeatButton-Dokumentation](https://docs.avaloniaui.net/controls/input/buttons/repeatbutton)
