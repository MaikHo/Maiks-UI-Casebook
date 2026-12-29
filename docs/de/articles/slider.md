# Slider: Wertebereich, Schrittweite und Einrasten

Ein Slider eignet sich, wenn man einen Vorschauwert schnell verändern möchte. Ein Raster erleichtert die Bedienung. Wenn deine Anwendung ausschließlich bestimmte Werte speichern darf, prüfe sie zusätzlich im ViewModel oder in der Fachlogik.

## Typ und Eigenschaften <!-- casebook:type-and-api -->

Avalonia 12.2.1: `Slider` erbt von `RangeBase`. `Minimum` und `Maximum` begrenzen den Bereich, `Value` ist der aktuelle Wert. `SmallChange` ist die angeforderte Änderung per Pfeiltaste. Bei aktivem `IsSnapToTickEnabled` rastert der Slider diese Änderung beim Bedienen; ohne ausdrücklich gesetzte `Ticks` gibt `TickFrequency` den Abstand der Rasterpunkte an. Würde der Pfeilschritt zurück auf denselben Rasterpunkt runden, sucht die Tastaturbehandlung den nächsten Punkt in der gewählten Richtung. Auch gebundene Werte begrenzt `RangeBase.Value` auf den Wertebereich. Das Raster rundet sie aber nicht automatisch auf einen Rasterpunkt.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Starte vom Repository-Stamm mit `dotnet run --project examples/control-basics` und öffne **Slider**. Der Regler beginnt bei 20 %. Fokussiere ihn. Rechts führt im Beispiel zu 30 %, links wieder zu 20 %. Der Headless-Test setzt anschließend den ViewModel-Wert direkt auf 23 %. Der Regler und die Prozentanzeige übernehmen 23 %, obwohl dort kein Rasterpunkt liegt.

## Beispiel: Vorschauwert an die View binden <!-- casebook:example -->

**ViewModel:** `PreviewValue` hält einen einzelnen Wert vom Typ `double`. Der Setter informiert die View bei einer Änderung. Das Beispiel braucht kein separates Model und speichert nichts.

{{code path="SliderPreviewViewModel.cs"}}

**View-Code:** Der Konstruktor erstellt das ViewModel und weist es dem `DataContext` zu. Das `x:DataType` im XAML prüft die Bindungen beim Build, erzeugt aber kein ViewModel.

{{code path="SliderPreviewView.axaml.cs"}}

**XAML:** TwoWay verbindet `Value` mit `PreviewValue`. Links und rechts auf der Tastatur wirken über den fokussierten Slider. Die Textzeile liest denselben Wert und ergänzt die Einheit.

{{code path="SliderPreviewView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Typische Fehler <!-- casebook:diagnosis -->

Springt die Tastatur um 10 statt um 2? Im Beispiel setzt `SmallChange` den angeforderten Schritt und `TickFrequency` das Raster; das sind verschiedene Einstellungen. Landet ein aus Daten übernommener Wert zwischen Rasterpunkten, ist das kein Widerspruch. Das Raster gehört zur Bedienung. Nutze eine ausdrücklich erklärte Fachregel, wenn du diese Werte nicht zulassen willst.

## Pointer Capture beim Ziehen <!-- casebook:pointer-drag -->

Beim Slider entsteht der Vorschauwert durch `Value`, nicht durch den Hover-Zustand des `Thumb`. Ein Ziehvorgang kann weiterhin Eingaben liefern, während der Pointer über der Track-Fläche statt über dem Thumb liegt. In 12.2.1 kann `Slider.IsPointerOver` dabei fälschlich auf `false` wechseln. Die Korrektur ab 12.2.2 berücksichtigt die gemeinsamen visuellen Vorfahren von Capture und Hit-Test. Im Originaltest mit eingerastetem Slider bleibt der Slider beim Ziehen über dem Track Pointer-Over, der Thumb dagegen nicht; beim Ziehen aus dem Slider heraus bleibt das übergeordnete Panel Pointer-Over, der Slider nicht.

Für Diagnose und eigenes HMI-Verhalten: Zuerst getrennt beobachten, welches Element `e.Pointer.Captured` meldet, ob der Pointer geometrisch noch über dem Slider liegt, welcher Wert über die TwoWay-Bindung im ViewModel ankommt und wann tatsächlich Release oder Capture-Verlust eintritt. Wenn nur die visuelle Anzeige umspringt, muss nicht die Bindung defekt sein. Nutze Hover nicht als Abschluss- oder Freigabebedingung für eine fachliche Aktion. Das bestehende Beispiel bleibt ein reiner Vorschauwert und speichert nichts. Die [Button-Referenz: Pointer Capture und Hover unterscheiden](https://maikho.github.io/Maiks-UI-Casebook/de/controls/button/#pointer-capture) zeigt die Regeln einschließlich Geschwister- und Fremdroot-Fällen.

## Prüfnachweis <!-- casebook:verification -->

Die Headless-Probe prüft Start und Textanzeige, Rechts und Links am fokussierten Standard-Slider sowie die Änderung auf 23 % aus dem ViewModel. Pointer-Gesten, native Fenster, alternative Themes und Screenreader sind nicht Teil dieses Tests. Eigenes MIT-Beispiel, keine neuen Pakete oder Assets.

Zusätzlicher Versionsbefund: Originalquellcode 12.2.1/12.2.2 und Originaltests #22657 verglichen; diese Pointer-Capture-Fälle wurden nicht selbst auf 12.2.2 oder nativ ausgeführt. Die Versionsbeschreibung ist nicht Teil des bestehenden 12.2.1-Beispieltests.

## Quellen <!-- casebook:sources -->

- [Slider.cs: Tastatur und Raster](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Slider.cs)
- [RangeBase.cs: Bereich und aktueller Wert](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/RangeBase.cs)

- [Pointer-Over-Logik 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L121-L124)
- [Pointer-Over-Logik 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerOverPreProcessor.cs#L122-L136)
- [Original-Headless-Tests: Button und Slider](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/InputTests.cs#L72-L171)
