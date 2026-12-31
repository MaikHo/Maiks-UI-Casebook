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

## Headless: Timer-Pause und beendeter Renderthread <!-- casebook:render-timer-lifetime -->

Beim Testen einer View sind ein bestätigter Frame, das Ende einer Test-Session und das tatsächliche Ende eines Renderthreads unterschiedliche Nachweise. In den Avalonia-Versionen 12.2.1 und 12.2.2 rendert Headless standardmäßig auf dem UI-Thread (`ShouldRenderOnUIThread = true`). Setzt der Test diese Option auf `false`, kommt intern ein eigener Render-Timer-Thread zum Einsatz. Das ist keine neue Empfehlung, die Option für normale UI-Tests zu ändern.

| Versionsbefund | Was der Timer beim Pausieren und Beenden tut |
| --- | --- |
| 12.2.1 | Ohne Tick-Callback wartet die Hintergrundschleife auf die nächste Aktivierung. Sie hat keinen eigenen terminalen Dispose-Zustand. Dass gerade nicht gerendert wird, beweist kein Thread-Ende. |
| 12.2.2 | Pausieren und Wiederaufnahme bleiben möglich. Der neue Dispose-Zustand löscht den Callback und weckt die Schleife; diese endet beim nächsten Zustandscheck. Die Headless-Plattform mit eigenem Renderthread ruft Dispose bei Dispatcher-ShutdownFinished auf. Dispose selbst ist kein Join. |

**Eigene begrenzte Gegenprobe:** Mit den tatsächlichen NuGet-Paketen 12.2.1/12.2.2, Linux x64 und .NET 10.0.404/10.0.15, jeweils zwei initiale und zwei finale Locked-Projektläufe. Bei beiden Versionen ist der echte Callback-Thread nach Entfernen des Tick-Callbacks noch am Leben (Join nach 250 ms kehrt mit false zurück); die Wiederaufnahme nutzt dieselbe Instanz. Nur 12.2.2 implementiert IDisposable: nach Dispose endet der Thread innerhalb des fünfsekündigen Join, ein späteres nicht-null Tick wird ignoriert. In 12.2.1 endet der Testprozess regulär, obwohl der Hintergrundthread noch existiert. Das sind Beobachtungen an der Timer-Implementierung, keine Laufzeitmessungen eines ganzen Fensters.

[Optionale Diagnose mit zwei gesperrten Projektständen](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/render-timer-lifecycle/README.de.md). Der direkte Kompilierungsversuch in 12.2.1 auf Konstruktor und Tick scheiterte (CS1729/CS0122); dies ist eine gekennzeichnete **PrivateApi**. Die Diagnose benutzt deshalb Reflexion ausschließlich zum Beobachten der echten internen Implementierung. Baue einen normalen Test oder eine Anwendung nicht auf dieser Reflexion auf. Die Standardbeispiele und ihr Paketgraph bleiben unverändert.

