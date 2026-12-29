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

In 12.2.1 besitzt das Ereignis bereits `Delta`, aber noch nicht `PlatformDeltaInfo` oder `IsInertial`. In 12.2.2 ergänzt `IsInertial` die Kennzeichnung der Bewegung nach dem Loslassen der Finger. Für allgemeinen UI-Code bleibt `Delta` die richtige Eingabegröße; die rohe Einheit und sogar die Vorzeichenkonvention können zwischen Plattformen abweichen. Verwende nie beispielsweise den Windows-Rohwert 120 direkt als Pixel-Offset auf macOS. Der Originaltest `Wheel_Event_Has_The_Platform_Delta_Info_Of_The_Raw_Event` zeigt, dass die beiden getrennten Werte beim Übergang vom Raw-Ereignis zum Pointer-Ereignis erhalten bleiben.

**Prüfgrenze:** Das vorhandene Beispiel und sein Headless-Nachweis bleiben auf Avalonia 12.2.1. Die Hinweise zu 12.2.2 beruhen auf dem Upstream-Quellcode. Den Originaltest haben wir gelesen, aber nicht selbst ausgeführt. Kein Upgrade und kein eigener Rad-/Touchpad-Lauf auf Windows, Linux oder macOS.

Wenn der Thumb beim Ziehen an einer ScrollBar springt, hilft die Diagnose [Ziehen am Track und Layout-Zeitpunkt](https://maikho.github.io/Maiks-UI-Casebook/de/controls/slider/#track-drag-timing). Ein Drag-Vektor ist nicht der Scroll-Offset oder ein unabhängiger Einzelschritt.

## Radereignis über der ScrollBar weiterreichen <!-- casebook:scrollbar-wheel-forwarding -->

Ein Radereignis kann auf dem ScrollBar-Template-Teil statt auf dem Inhalt entstehen. In [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ScrollBar.cs#L291-L309) und [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ScrollBar.cs#L291-L313) markiert die ScrollBar das ursprüngliche, noch unbehandelte Ereignis als `Handled`, wenn ihr Template-Eigentümer ein ScrollViewer mit Presenter ist und die ScrollBar eine visuelle Wurzel besitzt. Anschließend erzeugt sie ein **neues** `PointerWheelEventArgs` und löst es am Presenter aus. Pointer, Position relativ zur Wurzel, Zeitstempel, Modifiers und `Delta` werden weitergegeben; in 12.2.2 zusätzlich `PlatformDeltaInfo` und `IsInertial`. `PointerPointProperties` werden neu konstruiert. Es ist also keine unveränderte Weiterleitung desselben Objekts.

| Beobachtung | Avalonia 12.2.1 | Avalonia 12.2.2 |
| --- | --- | --- |
| Ursprüngliches Ereignis behandelt | ja | ja |
| Dasselbe Ereignisobjekt am Presenter | nein | nein |
| `Delta.Y` → physischer `Offset.Y` in der Probe | −1 → 50 | −1 → 50 |
| Eingesetzte Rohmetadaten am Presenter | API fehlt | `MacOS`, `Pixels`, −8, `IsInertial = true` |
| Bereits behandeltes zweites Ereignis | kein weiterer Presenter-Aufruf | kein weiterer Presenter-Aufruf |

Die [optionale Headless-Diagnose](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/scrollbar-wheel-forwarding/README.de.md) verwendet zwei echte gesperrte Paketstände. Der C#-Code baut ein eigenes kleines ScrollViewer-Template aus Presenter und ScrollBar, einen Inhalt mit 500 Layouteinheiten in einem 100 Einheiten hohen Viewport und prüft das neu erzeugte Ereignis. Die Rohwerte sind ausdrücklich künstlich gesetzt; sie sind keine Messung eines macOS-Touchpads. Ein ViewModel ist hier unnötig: Es geht ausschließlich um das Control-Ereignis und den Layoutzustand. Verwende im eigenen UI-Code `Delta` für allgemeine Bewegung, prüfe Rohmetadaten nur im plattformspezifischen Diagnosepfad und addiere nicht zusätzlich denselben Scrollweg im ViewModel. Normale Event-Handler können bereits behandelte Ereignisse überspringen, und `Handled` allein bedeutet nicht, dass der Inhalt tatsächlich bewegt wurde.

**Prüfgrenze:** Beide Pakete tatsächlich auf Linux x64 mit .NET 10 ausgeführt. Keine native Rad-/Touchpad-Eingabe, keine OS-Messung, keine Behauptung über logisches Scrollen oder horizontalen Shift-Pfad. Reguläres Beispiel weiterhin 12.2.1; keine neue Lieferabhängigkeit.

## ScrollBar-Thumb: gezeichneter Streifen und Trefferfläche <!-- casebook:thumb-hit-area -->

Eine schmale eingeklappte ScrollBar kann ausreichend Layoutplatz zum Ziehen haben, obwohl der sichtbare Streifen nur einen Teil davon belegt. `Thumb.Bounds` beschreibt das Layoutrechteck, nicht zwingend die transformierte Fläche für Zeigereingaben. Ein `RenderTransform` am gesamten Thumb kann dessen Trefferfläche ebenfalls verkleinern.

- **Fluent2 in 12.2.1:** Die [vertikalen und horizontalen Template-Elemente](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent2/Controls/ScrollBar.axaml#L316-L322) skalieren den Thumb selbst beim Einklappen (vertikal die X-, horizontal die Y-Achse).
- **Fluent2 in 12.2.2:** Das [Template](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Themes.Fluent2/Controls/ScrollBar.axaml#L152-L185) lässt ein transparentes Panel in voller Größe bestehen und skaliert nur dessen inneren Border. Aufgeklappt wird die Transformation der Zeichnung entfernt. Die unsichtbare Fläche kann den Klick empfangen, obwohl der Streifen die Stelle nicht bedeckt. Das ist eine Theme-Korrektur, keine Änderung aller ScrollBar-Implementierungen. Die [Upstream-Regressionsprüfung](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Themes.UnitTests/Fluent2ScrollBarTests.cs) prüft beide Richtungen und 40 Layouteinheiten tatsächliche Thumb-Bewegung ab einem Punkt außerhalb des sichtbaren Streifens.

Unsere [eigenständige Entwicklerdiagnose](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/thumb-hit-area/README.de.md) belegt das Prinzip mit realem Avalonia 12.2.1 Headless. Sie führt **nicht** das Fluent2-Theme aus. Der Thumb wird direkt in C# mit eigenem Template erzeugt. `Bounds` bleibt 18×90 (vertikal) beziehungsweise 90×18 (horizontal); die Zeichnung ist ein Drittel so dick. Je Richtung ergibt eine einzelne Ziehbewegung über 30 Layouteinheiten:

| Klickpunkt und Template | DragStarted-Aufrufe | DragDelta auf der Ziehachse |
| --- | ---: | ---: |
| Unskalierte Mitte, ganzer Thumb transformiert | 0 | 0 |
| Sichtbarer Streifen, ganzer Thumb transformiert | 1 | 30 |
| Unskalierte Mitte, nur Zeichnung transformiert | 1 | 30 |

Wenn eine eigene ScrollBar korrekt aussieht, aber Klicks verfehlt, prüfe zuerst Eingabegeometrie und verschachtelte Transformationen, nicht das ViewModel oder die Scrollberechnung. Im vorhandenen Beispiel bleibt die Scrollposition View-Zustand. Ein Thumb-Ziehereignis ist nicht der tatsächliche ScrollViewer-Offset; siehe die [Track-Diagnose](https://maikho.github.io/Maiks-UI-Casebook/de/controls/slider/#track-drag-timing). Der optionale Test besitzt keinen ScrollViewer, keine Animation, keinen Theme-Wechsel und keine native Eingabe; keine eigene 12.2.2-Laufzeit- oder Fluent2-Paketprüfung. Keine neue Lieferabhängigkeit.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: ScrollViewer.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ScrollViewer.cs)
- [Offizielle Anleitung zum ScrollViewer](https://docs.avaloniaui.net/docs/how-to/scrollviewer-how-to)
- [Avalonia PointerWheelEventArgs (12.2.1)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelEventArgs.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/PointerWheelEventArgs.cs)
- [Avalonia PointerWheelPlatformDeltaInfo.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaInfo.cs)
- [Avalonia PointerWheelPlatformDeltaUnit.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Input/Raw/PointerWheelPlatformDeltaUnit.cs)
- [Avalonia ScrollContentPresenter.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Presenters/ScrollContentPresenter.cs)
- [Avalonia MouseDeviceTests.Gestures.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Input/MouseDeviceTests.Gestures.cs)
- [Avalonia ScrollBar.cs (12.2.1)](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/ScrollBar.cs)
- [Avalonia ScrollBar.cs (12.2.2)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/ScrollBar.cs)
