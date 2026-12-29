# ScrollViewer: Einen Ausschnitt aus langem Inhalt zeigen

Ein ScrollViewer zeigt nur den Teil eines Inhalts, für den gerade Platz ist. Im Beispiel bleiben zwei Schaltflächen oben sichtbar; darunter lassen sich vier fiktive Prüfschritte durchscrollen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ScrollViewer**. Zuerst siehst du **01 — Request received**. **Go to end** macht **04 — Review complete** sichtbar, **Back to start** kehrt zum ersten Schritt zurück. Zieh das Fenster höher: Sobald der gesamte Inhalt hineinpasst, bleibt der Scrollbereich am Anfang.

## So hängen die Dateien zusammen <!-- casebook:example -->

Die vier Textzeilen entstehen direkt in der View. Sie sind keine geladenen Daten. Das äußere Grid reserviert eine Zeile für die Schaltflächen und gibt dem ScrollViewer mit `*` den verbleibenden Platz des Fensters. Das StackPanel **im** ScrollViewer ordnet die Schritte an. Ein vertikales StackPanel **um** den ScrollViewer kann ihm dagegen eine unbegrenzte Höhe anbieten. Ohne zusätzliche Höhenbegrenzung entsteht dann möglicherweise kein sichtbarer Überlauf.

{{code path="ScrollAreaView.axaml"}}

Nach dem Laden findet die View das benannte Control. Die Click-Handler lesen dessen Layoutwerte: `Extent` ist die Inhaltsgröße, `Viewport` der sichtbare Ausschnitt und `Offset` die aktuelle Position. Der Abstand bis zum letzten gültigen Anfangspunkt ist die Differenz aus Inhalts- und Ausschnitthöhe, mindestens null. Ein ViewModel oder DataContext ist hier nicht nötig: Die Position ist reiner UI-Zustand und wird nicht gespeichert.

{{code path="ScrollAreaView.axaml.cs" region="jump-to-edge"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Layout-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/layout/)

Der Headless-Test liest die echte Größe von Inhalt und Ausschnitt aus Avalonia. Er klickt beide Schaltflächen und prüft die Position. Die Gegenprobe tauscht den langen Inhalt gegen einen kurzen aus und prüft, dass der Offset null bleibt. Native Touch-Bedienung und Screenreader sind nicht Gegenstand dieses Tests.

## Mausrad- und Touchpad-Eingabe sind nicht der Scroll-Offset <!-- casebook:wheel-input-offset -->

Wenn du auf ein Rad- oder Touchpad-Ereignis reagierst, unterscheide drei Werte:

| Wert | Bedeutung |
| --- | --- |
| `PointerWheelEventArgs.Delta` | Plattformübergreifend aufbereitete Eingabebewegung; nicht direkt der Scrollweg in Pixeln. |
| `ScrollViewer.Offset` | Aktuelle Scrollposition, begrenzt durch Inhalt und Viewport. Für die Navigation im Beispiel maßgeblich. |
| `PointerWheelEventArgs.PlatformDeltaInfo` (ab 12.2.2) | Ursprünglicher Plattformwert mit Format und Einheit, zum Beispiel Windows-`Value120` oder macOS-`Pixels` bzw. `Lines`. Ohne Rohinformation ist die Einheit `None`. |

Im [ScrollContentPresenter von 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Presenters/ScrollContentPresenter.cs#L753-L797) wird der aufbereitete Wert verwendet. Bei physischem Scrollen ist der Faktor im gezeigten Quellstand 50; bei logischem Scrollen bestimmt das Control seine Schrittgröße. Beispiel zur Rechnung: Bei vertikalem `Delta.Y = -1` ergibt sich im physischen Fall zunächst eine Erhöhung des Offsets um 50. Erst Begrenzung auf den tatsächlich überlaufenden Inhalt und gegebenenfalls SnapPoints bestimmen die endgültige Position. Das ist eine Erklärung des Quellcodes, kein fester Vertrag für alle Versionen oder Geräte.

In 12.2.1 besitzt das Ereignis bereits `Delta`, aber noch nicht `PlatformDeltaInfo` oder `IsInertial`. In 12.2.2 ergänzt `IsInertial` die Kennzeichnung der Bewegung nach dem Loslassen der Finger. Für allgemeinen UI-Code bleibt `Delta` die richtige Eingabegröße; die rohe Einheit und sogar die Vorzeichenkonvention können zwischen Plattformen abweichen. Verwende nie beispielsweise den Windows-Rohwert 120 direkt als Pixel-Offset auf macOS. Der Originaltest `Wheel_Event_Has_The_Platform_Delta_Info_Of_The_Raw_Event` zeigt, dass die beiden getrennten Werte beim Weiterreichen erhalten bleiben.

**Prüfgrenze:** Das vorhandene Beispiel und sein Headless-Nachweis bleiben auf Avalonia 12.2.1. Die Hinweise zu 12.2.2 beruhen auf dem Upstream-Quellcode. Den Originaltest haben wir gelesen, aber nicht selbst ausgeführt. Kein Upgrade und kein eigener Rad-/Touchpad-Lauf auf Windows, Linux oder macOS.

Wenn der Thumb beim Ziehen an einer ScrollBar springt, hilft die Diagnose [Ziehen am Track und Layout-Zeitpunkt](https://maikho.github.io/Maiks-UI-Casebook/de/controls/slider/#track-drag-timing). Ein Drag-Vektor ist nicht der Scroll-Offset oder ein unabhängiger Einzelschritt.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: ScrollViewer.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ScrollViewer.cs)
- [Offizielle Anleitung zum ScrollViewer](https://docs.avaloniaui.net/docs/how-to/scrollviewer-how-to)
- [Avalonia PointerWheelEventArgs (12.2.1)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelEventArgs.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelPlatformDeltaInfo.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaInfo.cs)
- [Avalonia PointerWheelPlatformDeltaUnit.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaUnit.cs)
- [Avalonia ScrollContentPresenter.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Presenters/ScrollContentPresenter.cs)
- [Avalonia MouseDeviceTests.Gestures.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Input/MouseDeviceTests.Gestures.cs)
