# Layout: Grid und StackPanel sinnvoll kombinieren

Ein Formular soll seine Spalten ausrichten, aber beim Vergrößern nicht die Beschriftungen auseinanderziehen. Dieses Beispiel zeigt, wie das Grid den Platz verteilt und wann ein StackPanel ausreicht.

## Grid für Zeilen und Spalten, StackPanel für eine Richtung <!-- casebook:panel-choice -->

Im Grid stehen Beschriftungen und Inhalte zeilenweise nebeneinander. In der zweiten rechten Zelle stehen zwei Hinweise einfach untereinander. Dafür genügt ein vertikales StackPanel; ein zweites Grid wäre unnötig.

## Welche Spalte wächst? <!-- casebook:column-sizing -->

Auto richtet sich hier nach der breiteren der beiden Beschriftungen. Die Stern-Spalte erhält den verbleibenden Platz nach Beschriftung und Spaltenabstand. Wird das Fenster breiter, bleibt die linke Spalte gleich und das Textfeld rechts wächst. Ein sehr langer Text links kann Auto trotzdem verbreitern. Bei kleiner Breite wechselt das Grid nicht automatisch zu einer Spalte.

## Wo gehört die Anordnung hin? <!-- casebook:where-to-put-code -->

Grid.Row und Grid.Column stehen am Kind im Grid. Die Zählung beginnt bei null; ohne Angabe landet ein Kind in Zeile und Spalte null. Die Anordnung steht in der View. Ein ViewModel wäre erst für bearbeitbaren Anwendungszustand, Validierung oder Speichern nötig, nicht für Abstände.

## Messen ist nicht Anordnen <!-- casebook:measure-arrange -->

Measure erhält eine verfügbare Größe und ermittelt DesiredSize. Arrange erhält danach das Rechteck, in dem das Control angeordnet werden soll. Bei einer Layoutänderung markiert InvalidateMeasure die Messung und Anordnung als ungültig und meldet das bei einem angebundenen LayoutManager an. Die Größe unmittelbar nach einer Änderung zu lesen, ist daher kein Nachweis für das neue Layout. Im Test wird das Layout gezielt aktualisiert, bevor die Bounds der Felder verglichen werden.

## Layout-Rechteck, gerendertes Bild und Snapshot sind verschieden <!-- casebook:headless-render-snapshot -->

Ein korrektes Bounds-Rechteck beweist nicht, welche Pixel bereits gezeichnet wurden. Für einen Bildvergleich muss die Headless-Umgebung den neuen Zustand tatsächlich rendern. Halte den aufgenommenen Frame als eigenen Snapshot, nicht als Verweis auf ein im nächsten Renderdurchlauf wiederverwendetes Pixelarray. Gib die Bitmap nach der Prüfung mit `Dispose` bzw. `using` frei. Ein Headless-Bildvergleich ist weiterhin keine Prüfung eines nativen Fensters.

In Avalonia 12.2.1 wird für jeden Renderdurchlauf ein neuer Framebuffer angelegt. Seit 12.2.2 kann die Headless-Implementierung die vorherige Bitmap wiederverwenden, wenn Größe, DPI und Pixelformat übereinstimmen. Vor dem Zeichnen wird der wiederverwendete Puffer geleert. Der abgeschlossene Frame wird unter einem Lock ausgetauscht; beim Capture wird weiterhin unter demselben Lock eine eigene Bitmap erzeugt. Die Änderung betrifft die interne Pufferverwaltung, nicht die `Bounds` oder die ViewModel-Bindung. Sie ändert auch nicht die Pflicht, den eigenen Snapshot wieder freizugeben.

Eine sinnvolle Gegenprobe nimmt einen Frame mit einer roten Fläche auf, verändert diese auf Grün und rendert erneut. Prüfe sowohl die neue Farbe im zweiten Snapshot als auch die alte Farbe im ersten. Verstecke anschließend die Fläche und prüfe, dass keine alten Farbpixel zurückbleiben. Die [Upstream-Regressionsprüfungen](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/FramebufferTests.cs#L40-L151) prüfen dieses Verhalten einschließlich Pufferwiederverwendung. Die [Lebensdauerprüfung](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/FramebufferTests.cs#L190-L211) prüft auch einen laufenden Frame beim Schließen. Es folgt daraus keine Aussage über beliebige UI-Zugriffe von einem Hintergrundthread.

Das Formularbeispiel unten bleibt bei 12.2.1; seine vorhandene Bounds-Prüfung ist kein Pixeltest. Die Aussagen zu 12.2.2 beruhen auf dem [Vergleich des früheren Quellcodes](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Headless/Avalonia.Headless/HeadlessWindowImpl.cs#L232-L260) mit der [aktuellen Implementierung](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Headless/Avalonia.Headless/HeadlessWindowImpl.cs#L240-L311) und den genannten Originaltests. Diese neuen Laufzeitprüfungen wurden im Casebook nicht selbst ausgeführt.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Öffne den Reiter Layout. Name und Notes bilden links eine Spalte. Ziehe das Fenster breiter: Das rechte Textfeld wächst, die linke Spalte nicht. Unter dem zweiten Label bleiben die Hinweise untereinander. Das Feld ist bedienbar, speichert aber nichts.

## Beispiel: Formular mit zwei Spalten <!-- casebook:example -->

Code der View: Lädt die XAML-Datei. Der Reiter Layout erstellt diese View in Program.cs. Für das Layout wird kein DataContext benötigt.

{{code path="LayoutView.axaml.cs"}}

View: Das äußere Grid ordnet Felder nach Zeilen und Spalten. Grid.Column=1 setzt das Textfeld rechts neben das Label. Der StackPanel in der zweiten rechten Zelle stapelt die Hinweise; er übernimmt nicht die Ausrichtung des gesamten Formulars.

{{code path="LayoutView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Geprüft mit Avalonia 12.2.1: .NET-Build und Linux-Headless-Layoutprüfung bei zwei Fensterbreiten. Kein nativer Fenstertest.

[Canvas: feste Koordinaten und Randabstände](https://maikho.github.io/Maiks-UI-Casebook/de/controls/canvas/) ist eine Alternative, wenn sich die Position bewusst auf eine feste Zeichenfläche bezieht.

## Quellen <!-- casebook:sources -->

- [Avalonia: Work with Grid layouts](<https://docs.avaloniaui.net/docs/how-to/grid-how-to>)
- [Avalonia: Choose a layout panel](<https://docs.avaloniaui.net/docs/layout/choosing-a-layout-panel>)
- [Layoutable: Measure, Arrange, InvalidateMeasure](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Layout/Layoutable.cs#L359-L456>)
- [Grid: MeasureOverride](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L246-L291>)
- [StackPanel: MeasureOverride](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/StackPanel.cs#L228-L269>)