Der zweite Versionsbefund (#23152): Der ServerCompositor nutzt ab 12.2.2 seinen beim Erstellen gebundenen Dispatcher, statt beim Rendern erneut global Dispatcher.UIThread zu beziehen. Der Originaltest prüft, dass ein Frame-Tick auf einem fremden Thread keinen Dispatcher für diesen Thread anlegt. Die benachbarte Prüfung zu #23153 erfasst den tatsächlichen Renderthread und erwartet nach dem App-Shutdown einen erfolgreichen Join. Daraus folgt keine Freigabe beliebiger UI-Aufrufe aus dem Worker. Beide vollständigen Upstream-Headless-Tests wurden hier nur gelesen. Für eigene Test-Sessions: den UI-Aufruf im richtigen Session-/Dispatcher-Kontext starten, die Session ordnungsgemäß beenden und beim Nachweis tatsächlichen Thread-Endes diese Grenze nicht mit einem geschlossenen Fenster oder einer pausierten Anzeige verwechseln.

Primärquellen: [Headless 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Headless/Avalonia.Headless/AvaloniaHeadlessPlatform.cs#L43-L45), [Headless 12.2.2 und Shutdown](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Headless/Avalonia.Headless/AvaloniaHeadlessPlatform.cs#L43-L56), [Timer 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Rendering/SleepLoopRenderTimer.cs#L33-L80), [Timer 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Rendering/SleepLoopRenderTimer.cs#L37-L97), [ServerCompositor 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Rendering/Composition/Server/ServerCompositor.cs#L188-L207), [ServerCompositor 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Rendering/Composition/Server/ServerCompositor.cs#L194-L213), [Original-Threading-Tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Headless.UnitTests/ThreadingTests.cs#L46-L100). Keine native Ausführung oder vollständige Session-Abnahme.

## LayoutTransformControl: Kindmessung und Pixelrundung <!-- casebook:layout-transform-rounding -->

Für eine zoombare HMI-Ansicht unterscheide drei Fälle: Ein `RenderTransform` verändert die Darstellung, nicht den Platzbedarf im Layout. Eine [Viewbox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/viewbox/) skaliert ihren Inhalt passend zum Rahmen. Ein `LayoutTransformControl` berücksichtigt eine explizite Transformation (zum Beispiel `ScaleTransform`) dagegen schon bei der Platzberechnung. Es transformiert die verfügbare Fläche zurück in das Koordinatensystem des Kindes, misst das Kind darin und berechnet aus dessen gewünschter Größe den transformierten Platzbedarf.

**Rechenbeispiel:** Der äußere Platz beträgt 1000 × 700 logische Einheiten; eine gleichmäßige Layoutskalierung von 1,3 ergibt zunächst 1000 / 1,3 ≈ 769,23 und 700 / 1,3 ≈ 538,46 Einheiten für das Kind. Layoutskalierung und Bildschirm-DPI sind unterschiedliche Faktoren. Mit Layout-Rundung auf dem Kind und Bildschirm-Skalierungsfaktor 1 ergibt Aufrunden auf ganze Gerätepixel hier 770 × 539. Bei Bildschirm-Skalierungsfaktor 1,25 hingegen beträgt das rechnerische Ergebnis 769,6 × 539,2 logische Einheiten (je Achse: aufrunden nach Multiplikation mit dem DPI-Faktor, dann zurückteilen). Das sind Rechenwerte, keine gemessenen Fenstergrößen.

| Version | Verhalten im LayoutTransformControl |
| --- | --- |
| 12.2.1 | Die rücktransformierte Messgröße wird ungerundet an das Kind übergeben. Die spätere Anordnung kann durch Layout-Rundung größer ausfallen. |
| 12.2.2 | Die Messgröße wird bei aktivierter Rundung am **Kind** aufgerundet. Beim Vergleich mit `DesiredSize` wird auch die gerundete verfügbare Größe berücksichtigt. Dadurch löst ein Wachstum allein durch Rundung nicht die zusätzliche Vergrößerung und Neuzentrierung der Arbeitsfläche aus. |

Der Rundungshelfer berücksichtigt `child.UseLayoutRounding` und die Skalierung des Layout-Roots des Kindes (ohne Root 1,0); bei deaktivierter Rundung bleibt die Größe unverändert. Setze daher nicht blind am äußeren Container eine feste Pixelgröße oder deaktiviere die Rundung für die ganze Anwendung. Bei Textumbrüchen, unerwartetem Abschneiden oder einem Versatz nach Zoom zuerst verfügbare Messgröße, `DesiredSize`, Größe im Arrange-Schritt und Bildschirm-Skalierung getrennt beobachten.

Die [Originaltests zu #22718](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/LayoutTransformControlTests.cs#L346-L405) vergleichen für 1,3, 1,15 und 0,85 die tatsächlich an eine Probe übergebenen Measure-/Arrange-Größen und prüfen zusätzlich unterschiedliche Rundungseinstellungen von Container und Kind. Das ist keine Garantie für identische Pixel oder jedes beliebige Layout. Belege: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/LayoutTransformControl.cs#L62-L145), [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/LayoutTransformControl.cs#L63-L149), [Rundung am Kind](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/LayoutTransformControl.cs#L248-L258), [DPI-Rundungshelfer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Layout/LayoutHelper.cs#L138-L163). Diese Versionsaussagen stammen aus der Quellensichtung; das Formularbeispiel wurde nicht verändert, und diese Upstream-Tests wurden im Casebook nicht selbst ausgeführt.

## Hit Testing: Geometrie vor gemeinsamem Lesen vollständig initialisieren <!-- casebook:geometry-path-initialization -->

Ein Kreis in einer HMI-Ansicht belegt ein rechteckiges Layout-Areal. Ein Klick in die Ecke dieses Rechtecks liegt aber nicht automatisch in der gefüllten Kreisform. Unterscheide das Layout-Rechteck (`Bounds` des Controls), die Begrenzung der Geometrie, die tatsächliche gefüllte bzw. umrandete Fläche und den gerenderten Frame. Ein Layouttest alleine prüft weder Hit Testing noch Renderpixel.

Ein weiterer Unterschied liegt im internen Skia-Backend: Selbst eine scheinbar rein lesende Pfadoperation kann anfangs einen verzögert aufgebauten Pfad oder einen Begrenzungscache initialisieren. Rendering und Hit Testing teilen sich solche Pfade. Das ursprüngliche Problem [Avalonia #22391 / Korrektur #22702](https://github.com/AvaloniaUI/Avalonia/pull/22702) betrifft insbesondere SkiaSharp 4.x; der Upstream-Bericht beschreibt Ausnahmen oder native Abstürze bei konkurrierender Initialisierung. Die Versionsquellen bestätigen die folgenden Änderungen:

| Geometrie | 12.2.1 | 12.2.2 |
| --- | --- | --- |
| Rechteck und Ellipse | Nach dem Aufbau wird der StrokePath direkt zugewiesen. Das vorgegebene Rechteck dient als Geometrie-Bounds. | Der Pfad durchläuft vor der Zuweisung den vorhandenen Initialisierungshelfer. |
| Gruppe | Der zusammengeführte StrokePath wird direkt zugewiesen; ein separat benötigter FillPath wird bereits initialisiert. | Auch der StrokePath wird initialisiert; bei gemeinsamer Füll-/Strichgeometrie profitieren beide. |
| Kombination | Strich- und Füllpfad werden direkt zugewiesen, auch wenn einer leer oder null ist. | Beide Pfade durchlaufen den null-toleranten Initialisierungshelfer. |
| Transformation | Der geklonte Strichpfad wird zugewiesen und anschließend transformiert; ein eigener FillPath wird bereits initialisiert. | Erst klonen und transformieren, dann den Strichpfad initialisieren und zuweisen. |

Der [interne Helfer CachePathBounds](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/GeometryImpl.cs#L39-L46) liest `SKPath.Bounds`, um den noch ausstehenden Aufbau und den Lazy-Cache vor der gemeinsamen Verwendung abzuschließen. `TightBounds` zur Berechnung enger Kurvenbegrenzungen bleibt davon getrennt. Das ist keine neue öffentliche Avalonia-API und kein Versprechen, dass beliebige Geometrie-Änderungen oder Control-Zugriffe von Hintergrundthreads sicher wären.

**Diagnose:** Bei einer falschen Klickfläche zuerst Layout, Füllung, Strich, Transformation und Koordinaten prüfen. Bei einem sporadischen Absturz mit konkurrierenden Leseoperationen zusätzlich exakte Avalonia-/SkiaSharp-Version, Backend und Stacktrace erfassen; den Befund gegen den gepinnten Upstream-Fix prüfen, statt das Layout mit festen Größen zu verändern oder einen internen Skia-Helfer als Workaround nachzubauen. Das [PathIcon-Beispiel](https://maikho.github.io/Maiks-UI-Casebook/de/controls/path-icon/) zeigt gemeinsamen Geometriegebrauch, nicht den Nachweis vollständiger Threadsicherheit.

**Originalprüfungen:** Der [Rechteck-/Ellipse-Test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/HitTesting.cs#L18-L50) verwendet 100 × 100 logische Einheiten; (10,10) trifft nur das Rechteck, (50,50) beide Formen und (101,50) keine. Die [gemeinsame Prüfmethodik](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/HitTesting.cs#L298-L324) kontrolliert bei SkiaSharp 4.x den ausstehenden Builder vor dessen erster Leseoperation, führt Füll-Hit-Test und Zeichnen parallel aus und vergleicht die Pixelfarbe. Die [PathGeometry-Prüfung](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/PathGeometryTests.cs#L9-L38) deckt Kurven, Striche, Transformation und Gruppen ab, die [Kombinationsprüfung](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Skia.UnitTests/CombinedGeometryImplTests.cs#L8-L33) leeren bzw. fehlenden Strichpfad und Kurven.

[Gepinnter Helfer in 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/GeometryImpl.cs#L39-L46) · RectangleGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/RectangleGeometryImpl.cs#L12-L22) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/RectangleGeometryImpl.cs#L12-L22) · EllipseGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/EllipseGeometryImpl.cs#L12-L22) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/EllipseGeometryImpl.cs#L12-L22) · GeometryGroupImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/GeometryGroupImpl.cs#L13-L56) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/GeometryGroupImpl.cs#L13-L56) · CombinedGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/CombinedGeometryImpl.cs#L12-L23) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/CombinedGeometryImpl.cs#L12-L23) · TransformedGeometryImpl: [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Skia/Avalonia.Skia/TransformedGeometryImpl.cs#L16-L37) / [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Skia/Avalonia.Skia/TransformedGeometryImpl.cs#L16-L37). Quellen und Originaltests wurden gelesen und verglichen; diese parallelen Skia-Tests wurden im Casebook **nicht** selbst ausgeführt. Kein selbst reproduzierter nativer Absturz, keine Änderung des Beispiel- oder Lieferpaketgraphen.

## RenderTransform: Drehpunkt und Änderungsereignis <!-- casebook:rotate-center-changed -->

Bei einer beweglichen HMI-Anzeige kann der Drehpunkt eines Zeigers nachträglich angepasst werden. Eine neu berechnete Matrix, die Meldung über die Änderung und das tatsächlich gezeichnete Bild sind drei verschiedene Dinge. Wenn eigener Code eine Matrix speichert und nur auf `Transform.Changed` reagiert, kann dieser Cache in Avalonia 12.2.1 bei einer Änderung von `CenterX` oder `CenterY` veraltet bleiben, obwohl `RotateTransform.Value` beim direkten Lesen bereits korrekt ist.

Eine eigene kleine Diagnose erzeugt einen RotateTransform mit 90° und transformiert den Punkt (10,0). Sie speichert die anfängliche Matrix und aktualisiert sie ausschließlich im Changed-Handler. Beide tatsächlichen NuGet-Versionen liefern die gleichen mathematischen Punktkoordinaten, melden aber unterschiedliche Ereignisse:

| Schritt | Direkt gelesener Wert (beide) | 12.2.1: Changed-Anzahl / Cache | 12.2.2: Changed-Anzahl / Cache |
| --- | --- | --- | --- |
| Anfang | (0,10) | 0 / (0,10) | 0 / (0,10) |
| CenterX = 10 | (10,0) | 0 / (0,10) | 1 / (10,0) |
| CenterY = 5 | (15,5) | 0 / (0,10) | 2 / (15,5) |
| CenterY erneut 5 | (15,5) | 0 / (0,10) | 2 / (15,5) |
| Angle = 180 | (10,10) | 1 / (10,10) | 3 / (10,10) |

12.2.1 beobachtet im Konstruktor nur Angle; die Matrixberechnung berücksichtigt dennoch beide Center-Werte. Seit 12.2.2 löst der Property-Change-Pfad auch bei geänderten Center-Werten Changed aus. Zusätzlich registriert Transform.RaiseChanged die Invalidierung bei allen Compositors, an denen die Ressource bereits hängt. Die separate MatrixTransform-Kontrolle meldet bei beiden Versionen die erste neue Translation einmal, eine gleiche zweite nicht. Die Koordinaten hier beziehen sich nur auf die Matrix, nicht auf den zusätzlich vom Visual festgelegten RenderTransformOrigin oder Layout-Koordinaten.

**Diagnose:** Bei einer veralteten Anzeige erst tatsächlichen Property-Wert, die Matrix und die abonnierten Events prüfen, dann getrennt einen gerenderten Frame. Ein ViewModel oder Layout-Workaround ist für diese Objektprüfung nicht erforderlich. [Optionale ausführbare C#-Diagnose](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/rotate-center/README.de.md) mit zwei gesperrten Projektständen; Linux x64, .NET SDK 10.0.404/Runtime 10.0.15. Je fünf Drehpunktzustände plus Matrix-Kontrolle. Kein eigener Pixel-, Renderthread-, Layout- oder nativer Fenster-Test, kein Upgrade der bestehenden Beispiele.

Quellen: RotateTransform [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/RotateTransform.cs#L33-L94) und [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/RotateTransform.cs#L91-L103); MatrixTransform [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/MatrixTransform.cs#L20-L49) und [12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/MatrixTransform.cs#L47-L57); [Transform.RaiseChanged 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Transform.cs#L43-L50). Compositor-Verhalten ist Quellenbefund, nicht Bestandteil des eigenen Objekt-Tests.

## DropShadowDirectionEffect: Winkel, Offset und unveränderlicher Schnappschuss <!-- casebook:shadow-direction-snapshot -->

Ein Schatten ist ein Rendering-Effekt, keine zusätzliche Layout-Spalte. Für ein Control wie Border kannst du zwischen `DropShadowEffect` (explizites `OffsetX` und `OffsetY`) und `DropShadowDirectionEffect` (Richtung in Grad und Tiefe) unterscheiden. Die Offsetwerte sind nicht Richtung und Tiefe: Es sind unterschiedliche Größen.

Die beabsichtigte Konvention in Avalonia 12.2.2 misst Winkel entgegen dem Uhrzeigersinn, mit mathematisch positiver Y-Achse nach oben. In UI-Koordinaten wächst Y nach unten: Daher gilt `x = Tiefe * cos(Winkel)` und `y = -Tiefe * sin(Winkel)` (vorher Grad in Radiant umrechnen). Ein positiver vertikaler Offset verschiebt nach unten.

**Quellenprüfung:** Der [veränderliche Effekt in 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Effects/DropShadowEffect.cs) verwendet für Y den positiven Sinus und übergibt bei `ToImmutable()` die beiden berechneten Offsets an den Konstruktor für Richtung und Tiefe. Der [unveränderliche Typ in 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Media/Effects/IDropShadowEffect.cs) interpretiert diese Argumente anschließend als Winkel und Tiefe. In [12.2.2 beim veränderlichen Effekt](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Effects/DropShadowEffect.cs) und [unveränderlichen Effekt](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Media/Effects/IDropShadowEffect.cs) sind das Y-Vorzeichen und die Übernahme von Richtung und Tiefe korrigiert. Die [Originalregressionstests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Media/EffectTests.cs) prüfen Offsets und Schnappschusseigenschaften. Die folgende eigens geschriebene Probe verwendet die tatsächlichen Pakete, keinen kopierten Testcode.

| Richtung bei Tiefe 8 | 12.2.1 veränderlich X/Y | 12.2.1 unveränderlich X/Y | 12.2.2 beide X/Y |
| --- | --- | --- | --- |
| 0° | (8, 0) | (0, 0) | (8, 0) |
| 30° | (6,928; 4) | (3,971; 0,483) | (6,928; −4) |
| 120° | (−4; 6,928) | (6,911; −0,483) | (−4; −6,928) |
| 300° | (4; −6,928) | (−6,911; −0,483) | (4; 6,928) |

Gemessene numerische Eigenschaften, auf drei Nachkommastellen gerundet. Die Probe prüft außerdem das unveränderliche Richtungs-/Tiefenpaar und die Übernahme von Farbe, Deckkraft und Unschärferadius. Der explizite X/Y-Kontrollfall bewahrt in beiden Versionen die Offsets (−2,5; 6) im Schnappschuss, auch nachdem Y der Quelle auf −7 geändert wurde; ein direkt erzeugter unveränderlicher 45°-Effekt zeigt unabhängig davon das unterschiedliche Y-Vorzeichen.

**Anwendung:** Brauchst du in einem Avalonia-12.2.1-Beispiel berechenbare Richtungen, ermittle die gewünschten UI-Offsets ausdrücklich und verwende den Effekt mit expliziten Offsets, nachdem die tatsächliche Paketversion geprüft ist. Bei Winkeln in 12.2.2 die entstehenden Offsets und den Schnappschuss vergleichen, nicht nur die ursprünglichen Eigenschaften abfragen. Die Werte des Effektobjekts sind kein Nachweis gerenderter Pixel, Trefferflächen oder Layoutgröße; die tatsächliche Darstellung separat prüfen.

[Vollständige optionale Probe mit beiden gesperrten Paketprofilen](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/tests/shadow-direction). Zwei tatsächliche .NET-10-Konsolenprofile mit je sechs Fällen, ohne Plattforminitialisierung oder Rendering eines Frames. Keine neue Lieferabhängigkeit, keine Native- oder Pixelprüfung.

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
