# Projektplan

Maßgeblich für Prioritäten und Abnahme sind die GitHub-Issues.

| Meilenstein | Ergebnis | Issues |
| --- | --- | --- |
| M001 | Ausgangslage und überprüfbare Quellen | [#1](https://github.com/MaikHo/Maiks-UI-Casebook/issues/1), #3 |
| M002 | Gemeinsames Repository, DE/EN-Einstiege | #2, #5 |
| M003 | Versionierter Datensatz, Vorlagen und Katalog | #4, #6 |
| M004 | Eigenschaften, Binding, Elementbäume, Layout, Rendering, Threading, Barrierefreiheit | #7 |
| M005 | Inventar der öffentlichen Standardcontrols; einzeln geprüfte Referenzen | #8, #9 |
| M006 | OneShots und weitere MIT-Kandidaten systematisch prüfen | #10 |
| M007 | Erstes wiederverwendbares Beispiel; Praxisfälle u. a. aus HMI sowie .NET/MVVM und Testarchitektur | #7, #9, #10 |
| M008 | Portabler Skill, deterministische Suche, Vorbereitung für RAG | #6, #11 |
| M009 | Responsive Veröffentlichung, Sprachwechsel, Diagramm-/Linkchecks | #5, #12 |
| M010 | Quellenupdates, Prüfnachweise und Pflege | #12 |

Erstes Paket: #1–#5. Weitere Arbeit folgt den Abhängigkeiten der Issues. Der öffentliche Einstieg und fachliche Inhalte haben je eine getrennte DE- und EN-Datei. Native Ausführung, CI und öffentliche Website werden getrennt geprüft.

Die [Inhaltsstruktur](entscheidungen/001-inhaltsstruktur.md) (#37) verwendet einzelne Markdown-Artikel und gemeinsame Metadaten. Der deterministische Katalog und die Agentensuche folgen daraus als getrennte Ausgaben (#6/#11). Die bestehende Browser-Suche bleibt verfügbar. Fachliche Vertiefung (#7–#9) kann auf stabilen URLs weitergehen.

Das Casebook ist weder eine Avalonia-Distribution noch ein Katalog kommerzieller Controls.

[Veröffentlichungsabnahme und wiederholbarer Pflegeablauf](veroeffentlichungsabnahme.md) dokumentiert den geprüften öffentlichen Stand (#12/#18).

Weiterer Praxisfall: [#48](https://github.com/MaikHo/Maiks-UI-Casebook/issues/48) trennt einen editierbaren Grenzwert von seiner ausdrücklichen Übernahme.

Weiterer Praxisfall: [#50](https://github.com/MaikHo/Maiks-UI-Casebook/issues/50) erklärt Modellauswahl und Detailanzeige mit einer ComboBox.

Fehlerhilfe zum ComboBox-Beispiel: [#52](https://github.com/MaikHo/Maiks-UI-Casebook/issues/52) ergänzt die konkrete Prüfung von Liste, Auswahl und Detailtext.

Control-Referenz: [#64](https://github.com/MaikHo/Maiks-UI-Casebook/issues/64) ergänzt einen ToggleSwitch mit beidseitiger Bindung. Der Schalter zeigt einen Zustand an und speichert keine Einstellung.

Praxisfall [#66](https://github.com/MaikHo/Maiks-UI-Casebook/issues/66): Textentwurf, Binding-Fehler und bestätigten Anzeigenamen getrennt erklären. Abnahme erst mit exakter CI und beiden öffentlichen Artikeln.

Control-Referenz [#67](https://github.com/MaikHo/Maiks-UI-Casebook/issues/67): Slider mit Tastaturbedienung und Wert zwischen zwei Rastermarken; Headless, GitHub-CI und öffentliche Fassungen getrennt prüfen.

Praxisbeispiel [#70](https://github.com/MaikHo/Maiks-UI-Casebook/issues/70): Abbruchsignal und Freigabe zur Anzeige einer asynchronen Vorschau getrennt erklären.
Control-Referenz [#85](https://github.com/MaikHo/Maiks-UI-Casebook/issues/85): Eingabemaske und fachliche Prüfung getrennt belegen; Live-Abnahme in beiden Sprachen nach dem Deploy.

Control-Referenz [#74](https://github.com/MaikHo/Maiks-UI-Casebook/issues/74): CheckBox mit drei Zuständen und TwoWay-Binding; Klickfolge und Rückweg vom ViewModel getrennt vom binären Modus prüfen.

Control-Referenz [#76](https://github.com/MaikHo/Maiks-UI-Casebook/issues/76): RadioButton mit benannten Gruppen über Containergrenzen, unbenannten logischen Geschwistern und eindeutigem Auswahlwert.

Control-Referenz [#79](https://github.com/MaikHo/Maiks-UI-Casebook/issues/79): Expander mit gebundenem UI-Zustand, sichtbarem Inhalt und Tastaturpfad.

Control-Referenz [#81](https://github.com/MaikHo/Maiks-UI-Casebook/issues/81): DatePicker für ein optionales Prüfdatum; leer, Auswahl und Rücksetzen getrennt prüfen.

Control-Referenz [#83](https://github.com/MaikHo/Maiks-UI-Casebook/issues/83): TimePicker für eine optionale Uhrzeit; Popup-Bestätigung, Abbruch, Minutenraster und Rücksetzen getrennt prüfen.

Control-Referenz [#87](https://github.com/MaikHo/Maiks-UI-Casebook/issues/87): TabControl mit getrenntem Kopf- und Inhaltstemplate; Objektbindung, sichtbaren Inhaltswechsel und Rückweg aus dem ViewModel prüfen.

Control-Referenz [#89](https://github.com/MaikHo/Maiks-UI-Casebook/issues/89): TreeView mit gebundener Kindliste, Objektbindung und getrenntem Detailbereich.

Control-Referenz [#91](https://github.com/MaikHo/Maiks-UI-Casebook/issues/91): AutoCompleteBox für lokale Vorschläge; Eingabetext, Anzeige und ausgewähltes Objekt trennen.

Control-Referenz [#93](https://github.com/MaikHo/Maiks-UI-Casebook/issues/93): SplitButton mit Haupt-Command und separater Aktion im Flyout; Öffnen allein darf keine Vorschau auslösen.

Control-Referenz [#95](https://github.com/MaikHo/Maiks-UI-Casebook/issues/95): ScrollViewer mit begrenztem Viewport; Headless prüft Sprung, Rückkehr und Inhalt ohne Überlauf. Native Touch- und Screenreader-Prüfung nicht enthalten.

Control-Referenz [#97](https://github.com/MaikHo/Maiks-UI-Casebook/issues/97): MenuItem trennt sichtbaren Tastaturhinweis und registriertes Kürzel. Linux Headless prüft beide Auslösewege und den gesperrten Command; native Menüs sind nicht geprüft.

Control-Referenz [#99](https://github.com/MaikHo/Maiks-UI-Casebook/issues/99): GridSplitter mit eigener Trennspalte. Headless prüft Ziehen, Tastatur und Mindestbreite.

Control-Referenz [#101](https://github.com/MaikHo/Maiks-UI-Casebook/issues/101): Calendar trennt Anzeigemonat, ausgewählten Zeitraum und gesperrte Tage.

Control-Referenz [#103](https://github.com/MaikHo/Maiks-UI-Casebook/issues/103): RepeatButton trennt ersten Klick, Wiederholung und begrenzte Fachaktion.

Control-Referenz [#105](https://github.com/MaikHo/Maiks-UI-Casebook/issues/105): SelectableTextBlock trennt schreibgeschützte Anzeige, Auswahl und Kopieranforderung.

Control-Referenz [#108](https://github.com/MaikHo/Maiks-UI-Casebook/issues/108): SplitView trennt die Vorschau vom ein- und ausklappbaren Werkzeugbereich. Das Beispiel nutzt Inline und einen ausdrücklich gebundenen Startzustand.

Controls: [#110](https://github.com/MaikHo/Maiks-UI-Casebook/issues/110) erklärt die getrennte Reiterwahl und Inhaltsanzeige mit TabStrip.

Controls: [#112](https://github.com/MaikHo/Maiks-UI-Casebook/issues/112) erklärt Skalierung und Zuschnitt mit Viewbox.

Controls: [#114](https://github.com/MaikHo/Maiks-UI-Casebook/issues/114) erklärt templatisierte Daten und direkt eingebettete Controls im selben Beispiel. Native und öffentliche Abnahme bleiben getrennt.

Controls: [#116](https://github.com/MaikHo/Maiks-UI-Casebook/issues/116) zeigt eine Sammlung ohne Auswahl. ItemsSource, ItemTemplate und ItemsPanel sind getrennt. Headless, native und öffentliche Abnahme getrennt belegen.

Controls: [#118](https://github.com/MaikHo/Maiks-UI-Casebook/issues/118) trennt Beschriftung, Zugriffstaste und Fokusziel. Headless-, native und öffentliche Abnahme getrennt belegen.

Controls: [#120](https://github.com/MaikHo/Maiks-UI-Casebook/issues/120) trennt gespeicherten Zeilenwechsel, sichtbaren Umbruch und Nur-Lesen. Headless prüft Eingaben; native und öffentliche Abnahme separat.

Controls: [#122](https://github.com/MaikHo/Maiks-UI-Casebook/issues/122) dokumentiert ToggleButton-Zustände in DE/EN. Headless-Verhalten und öffentliche Darstellung werden getrennt geprüft.

Controls: [#124](https://github.com/MaikHo/Maiks-UI-Casebook/issues/124) trennt Rahmenstärke, Innen- und Außenabstand. Headless prüft die tatsächliche Lage des Kindes; öffentliche und native Abnahme bleiben getrennt.

Controls: [#126](https://github.com/MaikHo/Maiks-UI-Casebook/issues/126) erklärt Dock-Reihenfolge und Restfläche. Headless vergleicht drei Rechtecke; öffentliche und native Abnahme bleiben getrennt.

Controls: [#128](https://github.com/MaikHo/Maiks-UI-Casebook/issues/128) erklärt gleich große Zellen, Startspalte und ausgeblendete Kinder in UniformGrid. Headless prüft Zellgrenzen; öffentliche und native Abnahme bleiben getrennt.

Controls: [#130](https://github.com/MaikHo/Maiks-UI-Casebook/issues/130) ergänzt RelativePanel und vergleicht benannte Beziehungen mit festen Zeilen und Spalten. Headless, native Darstellung und öffentliches Verhalten getrennt abnehmen.

Controls: [#141](https://github.com/MaikHo/Maiks-UI-Casebook/issues/141) zeigt den Umbruch mit WrapPanel und trennt Karten- und Zeilenabstand. Headless-Verhalten und öffentliche Darstellung getrennt prüfen.

Controls: [#144](https://github.com/MaikHo/Maiks-UI-Casebook/issues/144) erklärt Koordinaten und Randabstände mit Canvas. Headless-Verhalten, öffentliche Darstellung und native Bedienung getrennt prüfen.

Controls: [#149](https://github.com/MaikHo/Maiks-UI-Casebook/issues/149) trennt Kontextanfrage, angezeigtes Menü und ausgelöste Vorschau. Headless belegt den Ablauf, native und öffentliche Abnahme separat.

Control-Referenz [#153](https://github.com/MaikHo/Maiks-UI-Casebook/issues/153): `Image` mit lokaler Zeichnung und zwei Stretch-Varianten. Quellprüfung, Headless-Layout und öffentliche DE-/EN-Abnahme getrennt nachweisen.

Controls: [#168](https://github.com/MaikHo/Maiks-UI-Casebook/issues/168) trennt Richtung, Panel-Abstand, Kind-Margin und Zuschnitt beim StackPanel. Headless-Verhalten und öffentliche Darstellung getrennt belegen.

Controls: [#171](https://github.com/MaikHo/Maiks-UI-Casebook/issues/171) erklärt optionale Dezimaleingaben, Spinner-Schritte und Clipping mit NumericUpDown. Headless-Verhalten und öffentliche Darstellung getrennt belegen.

Controls: [#176](https://github.com/MaikHo/Maiks-UI-Casebook/issues/176) erklärt typisierte `TableView`-Zeilen, Spaltenbindung und Zellvorlage. Auslieferung, Headless-Ausführung und native Prüfung getrennt belegen.

Praxisbeispiel [#178](https://github.com/MaikHo/Maiks-UI-Casebook/issues/178): Ein Button im Zeilentemplate bindet den Command am übergeordneten ViewModel, reicht aber sein konkretes Zeilenobjekt weiter.

Quellensichtung [#136](https://github.com/MaikHo/Maiks-UI-Casebook/issues/136): Numerge.MSBuild als abgekündigtes Build-Werkzeug von Laufzeitpaketen und Controls unterscheiden. Nur Kataloglink; kein Eingriff in die Buildkette.

Quellensichtung [#136](https://github.com/MaikHo/Maiks-UI-Casebook/issues/136): ScottPlot.Avalonia 5.1.59 als kanonischen Katalogeintrag in DE/EN ergänzt. Paketgrenzen und zusätzliche Einrichtung für Linux/macOS sind gekennzeichnet. Keine Abhängigkeit oder Beispielübernahme.

Quellensichtung [#136](https://github.com/MaikHo/Maiks-UI-Casebook/issues/136): RoslynPad 22.1 in DE/EN als Desktop-Anwendung eingeordnet, getrennt vom einbettbaren Morgania-Editor. Installationsvoraussetzung und ungeprüfte Laufzeit gekennzeichnet; keine Abhängigkeit übernommen.

Quellensichtung [#136](https://github.com/MaikHo/Maiks-UI-Casebook/issues/136): Hanuman MVVM Dialogs in beiden Sprachen an den Stable-Vertrag 2.4.0 gebunden. Die Navigation aus der Vorabversion bleibt getrennt; kein weiterer Katalogeintrag und keine Abhängigkeit.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): AvaloniaUIRibbon 1.1.0-beta als historischen NuGet-Eintrag in DE/EN führen. Avalonia 0.10, Menüband und Tastenkürzel im Beispiel, keine Aussage zur Avalonia-12-Laufzeit. Kein Import des Forks oder seiner Assets.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): StaticViewLocator 0.8.0 als Source Generator in DE/EN aufgenommen. Paketformat und Beispielstand getrennt: Analyzer statt Laufzeitkomponente; .NET 10/Avalonia 12.1.5 im Beispiel. Kein Einbau und kein Laufzeitnachweis mit Avalonia 12.2.1.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): PanAndZoom 12.2.0 in DE/EN als NuGet-Verweis ergänzt. Das geprüfte XAML zeigt `ZoomBorder` und die getrennten Koordinatenräume; Paket-Mindestversion und nicht getestete Casebook-Kompatibilität bleiben getrennt. Keine Abhängigkeit übernommen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): RibbonControl.Core 12.0.0 in DE/EN eingeordnet, getrennt vom historischen AvaloniaUIRibbon. Das Hybrid-XAML belegt feste und gebundene Registerkarten; die optionale JSON-Speicherung ist ein eigenes Paket. Keine Übernahme oder Laufzeitprüfung.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): ProMarkdown 0.3.3 in DE/EN eingeordnet. NuGet-Vertrag und Beispiel trennen: Core verlangt mindestens Avalonia 12.2.2; der Beispiel-Editor nutzt zusätzlich AvaloniaEdit/TextMate. Keine Übernahme oder Laufzeitprüfung.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): XamlPlayground 0.1.0 in DE/EN eingeordnet. Versionsbelege für .NET 10 und Avalonia ab 12.0.4; das Release-XAML zeigt den Wechsel zwischen Bedien- und Entwurfsmodus. Keine Paketübernahme und kein Laufzeittest.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): WpfToAvaloniaAnalyzers 0.1.0-beta.2 als historisches Migrationswerkzeug in DE/EN eingeordnet. NuGet-Bündel und Unterpakete separat geprüft; keine IDE-Aktivierung, Avalonia-12-Kompatibilität oder Übernahme behauptet.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): XamlToCSharpGenerator 0.1.0-alpha.28 in DE/EN eingeordnet. NuGet-Anwendungspaket, Roslyn-Backend und explizite Backend-Wahl getrennt; Release-Beispiel nutzt .NET 10 und Avalonia 11.3.12. Keine Paketübernahme oder Aussage zur Laufzeit mit Avalonia 12.2.1.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): AvaloniaRider 1.15.1 als IDE-Plugin in DE/EN aufgenommen. Marketplace-Angabe Rider 2026.3+ und Plugin-Manifest im Release-Archiv überprüft. Kein NuGet, kein Fork-Doppeleintrag, keine Installation oder Laufzeitprüfung.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): ProCharts.Avalonia 12.2.0.1 unter ProDataGrid in DE/EN eingeordnet. Paketmetadaten und Release-Commit stimmen überein; kein zweiter Eintrag für das Profil-Repository Charts, keine Paketübernahme oder Laufzeitprüfung.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): ThemeManager 11.3.0 und Classic.Avalonia.Theme 11.3.0.3 getrennt in DE/EN verlinkt. Paketabhängigkeiten und Paket-Commits geprüft; nichts installiert oder ausgeliefert, Avalonia-12-Kompatibilität nicht belegt.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): Simplecto.Avalonia.RichTextBox 1.11.6 in beiden Sprachfassungen als externes NuGet dokumentiert. Paketuntergrenze, RTF-Lizenzhinweis und fehlende Laufzeitprüfung sind gekennzeichnet. Kein eigener Eintrag für den älteren Fork und keine Paketübernahme.

Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): SVG-Konverter und Windows-Backend als externe Quellen einordnen; beim HTML-Renderer Upstream-Release, Paketstand und eingebettete Drittlizenz getrennt ausweisen. Keine Produktabhängigkeiten übernehmen.

Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): Binäransicht und Avalonia-Inspektion aktuell einordnen, das historische AvalonStudio-Terminal als Quellenverweis abgrenzen. Kein Paket oder fremder Quellcode wird ausgeliefert.

Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): CompositorDemos, CustomControlDemo und AvalonStudio.Shell als historische Quellen in DE/EN einordnen. Fehlende Lizenz, Paketstand 0.9.9 gegenüber Quellstand 0.10.0 und LGPL-2.1-Grenze sichtbar halten. FerroUI, LeanUI und Dockyard nicht als Avalonia-Controls führen. Kein fremder Code und keine Abhängigkeiten übernommen.

Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): KnobControlDemo, ResizingControlDemo und TilePanelDemo als historische Quellen für Eingabe und Layout in DE/EN einordnen. Fehlenden Lizenznachweis beim Drehregler und alte Avalonia-Versionen sichtbar halten. Keine Assets, Abhängigkeiten oder fremden Code übernehmen.


Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): ProItemsRepeater, TreeDataGridEx und TemplatedDataGrid separat in DE/EN einordnen. Paketabhängigkeiten und Paket-Commits geprüft; archivierte Alternativen nicht mit Avalonia-Standardcontrols gleichsetzen. Keine Paketübernahme oder Laufzeitprüfung.


Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): Development Plugin for Avalonia als Codex-Plugin in DE/EN einordnen; Avalonia 11.3.12 als Basis und die generierte Avalonia-12-Referenz auf RC1 getrennt ausweisen. NullConditionalOperatorBindingsDemo und MorphingDemo bleiben historische Beispielquellen ohne nachgewiesene Lizenz; kein Quellcode, Plugin oder Asset übernommen.


Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): FastTreeDataGrid und DiagnosticsTools als historische Vorabversionen in DE/EN einordnen; DraggableControls als archivierte Beispielanwendung dokumentieren. Der Fork von example-avalonia-huge-tree stimmt mit dem Originalcommit überein und erhält keinen zweiten Eintrag. Keine Pakete, Assets oder fremden Quellcode übernommen.


Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): NodeEditorAvalonia 12.2.0 für visuelle Graph-Editoren in DE und EN einordnen; Beispiel-View und ViewModel am Release-Commit verlinken. Archivierte Gesten-, Fade-, Effekt- und Grid-Demos getrennt als Quellenbefunde im Issue festhalten. Keine Übernahme von Paketen, Assets oder fremdem Quellcode.

- **20.12.2026, #137:** ProText, SkiaCharts.Avalonia, SkiaMarkdown.Avalonia und ReactiveNavigation als Katalogeinträge mit exakten Paket- und Quellenständen geprüft. Die drei archivierten Projekte bleiben historische Referenzen. Paketlizenz, Quelllizenz und Avalonia-Kompatibilität getrennt; keine Paket- oder Quellcodeübernahme. GridSpace und TextSpace sind Uno-Anwendungen und bleiben außerhalb des Avalonia-Katalogs.

Katalogpflege [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): NXUI und NXUI.Desktop trennen, Effector mit Build- und Publish-Eingriffen einordnen, RivePlayer als historische Vorabversion und TimelineControl als archivierte Quelle dokumentieren. Keine Pakete oder fremden Inhalte übernehmen.

- **20.12.2026, #137:** Minecraftonia als historischen Katalogverweis vorbereiten; veröffentlichte Rendering- und VoxelEngine-Pakete von der nur im geprüften Quellstand belegten Hosting-Komponente unterscheiden. Die drei Avalonia-0.10-Spieledemos ohne belegte Lizenz nur als Prüfbefund im Issue führen.

- **20.12.2026, #137:** Lottie und seine drei getrennten Pakete, Spline und die separate Avalonia-Demo, ProCad und seine Avalonia-Controls sowie SpiroNet und StockPlot als historische Quellen einordnen. ReoGrid-WPF-Fork ohne Avalonia-Nachweis nicht aufnehmen. Paketmanifeste und Quellstände getrennt geprüft; keine Pakete, Assets oder fremden Code übernehmen. Keine Laufzeitfreigabe.

- **21.12.2026, #137:** CodexGui-App und Transportpaket trennen, Spreadsheet am Paket-Commit und TextEdit, VisualEditor und XamlToCSharp als archivierte Quellen einordnen. Die Forks von ConnectedAnimation, Ribbon und Avalonia.Templates sind keine zusätzlichen Paketkandidaten. Keine Software ausgeführt und nichts übernommen.

- **21.12.2026, #137:** Bei ProGPU Rendering und Desktop-Fensteranbindung sowie die beiden NuGet-Vorschaulinien unterscheiden. VelloSharp als archiviertes Projekt mit älterer Alpha und unterschiedlicher Lizenzkennzeichnung der beiden geprüften Pakete einordnen. SparseStrips nur als Prüfvermerk: `Vello.Avalonia` ist im Quellstand vorhanden, aber ohne verifizierten Paketindex und ohne belegte Lizenz für eine Übernahme. Keine Pakete übernommen oder ausgeführt.

- **21.12.2026, #137:** XamlG 0.1.0 in DE und EN als XAML-Compiler dokumentieren. Geprüfte NuGet-Manifeste mit identischem Quellcommit: `XamlG.Avalonia` und `XamlG.AvaloniaRuntime` für .NET 10, MIT deklariert, Laufzeitpaket mit fester Abhängigkeit von Avalonia 12.1.3. Kein Rückschluss auf Avalonia 12.2.1; keine Paketübernahme. Den AvaloniaEdit-Fork mit dem vorhandenen Upstream-Eintrag zusammenführen; geprüfte Browser- und WPF-Quellen nur im Issue einordnen.

- **21.12.2026, #137:** ProTranslate als Lokalisierungsadapter, CDP getrennt nach Avalonia-12-Paket und Avalonia-11-Vorschau sowie CatML als historisches Paket in DE/EN katalogisieren. Paketstände und Avalonia-Abhängigkeiten aus den NuGet-Manifesten belegen. Keine Laufzeit- oder Kompatibilitätsaussage über die Casebook-Version und keine Paketübernahme. ILScriptDemo, IronJavaScript und Home getrennt im Issue einordnen.

- **21.12.2026, #137:** MediaPlayer.Controls 12.2.0 und die historische Vorschau ChatGPT.UI 1.0.0-preview.21 in DE/EN einordnen. Paketmanifeste und Projektdateien getrennt belegen; MediaPlayer.Controls ist nicht MediaPlayer.Avalonia, und die spätere Client-Projektdatei belegt keinen Paketstand. Keine Wiedergabe und keine API-Anbindung getestet, keine Pakete oder fremden Inhalte übernommen.

- **21.12.2026, #137:** VirtualPanel 11.2.0 als historischen Verweis in DE und EN aufnehmen. Das Paketmanifest verweist auf DataBox und setzt Avalonia ab 11.2.0 voraus. Das gleichnamige archivierte Repository mit Avalonia 0.10.11 separat verlinken. FastTreeDataGrid nicht doppeln; SimpleDataGrid und ModelFlow als Quellen einordnen, SmoothPanelSample als WPF abgrenzen. Keine Paketübernahme.

- **21.12.2026, #137:** DiskAnalyzer und Differ als archivierte Avalonia-Desktop-Anwendungen in DE und EN einordnen. Quellenstand, belegte Abhängigkeiten und Lernnutzen getrennt von Build und Laufzeit dokumentieren. DirectorySize ist ein Konsolenprogramm, RegexStudio eine Webanwendung ohne Avalonia-Oberfläche; beide nicht in die Avalonia-Softwareliste aufnehmen. Kein fremder Code und keine Abhängigkeiten übernommen.

- **21.12.2026, #137:** Animator und Draw2D als archivierte Avalonia-Anwendungen in DE und EN einordnen. XAML-Baum, ViewModel bzw. Zeichenflächenmodell und feste Paketstände an Originaldateien belegen. DesignSpace als Uno-Projekt, Calendar und CupertinoTheme mangels Lizenzbeleg nur als Quellen einordnen. Keine Fremdsoftware, Pakete oder Assets übernommen.

- **21.12.2026, #137:** ProDesigner als Alpha-Software mit GitHub-Release, TimelineAnimations Studio als archivierte C#/XAML-Anwendung und XamlPlayground mit getrennten NuGet-Paketen in DE und EN einordnen. Quellstand, Paketnachweis und Laufzeitgrenze getrennt ausweisen. Keine Installation oder Übernahme von Software, Paketen oder Assets.

- **21.12.2026, #137:** Consolonia 12.1.4.21 in DE und EN als Avalonia-basierte Terminaloberfläche einordnen; auf das Originalprojekt und das veröffentlichte Metapaket verweisen, den Profil-Fork nicht doppeln. PriorityChart als historischen Quellbefund mit fehlender lokaler Ressourcenvoraussetzung im Issue dokumentieren. Keine Fremdsoftware installiert oder übernommen.

- **22.12.2026, #137:** DesktopNotifications.Avalonia 1.3.1 als historischen Katalogverweis in DE und EN aufnehmen. Abhängigkeiten im veröffentlichten NuGet-Manifest und späteren Profil-Fork getrennt belegen. Kein Paket, Quellcode oder Asset übernommen.

- **22.12.2026, #137:** Die eigenständige Community-Paketfamilie TreeDataGrid 12.2.0 in DE und EN abgrenzen. Drei Manifeste und der gemeinsame Quellcommit belegen das UI-Paket, den UI-unabhängigen Core und das Kompatibilitätspaket; nur eines der beiden UI-Pakete referenzieren. Die getrennte Paketidentität von AvaloniaUI bleibt sichtbar. Keine Fremdsoftware oder Abhängigkeiten installiert oder übernommen.

- **23.12.2026, #137:** ACDParser, ACSParser/AcsEditor und AnimeNet anhand archivierter C#/Avalonia-Originaldateien einordnen; Avalonia Basic nur externer AGPL-Verweis. Quellstand, nicht belegte Paketveröffentlichung, Laufzeit- und Lizenzgrenzen in getrennten DE/EN-Einträgen. Keine Fremdsoftware, Bibliotheken oder Assets übernommen.

- **23.12.2026, #137:** Diagnostics Visualizer als Avalonia-Diagnose-Quellenprojekt und DevToolsBannerRemover als archiviertes, veraltetes Paket in beiden Sprachfassungen einordnen. Versionsquelle, NuGet-Manifest und Build-Eingriffe unterscheiden. CounterformStudio bleibt ein Browserprojekt mit vendorten Avalonia-WebView-Adaptern als Quellenverweisen; keine Software, Bibliotheken oder Assets übernommen.

- **23.12.2026, #137:** FastDraw2D und FastSkiaSharp in DE/EN als Rendering- bzw. Benchmark-Quellenprojekte einordnen. Avalonia- und SkiaSharp-Referenzversionen, konkrete Controls, externe Submodule und unverifizierte Laufzeit- bzw. Leistungsbehauptungen getrennt dokumentieren. Draw, DxfMatrixSaver und ExpressionCalc mangels Lizenzbeleg nur in der Quellensichtung führen. Keine Fremdsoftware, Bibliotheken oder Assets übernommen.


- **23.12.2026, #137:** Glass als archivierte Quelle für Attached Properties und plattformspezifische Fenstermaterialien einordnen; GridWeb als WebView-Adapter mit getrennten JavaScript- und .NET-Versionsständen dokumentieren. Beide in DE und EN mit gepinnten Originaldateien, Quelllizenz und nicht nachgewiesenem NuGet-Adapterpaket. Keine Fremdsoftware installiert oder übernommen; keine native Ausführung oder Transitivlizenzprüfung.


- **23.12.2026, #137:** Jailbreak als experimentelle C#/Avalonia-XAML/MSIL-zu-JavaScript-Toolchain mit ausdrücklich unvollständiger Gesamt-Abnahme einordnen; JavaScriptSharp als historisches C#/Avalonia-Playground-Projekt mit separater ProGPU-Referenz und eindeutig abgegrenztem gleichnamigem NuGet-Paket dokumentieren. DE und EN mit gepinnten Originaldateien und jeweiliger Quelllizenz. Keine Fremdsoftware installiert oder übernommen und keine Compiler-, Runtime- oder Sicherheitsabnahme.

- **23.12.2026, #137:** Mario (Desktop & Editor) und Metriclonia als historische C#/Avalonia-Quellenprojekte mit getrennten DE/EN-Katalogeinträgen dokumentieren. Beim Spiel sind Rechte an Namen, Levels und Assets nicht belegt; beim Metrikmonitor sind UDP-Bindung an alle IPv4-Adressen und verlustbehafteter Channel ausdrücklich kein Nachweis einer lokalen oder vollständigen Erfassung. Gepinnte Originaldateien und MIT-Quelllizenzen, keine Fremdsoftware installiert oder übernommen und keine Laufzeit-/Sicherheitsprüfung.

- **23.12.2026, #137:** MigrateToWinUI als Analyse-/Migrationswerkzeug sowie die voneinander getrennten historischen Avalonia-0.10-Projekte Paint und Painter in DE/EN katalogisieren. Analyse/Vorschau/Änderungen und fehlende praktische Migrationserprobung trennen; bei Paint nicht implementierte Commands und bei Painter historische Skia-API ausdrücklich markieren. Gepinnte Originaldateien und Quelllizenzen, keine Fremdsoftware installiert oder übernommen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): PhotosSharp (archivierter DI-/Navigations-Quellstand) und ProPDF (Entwicklungsvorschau mit Avalonia-Adapter) als getrennte DE-/EN-Katalogverweise. Nur Originalquellen, keine fremden Lieferbestandteile; native Ausführung und Sicherheitsfunktionen nicht geprüft. Exakte Tests und öffentliche Abnahme im PR.


Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): RichTextWeb (WebView-Adapter, 0.5.0) und Scratch (archiviertes Avalonia-Experiment, 0.6.0) als versionsgebundene Katalogverweise in [DE](../docs/de/software.md#richtextweb) und [EN](../docs/en/software.md#richtextweb). Keine Fremdsoftware oder Assets übernommen; Quellenprüfung, kein Laufzeitnachweis.


Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): Sieben weitere Katalogverweise (SimpleCad, SimpleDraw, Sketchpad, Skia3D, SkiaNative.Avalonia, SliverWidgets, SpringAnimator) in DE und EN, mit gepinnten Originaldateien und klaren Versions-/Lizenzgrenzen. Keine Übernahme von Code, Assets oder Abhängigkeiten; keine Fremdsoftware installiert oder ausgeführt. Solitaire-Profilstand geprüft, vorhandener offizieller Katalogeintrag bleibt ohne Dublette. Weitere Browser-, MewUI- und Analyseprojekte ohne Avalonia-Bezug abgegrenzt. Exakte Tests und öffentliche Abnahme im PR.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): SqlExtensions, SvgML, Tessera, TestCustomDrawing und TextFlow als getrennte DE-/EN-Katalogverweise. Versionen, historische beziehungsweise private APIs sowie fehlende Stamm-Lizenzdateien und Paketnachweise abgegrenzt; keine Software, Assets oder Abhängigkeiten übernommen. Weitere Projekte ohne Avalonia-Bezug geprüft. Exakte Tests und öffentliche Abnahme im PR.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): TypedJint (archivierter Playground mit Hintergrund-Download) und VectorPaint (historischer Zeicheneditor mit DataContext, Editor und Drawing) als getrennte DE-/EN-Katalogverweise. Weitere Uno-, Browser- und Compilerprojekte ohne Avalonia-Bezug abgegrenzt; UnoEdit ohne Branch und Inhalt. Keine fremden Pakete, Assets oder Programme übernommen oder ausgeführt. Exakte Tests und öffentliche Abnahme im PR.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): VibeGit/Ledger.App, VibeMemory, VirtualAutomation und XCommander als getrennte DE-/EN-Katalogverweise. Plugin-Hosts, Diagnose-IDE, virtuelle AutomationPeer-Kinder und Dateimanager-Navigation anhand gepinnter Originaldateien eingeordnet. Keine Übernahme oder Laufzeit-/Sicherheits-/Screenreaderprüfung. 20 ursprünglich unklare Nicht-Forks einzeln geprüft; die übrigen Browser-, Uno-, WASM-, SVG-Testdaten- und historischen Wallet-Sandbox-Quellen nicht als aktuelle Avalonia-Software aufnehmen. Der gesamte Profilauftrag bleibt zur übergreifenden Vollständigkeitsprüfung offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): fünf bisher nicht eindeutig verlinkte UI-Hinweise für Nicht-Forks geprüft. Neue DE-/EN-Verweise x11-wm-probe, archiviertes Ribbon und SparseStrips; ProGPU-Quellnachweis am bestehenden Eintrag ergänzt. WpfUnitTests ist ein archiviertes .NET-5-WPF-Testprojekt, kein Avalonia-Kandidat. Paketversion, Lizenzgrenzen und fehlender Vello.Avalonia-NuGet-Index sind dokumentiert, keine Programme ausgeführt oder Inhalte übernommen. Noch offene Fork-Kandidaten und unklare Inventarpositionen bleiben in #137.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): aktualisiertes [Profilinventar (1062 Repositories)](community-profilabgleich-2026-12-23.md), zwei neue Nicht-Avalonia-Quellen abgegrenzt, GummyCat und Wasabi Wallet als kanonische DE-/EN-Quellverweise ergänzt. Keine Code-, Paket- oder Asset-Übernahme; vollständige Zuordnung der Detailnachweise bleibt vor Abschluss zu prüfen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [14 ergänzende Prüfentscheidungen](community-quellensichtung-2026-12-23-b.md), AvalonStudio, CefNet.Avalonia und MicroCom als getrennte historische bzw. technische Katalogverweise. Keine Fremdübernahme; Profilnachweise noch abgleichen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [15 weitere Prüfentscheidungen im grokys-Profil](community-quellensichtung-2026-12-23-c.md). Historische Avalonia-Beispiele für TabHeader, StringResources und Win32-Fensterbezug sowie Originalblog zu Perspex/Avalonia eingeordnet; TabControl-Quellenverweis in DE und EN ergänzt. Kein neues Softwareangebot, keine fremden Lieferbestandteile; Gesamtauftrag offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [13 weitere grokys-Prüfentscheidungen](community-quellensichtung-2026-12-23-d.md); XamlX als kanonischer Compiler-Quellenverweis DE/EN aufgenommen, historische und fachfremde Forks abgegrenzt. Zwei große Forks nur anhand Stamm, Commit und geänderter Datei geprüft; kein vollständiger Dateiaudit. Keine Code-/Paketübernahme. Gesamtauftrag zur Belegzuordnung offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [15 weitere wieslawsoltes-Prüfentscheidungen](community-quellensichtung-2026-12-23-e.md); ModelFlow.NET und vier historische Avalonia-Projekte als getrennte DE-/EN-Katalogverweise. Keine Fremdübernahme; Gesamtauftrag offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [15 ergänzende Fork-Prüfentscheidungen](community-quellensichtung-2026-12-23-f.md). Vier bislang ohne Avalonia-Nachweis klassifizierte Forks und die WPF-zu-Avalonia-Entwicklung von Artemis im Original erkannt. Fünf DE-/EN-Katalogverweise, mit getrennten Fork-, Original-, Lizenz- und Paketständen. Keine Übernahme oder Ausführung fremder Software; Gesamtauftrag offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [15 ergänzende Prüfentscheidungen](community-quellensichtung-2026-12-23-g.md), davon vier externe DE-/EN-Katalogverweise (FITS-Rating-Tool, GPU Reshape, ILSpy, LightBulb). Zwei große Repositories nur Stamm/README geprüft, kein vollständiger Dateiaudit; keine Fremdsoftware übernommen oder ausgeführt.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [fünf weitere Fork-Prüfentscheidungen](community-quellensichtung-2026-12-24.md). Historischen QuestPDF Previewer in DE/EN aufgenommen; alte MIT-Deklaration und neuere Lizenzbedingungen der PDF-Bibliothek getrennt. Keine Softwareübernahme; Gesamtauftrag offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [24 weitere zusammengeführte Fork-Prüfentscheidungen](community-quellensichtung-2026-12-24-b.md). AvaloniaInside.Shell 1.3.3 als historischer DE-/EN-Katalogverweis: Paketstand, private APIs, eingestellte Entwicklung und native Navigationscontrols in Avalonia 12 getrennt belegt. Keine Fremdübernahme; Roslyn nur teilweise geprüft, Gesamtauftrag offen.

Quellensichtung [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137): [sieben weitere Fork-/Originalpaare](community-quellensichtung-2026-12-24-c.md). SourceGit 2026.26 und Syndiesis 1.2.3 als eigenständige Desktop-Anwendungen in DE/EN aufgenommen; Releases, Quellstände, XAML und MIT-Quelllizenz getrennt belegt. Solitaire und StockPlot bereits katalogisiert; keine Fremdübernahme, Gesamtauftrag offen.

[#137: Belegindex und noch nicht zugeordnete Quellen](community-belegabgleich-2026-12-24.md) verbindet die 1.062 Profilinventarzeilen mit konkreten Quellbelegen, leeren Repositories und bereits vorhandenen Katalogverweisen. Kein Abschluss des Profils; offene Einzelentscheidungen bleiben zu prüfen.

[#137: Belegindex fortgeführt](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-einzelentscheidungen): 15 bisher nur als Metadaten verknüpfte Positionen mit konkreten Originaldateien und leerem Repo abgeglichen; 169 META und 26 CAT verbleiben. Keine neue Katalogaufnahme, keine Fremdübernahme.


Community-Belegabgleich #137 (24.12.2026): 14 weitere Dirkster99-META-Einträge mit exakten Originaldateien und zwei Fork-Vergleichen belegt; überwiegend WPF, keine Avalonia-Übernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#vierzehn-dirkster99-einzelentscheidungen), 155 META und 26 CAT offen.


Community-Belegabgleich #137 (24.12.2026): 15 wieslawsoltes-Originalquellen belegt; PrintingTools, NativeMessageBox, ProEdit, LineEditor und SomeCharts als fünf getrenntsprachige Katalogprofile, TreeDemo/LogicSimulator als historische Beispielquellen. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-wieslawsoltes-einzelentscheidungen), 140 META/26 CAT bleiben.


Community-Belegabgleich #137 (24.12.2026): 15 weitere Originalquellen; ColorBlender, ReactiveGenerator, ReactiveHistory, TypefaceUtil, dxfinspect, Trace (GPL-3.0, nur Link) und InpcFieldGenerator in beiden Katalogen. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-einzelentscheidungen). 125 META/26 CAT bleiben; keine Fremdübernahme.


Community-Belegabgleich #137 (24.12.2026): 21 weitere Dirkster99-Entscheidungen, 20 vollständige Dateibäume, 81 Manifeste und lila-Stamm/Originaldateien. Überwiegend WPF, allgemeine Bibliotheken oder fachfremde Projekte; kein neuer Avalonia-Katalogeintrag und keine Fremdübernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#einundzwanzig-weitere-dirkster99-einzelentscheidungen), 104 META und 26 CAT offen.


Community-Belegabgleich #137 (24.12.2026): 15 weitere wieslawsoltes-Entscheidungen; Functional CRM, DisposableGenerator, DxfToCSharp und HackerNews als getrennte DE-/EN-Katalogprofile. Historische BlazorDemo nur Quellverweis mangels belegter Lizenz. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-wieslawsoltes-weitere-quellenentscheidungen), 89 META und 26 CAT offen. Keine Fremdübernahme.


Community-Belegabgleich #137 (24.12.2026): 22 weitere wieslawsoltes-Einzelentscheidungen; 21 vollständige Bäume, 66 Manifeste, SharpForge gezielt geprüft. PackagingTools, wrpc und XmlParser Diagnostics als DE-/EN-Katalogprofile. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#zweiundzwanzig-weitere-wieslawsoltes-einzelentscheidungen); 67 META (kekekeks) und 26 CAT offen. Keine Fremdübernahme.

Community-Belegabgleich #137 (24.12.2026): 15 neue kekekeks-Einzelentscheidungen, 11 vollständige Bäume, drei große Forks gezielt und ein leeres Repo geprüft. 141 konkrete Dateien, 12 Parent-HEADs. Kein neuer Katalogeintrag (Avalonia und AvaloniaEdit bereits erfasst), keine Fremdübernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-kekekeks-einzelentscheidungen), 52 META und 26 CAT offen.

Community-Belegabgleich #137 (24.12.2026): 15 weitere kekekeks-Repositories, elf vollständige Bäume und vier große gezielt; 76 Originaldateien (43 C#-Manifeste, zehn historische Perspex/Avalonia-Beiträge), zwölf Parent-HEADs. Kein neuer Katalogeintrag oder Fremdübernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-kekekeks-einzelentscheidungen); 37 META und 26 CAT offen.

Community-Belegabgleich #137 (24.12.2026): 15 weitere kekekeks-Repositories, zehn vollständige Bäume und fünf große gezielt; 71 Originaldateien (52 C#-Manifeste), elf Parent-HEADs. Kein neuer Avalonia-Katalogeintrag oder Fremdübernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-kekekeks-einzelentscheidungen-zu-bibliotheken-und-werkzeugen); 22 META und 26 CAT offen.

Community-Belegabgleich #137 (24.12.2026): 15 weitere kekekeks-Quellen, elf vollständige Bäume, vier gezielt; 43 Originaldateien, 18 C#-Manifeste, 10 Parent-HEADs. Kein neuer Avalonia-Katalogeintrag oder Fremdübernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-kekekeks-einzelentscheidungen-zu-werkzeugen-und-legacy-bibliotheken); 7 META und 26 CAT offen.

Community-Belegabgleich #137 (24.12.2026): letzte sieben kekekeks-META und 26 bereits vorhandene Katalogprofile in DE/EN mit exakten Originaldateien verknüpft. Vier Paket-Manifeste für CDP/VelloSharp quergeprüft, keine neue Softwarezeile oder Übernahme. [Belegindex](community-belegindex-2026-12-24.csv) und [aktueller Belegstand](community-belegabgleich-2026-12-24.md#aktueller-belegstand); 0 META/0 CAT. Noch ältere PIN-/PUB-Entscheidungen vor dem Gesamtabschluss kontrollieren.

Community-Belegabgleich #137 (24.12.2026): alle 52 kekekeks-PIN mit konkreter Einzelentscheidung und gepinntem Original belegt; 52 vollständige Bäume, 5 kanonische Fork-Originale. Zwei neue DE/EN-Katalogprofile: Software-Rendering (Mesa-Nativepakete) und netcoredbg-mcp (Windows UI-Automation). [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#zweiundfünfzig-kekekeks-pin-entscheidungen). 216 PIN (17 grokys/199 wieslawsoltes) und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (24.12.2026): alle 17 grokys-PIN am exakten Default-HEAD und vollständigen Baum geprüft; `changelog-generator` als historisches Avalonia-bezogenes Werkzeug in DE/EN, 16 Quellen nicht relevant. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#siebzehn-grokys-pin-entscheidungen). 199 wieslawsoltes-PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (24.12.2026): 15 wieslawsoltes-PIN mit vollständigem Baum und unverändertem Default-HEAD geprüft; zwölf Browserprojekte ausgeschlossen, drei vorhandene Katalogprofile bestätigt und zwei präzisiert. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-wieslawsoltes-pin-entscheidungen). 184 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (24.12.2026): 15 weitere wieslawsoltes-PIN vollständig am unveränderten Default-HEAD geprüft; ein vorhandenes AGPL-Katalogprofil (BasicDemo) präzisiert, 14 Quellen außerhalb der Avalonia/C#-Software-/NuGet-Sammlung. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen). 169 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (24.12.2026): 15 weitere wieslawsoltes-PIN mit vollständigem Originalbaum und bestätigtem Default-HEAD; Diagnostics Visualizer und DevToolsBannerRemover in DE/EN präzisiert. Counterform Studio enthält vendorte Adapter der bereits katalogisierten GridWeb/RichTextWeb; keine Dublette. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-browserprojekten-und-adaptern). 154 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD und vollständigen Baum geprüft; drei historische Software-Links (Draw, DxfMatrixSaver, ExpressionCalc; keine Stamm-Lizenzdatei), zwei vorhandene Rendering-Profile präzisiert; zehn Quellen außerhalb des Avalonia-Katalogs. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-zeichen-und-editorprojekten). 139 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD und vollständigen Baum geprüft; 14 Quellen außerhalb des Avalonia-Katalogs, vorhandenes Glass-Profil in DE/EN zu Fenster-Lifecycle und Plattformgrenze präzisiert. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-browser-werkbänken-und-fenstermaterialien). 124 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN vollständig am unveränderten Default-HEAD geprüft; zwei historische Referenzen neu (HackerNewsReader, ImplicitCanvasAnimations), drei vorhandene Profile präzisiert (GridWeb, Jailbreak, JavaScriptSharp). Zehn Quellen außerhalb des Avalonia-Katalogs. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-compilern-und-historischen-demos). 109 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD und vollständigen Baum geprüft; Mario-Profil in DE/EN zur Render- und Fenstergrenze präzisiert, 14 Quellen außerhalb der Avalonia/C#-Sammlung. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-browserwerkbänken-und-spiel-lifecycle). 94 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD mit vollständigem Baum geprüft; vier vorhandene Profile bestätigt, Metriclonia, Paint und Painter in DE/EN präzisiert. Elf Quellen außerhalb des Avalonia/C#-Katalogs. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-diagnose-und-bildbearbeitung). 79 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD mit vollständigem Originalbaum geprüft; PhotosSharp-Navigationsfluss und ProPDF-PdfView-Lebenszyklus sowie optionale gemischte Adapterlizenz in DE/EN präzisiert, 13 Quellen außerhalb der Avalonia/C#-Sammlung. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-navigation-und-pdf-controls). 64 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD mit vollständigem Originalbaum geprüft; Ribbon (2025) Templatepart-/SelectedContent-Lebenszyklus und RichTextWeb NativeWebView/Loopback- sowie PDF.js-Lizenzgrenze in DE/EN präzisiert, 13 Quellen außerhalb der Avalonia/C#-Sammlung. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-weitere-wieslawsoltes-pin-entscheidungen-zu-menübändern-und-webview-adaptern). 49 PIN und ältere PUB-Nachweisanker noch prüfen. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD und vollständigen Baum geprüft; neun vorhandene Profile bestätigt, Scratch, SkiaCharts, SkiaMarkdown, SkiaNative und SliverWidgets in DE/EN präzisiert. Sechs Quellen außerhalb des Avalonia/C#-Katalogs. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-wieslawsoltes-pin-entscheidungen-zu-rendering-und-layout); 34 PIN verbleiben. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): 15 weitere wieslawsoltes-PIN am unveränderten Default-HEAD mit vollständigem Originalbaum geprüft; SpringAnimator, SqlExtensions, SvgML und Tessera in DE/EN präzisiert, elf Quellen außerhalb der Avalonia/C#-Sammlung. SvgML-NuGet-Index und acht historische Prereleases getrennt vom Default-HEAD belegt. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#fünfzehn-wieslawsoltes-pin-entscheidungen-zu-animation-daten-und-svg); 19 PIN verbleiben. Keine Fremdübernahme.

Community-Belegabgleich #137 (25.12.2026): letzte 19 wieslawsoltes-PIN vollständig am unveränderten Original-HEAD mit 75 konkreten Blob-Belegen zugeordnet; vier bestehende Katalogprofile DE/EN präzisiert, zwei einschließlich des Avalonia-Playgrounds von TypedJint bestätigt, 13 fachlich abgegrenzt. [Belegindex](community-belegindex-2026-12-24.csv) · [Einzelentscheidungen](community-belegabgleich-2026-12-24.md#abschließende-neunzehn-wieslawsoltes-pin-entscheidungen); 931 PUB / 131 EMPTY / 0 PIN. Ältere PUB-Anker fachlich kontrollieren. Keine Fremdübernahme.

Abschließender Community-Ankerabgleich #137 (25.12.2026): 448 ältere PUB-Zeilen anhand 67 Owner-Kommentaren und 10 Repo-Dokumenten rückgelesen; alle 448 konkreten Original-URLs zugeordnet. LightMvvm als historischer Quellenverweis und remoteui als nicht relevant abschließend präzisiert. [Abschlussabgleich](community-belegabgleich-2026-12-24.md#abschließender-pub-ankerabgleich). Inventarstichtag: 1062 eindeutige Profil/Repo-Zuordnungen, 931 PUB/131 EMPTY, keine PIN/META/CAT. Keine Fremdübernahme.

- **25.12.2026, #328:** ScrollViewer-Referenz EN/DE um den Unterschied zwischen normalisiertem Eingabedelta, tatsächlichem begrenztem Offset und Plattform-Rohwert ergänzt. 12.2.2-API und Originaltest als Quellenbefund, Beispiel/Inventar unverändert 12.2.1; keine Installation, Fremdübernahme oder native Eingabeprüfung.

- **25.12.2026, #330:** TextBox-Referenz EN/DE: verzögertes TwoWay-Binding, identisches Echo und Undo/Redo-Historie. Originalcode 12.2.1/12.2.2 und Upstream-Regressionsfall verglichen; keine Paket-/Beispieländerung und kein eigener 12.2.2-Laufzeittest.

- **28.12.2026, #332:** Layout-Grundlage EN/DE um Bounds, gerendertes Bild und Snapshot-Lebensdauer ergänzt. Pinned Avalonia 12.2.1/12.2.2-Quellcode und Original-Regressionsprüfungen zu #23130 verglichen; vorhandenes Beispiel unverändert, keine neuen Beispielabhängigkeiten oder eigene 12.2.2-Laufzeitprüfung.

- **28.12.2026, #334:** ListBox-Referenz EN/DE um logische Set-Position/Größe, Recycling/Filter und getrennte Auswahl ergänzt; originaler Peer-/UIA-/AT-SPI-Quellbefund 12.2.1/12.2.2 zu #23122 und Regressionstests geprüft, kein eigener 12.2.2-Laufzeit-/Screenreadertest. Bestehendes Beispiel und Paketgraph unverändert.

- **29.12.2026, #336:** ContextMenu EN/DE: Wechsel vom direkten AutomationPeer-Open (12.2.1) zum Routed Event (12.2.2), macOS-Dropdown-Vorrang, AT-SPI-Aktionsrückgabe und Öffnungsabbruch; Originalcode und Originaltests geprüft, keine eigene 12.2.2-Laufzeit-/Screenreaderprüfung. Vorhandenes Beispiel unverändert.

- **29.12.2026, #338:** Praxisbeispiel Async Preview EN/DE: UI-Thread, sofort abgeschlossene Tasks, Cancellation-Callback-Vertrag und spätes Veröffentlichen getrennt; Avalonia 12.2.1/.NET 10.0.0 Originalquellen. Headless-Prüfung um direktes Ersetzen mit verspätetem Fehler und sofortigen Loader erweitert; Produktbeispiel unverändert, keine neuen Abhängigkeiten oder native Prüfung.

Grundlagen [#340](https://github.com/MaikHo/Maiks-UI-Casebook/issues/340): SetCurrentValue von lokalem SetValue und ClearValue unterscheiden; bestehendes StatusBadge-Beispiel durch Headless-OneWay-Prüffall für effektive Anzeige, unveränderte Quelle und spätere Quelländerung ergänzen. Keine neue Lieferabhängigkeit und keine native Abnahme.

- **29.12.2026, #342:** ToolTip-Referenz EN/DE: Öffnungsabbruch (Cancel vs Handled), fehlerhafter Closing-Zeitpunkt in 12.2.1 und Korrektur ab 12.2.2, Overlay-Host/Style-Priorität; gepinnte Originalquellen/Tests #23086 und #23173. Bestehende 12.2.1-Headless-Probe ergänzt, keine Fremdübernahme, keine neue Lieferabhängigkeit oder eigene native/12.2.2-Laufzeitprüfung.

- **29.12.2026, #344:** Layout-Grundlage und Viewbox-Querverweis DE/EN: Kindmessung, LayoutTransform und DPI-Rundung anhand der gepinnten 12.2.1-/12.2.2-Implementierung und Originaltests #22718; Rechenwerte keine Messwerte. Bestehende Beispiele und Lieferabhängigkeiten unverändert, keine eigene 12.2.2-/Native-Laufzeitprüfung.

- **29.12.2026, #346:** ToggleSwitch-Referenz EN/DE: reentrantes IsCheckedChanged, aktueller logischer Wert gegenüber Knobposition, Versionsvergleich 12.2.1/12.2.2 und Originaltests #22839. Bestehende 12.2.1-Headless-Probe um Pseudoklasse und Geometrie bei deaktivierter Transition ergänzt; separate optionale Diagnoseroute reproduziert in 12.2.1 False/:unchecked bei Knob-Left 20 (Travel 20); keine neue Lieferabhängigkeit, keine eigene 12.2.2-/Native-Laufzeitprüfung.

- **29.12.2026, #348:** Popup-Praxisreferenz EN/DE: versetzte und verschachtelte Light-Dismiss-Layer, PlacementTarget gegenüber beiden Pass-Through-Optionen, Koordinatenumrechnung und Rekursionsschutz 12.2.1/12.2.2 anhand gepinnter Originalquellen und Originaltests #22832; Diagnose-Reihenfolge, keine Beispiel-, Paket- oder native Laufzeitänderung.

- **29.12.2026, #350:** Grundlagen-/Control-Praxis EN/DE: Button und Slider, Pointer Capture, effektives Pointer-Over, gemeinsamer visueller Vorfahr, Cursor und tatsächlicher Drag-Abschluss anhand der gepinnten 12.2.1-/12.2.2-Quellen und Originaltests #22657. Verlinkte Diagnose, keine Beispiel-, Paket- oder native Laufzeitänderung.

- **29.12.2026, #352:** Grundlagen-/Testpraxis EN/DE: Headless Render-Timer, Pause gegenüber terminalem Dispose, gebundener Dispatcher und ShutdownFinished anhand 12.2.1/12.2.2 #23152/#23153. Optionale isolierte Implementierungsdiagnose, echte NuGet-Pakete je vier Läufe (inkl. finaler Locked-Projekte). PrivateApi nicht als Produkt-API, MIT-Paketmetadaten geprüft; reguläre Beispiele/CI-Liefergraph unverändert. Keine vollständige Headless-Session-/Native-Prüfung.

- **29.12.2026, #354:** Label-Praxisreferenz DE/EN: Padding-Hit-Test bei null und Transparent, Theme-Setter ab 12.2.2 (Fluent/Fluent2/Simple) anhand gepinnter Originalquellen/Originaltests #22911. Bestehende 12.2.1-Fluent-Headless-Prüfung am TicketForm-Beispiel erweitert; keine neue Lieferabhängigkeit, keine eigene 12.2.2-/Native-Prüfung.

- **29.12.2026, #356:** Grundlagen-/Praxisreferenz DE/EN: Skia-Pfadinitialisierung vor gemeinsamem Rendering/Hit Testing, Layout-Bounds gegenüber gefüllter Fläche, gepinnte 12.2.1/12.2.2-Implementierungen und Originalregressionsprüfungen #22702. PathIcon-Querverweis, keine Fremdübernahme, keine neue Lieferabhängigkeit oder eigene parallele Skia-/Native-Absturzreproduktion.

- **29.12.2026, #358:** TextBox-Praxisreferenz DE/EN: Passwortmaskierung, Peer-Value, IsPassword und plattformspezifische Accessibility-Ausgabe anhand gepinnter 12.2.1-/12.2.2-Quellen und Originaltests #23190. Ausschließlich künstliche Diagnosewerte, bestehendes Beispiel unverändert; keine Fremdübernahme, keine neuen Lieferabhängigkeiten, keine eigene 12.2.2-/Native-/Screenreader-Prüfung.

- **29.12.2026, #360:** HyperlinkButton neu im kuratierten Inventar (59 Typen) und als eigene DE/EN-Control-Referenz mit nachprüfbarer anwendungsspezifischer URI-Allowlist. Control-Basics-Reiter, kein automatisches NavigateUri, Headless-Recorder, getrennte Visited-/Launch-/Zielerreichbarkeitsgrenze. Originalquelle 12.2.1/12.2.2 zu DefaultLauncher #23194; PrivateApi-Ableitung am 12.2.2-Referenzpaket nicht kompilierbar. Keine Paket- oder native Laufzeitänderung.

- **29.12.2026, #362:** Slider-/ScrollViewer-Referenz DE/EN: Track-Drag relativ zum Anker, Arrange, tatsächlich angewendete Bewegung, Clamping und Deferred Drag anhand gepinnter 12.2.1/12.2.2-Quellen/Originaltests. Separate eigene Headless-Routed-Event-Diagnose in zwei Locked-Projekten; 50 gegenüber 20 Layouteinheiten, je normale/umgekehrte Richtung. Keine neue Lieferabhängigkeit, keine native Pointer-/Deferred-Laufzeitprüfung.

- **29.12.2026, #364:** ScrollViewer-Referenz DE/EN: neues, weitergereichtes Radereignis am Presenter, ursprüngliches `Handled`, getrennte Rohmetadaten ab Avalonia 12.2.2. Eigene zwei gesperrte Headless-Diagnosen bestätigen −1 → 50, Objektwechsel, Unterdrückung bereits behandelter Events und synthetische Metadaten. Keine native Eingabe oder neue Lieferabhängigkeit.

- **29.12.2026, #366:** ListBox-Referenz DE/EN: tatsächliche Scroll-Geometrie und AutomationPeer getrennt; eigene gesperrte 12.2.1-/12.2.2-Headless-Diagnose mit früh abgefragtem Peer, 400/120 Extent/Viewport, direktem Offset 70, 50%/100% und Templatewechsel. Gepinnte Originalquellen/Tests; keine neue Lieferabhängigkeit oder Native-/Screenreader-Prüfung.

- **29.12.2026, #368:** Binding-Grundlagen DE/EN: lokaler null-DataContext gegenüber ClearValue, aktuelle Vererbung, FallbackValue/TargetNullValue am vorhandenen NameViewModel. Linux-Headless 12.2.1 mit sieben Anzeigezuständen und abgekoppelten Quellen; keine neue Lieferabhängigkeit oder Native-Prüfung.

- **29.12.2026, #370:** ComboBox-Profilbeispiel DE/EN: ausgewähltes Objekt, skalare ID (SelectedValue), doppelte/fehlende Schlüssel und separate geschlossene Anzeige. Gepinnte 12.2.1-Quellen und Originaltests, eigener Headless-Prüffall mit sieben Zuständen am bestehenden Modell; ursprüngliche Beispiel-App und Liefergraph unverändert. Keine Fremdübernahme, keine Native- oder Screenreader-Prüfung.

- **29.12.2026, #372:** Praxisbeispiel Dialog-Entwurf DE/EN: abgewiesenes Closing nach Close(result) lässt Dialog-Task offen, parameterloses Close bewahrt den gespeicherten Wert, explizites Close(null) setzt ihn im beobachteten Ablauf zurück. Gepinnte Avalonia-12.2.1-Originalquelle und eigene Headless-Gegenprobe am bestehenden ViewModel; Beispiel-App und Liefergraph unverändert. Kein nativer Fensterschließ-/Owner-/Screenreader-Nachweis.

- **29.12.2026, #374:** Binding-Grundlagen DE/EN: DoNothing, UnsetValue, null, Fehlernotification und Richtung anhand gepinnter 12.2.1-/12.2.2-Originalquellen. Eigene 12.2.1-Headless-Probe am vorhandenen NameViewModel reproduziert den ReflectionBinding-ConvertBack-UnsetValue-Ausnahmefall für String und prüft neun Zustände; Beispiel und Liefergraph unverändert. Kein eigener 12.2.2-/CompiledBinding-/Native-Nachweis.

- **29.12.2026, #376:** ScrollViewer-Referenz DE/EN: kollabierter Fluent2-Thumb, Zeichnung und Trefferfläche anhand gepinnter 12.2.1-/12.2.2-Templates und Originaltest #23217. Eigene 12.2.1-Headless-Diagnose mit sechs Fällen (zwei Richtungen, je drei Trefferpunkte/Templatevarianten); keine Ausführung von Fluent2/12.2.2, keine native oder ScrollViewer-Laufzeitprüfung in dieser Diagnose. Keine neuen Lieferabhängigkeiten.

- **29.12.2026, #378:** Stable-Selection-Praxis DE/EN: wiederholtes Laden wertgleicher neuer C#-Records, Objektidentität in View und ViewModel, wiederkehrende ID bleibt ungewählt. Eigene 12.2.1-Headless-Prüfung mit separatem ViewModel-Gegentest (Equals statt ReferenceEquals scheitert dort; UI-Prüfungen zuvor grün). Produktbeispiel und Liefergraph unverändert, keine Native-Prüfung.

- **29.12.2026, #380:** Community/NuGets und Software: Avalonia.Labs.Notifications eigenständiges DE/EN-Profil. Offizieller Paketindex, 12.2.0-Nuspec (SHA256 9223e3dc…; Release 6f7ec1eb) und gepinnter Main 22a3085a (13 voraus) getrennt; fünf nachfolgende Apple-/Windows-Korrekturen anhand konkreter Quelldateien geprüft. Quell-/Paket-MIT deklariert, nur verlinkt; kein Paket/Asset übernommen, keine native oder transitive Lieferprüfung.

- **29.12.2026, #382:** Grundlagen/DE/EN: RenderTransform, Drehpunkt, Matrix und Changed-Cache; gepinnte 12.2.1/12.2.2-Quellen und eigene Locked-.NET-Diagnose mit fünf Zuständen plus MatrixTransform-Kontrolle pro Version. Keine neue Lieferabhängigkeit oder Frame-/Native-Prüfung.

- **30.12.2026, #384:** Controls/DE/EN: BorderBrush, Color.TryParse und explizite Bereichsprüfung; gepinnte 12.2.1-/12.2.2-Quellen und zehn tatsächliche Farb-/Brush-Wertfälle je Locked-.NET-Projekt. Keine Lieferabhängigkeit, keine eigene Headless-Plattforminitialisierung, Rendering- oder Native-Prüfung.

- **30.12.2026, #386:** Work-Queue-Praxis DE/EN: direkte Zuweisung einer ausgefilterten Referenz reproduziert veraltetes Detail; ViewModel akzeptiert nur aktuell sichtbare Instanzen oder null, verwirft fremde wertgleiche Records und erhält gültige Auswahl. Eigene getrennte ViewModel- und vorhandene Avalonia-12.2.1-Headless-Bindings mit Gegenprobe und Wiederfreigabe durch Filterwechsel geprüft. Originalbeispiel, keine neue Lieferabhängigkeit, keine echte verzögerte Datenquelle, Native-/Screenreaderprüfung offen.

- **31.12.2026, #388:** Property-System-Grundlagen DE/EN: Threadbindung vordefinierter TextDecorations und weiterhin gemeinsam veränderbare Instanzen auf demselben Thread. Gepinnte 12.2.1/12.2.2-Quellen und Originaltest; eigene Locked-Paketdiagnose mit zwei echten Threads und eigenem TextBlock; keine Headless-Plattforminitialisierung, native Ausführung oder neue Lieferabhängigkeit.

- **31.12.2026, #390:** CalendarDatePicker als 60. kuratierter Typ, eigene DE/EN-Referenz und Control-Basics-Beispiel: Textentwurf gegenüber bestätigtem DateTime?, abgewiesene Eingabe mit/ohne Auswahl, Meldung, Wiederherstellung und bewusstes Löschen auch bei null. Gepinnte Originalquellen 12.2.1/12.2.2 einschließlich Fluent2-Template (nur Quellvergleich). Eigene Fluent-12.2.1-Headless-Prüfung mit Tastatureingabe; keine neue Lieferabhängigkeit, keine Fremdübernahme, keine Native-/Fluent2-/Screenreader-Prüfung.

- **31.12.2026, #392:** Undo-Hide-Praxis DE/EN: echte Gegenprobe am ursprünglichen ViewModel zu wertgleichem Fremdrecord, der den Originaleintrag nach Hide/Undo ersetzt. Zugehörigkeit und Entfernung anhand der aktuellen Objektinstanzen; Fremd-/verdeckte Auswahl, Wiederherstellung und gebundener Command-Zustand in Avalonia 12.2.1 Headless geprüft. Keine neue Lieferabhängigkeit, keine persistente oder native Undo-Prüfung.

- **31.12.2026, #394:** Grundlagen/DE/EN: DropShadowDirectionEffect, mathematischer Winkel und UI-Offset sowie fehlerhafte Umwandlung zu unveränderlichem Effekt in 12.2.1 gegenüber Korrektur 12.2.2. Gepinnte Originalquellen/Tests; eigene aktuelle Locked-.NET-Probe je sechs Fälle inkl direktem Immutable und explizitem X/Y-Kontrollfall. Keine Plattforminitialisierung, Native-/Pixelprüfung oder neue Lieferabhängigkeit.

- **31.12.2026, #396:** TextBlock als eigenständige DE/EN-Referenz des bereits inventarisierten Typs; eigener Control-Basics-Reiter und 12.2.1-Headless-Layoutprüfung von Wrap, CharacterEllipsis sowie schmaler/breiter Anordnung bei unverändertem Quelltext. Originalquellen gepinnt. Keine neue Lieferabhängigkeit oder Native-/Pixel-/Screenreaderprüfung.

- **31.12.2026, #398:** AutoCompleteBox-Praxis DE/EN: case-insensitive Vorschlagsfilterung gegenüber case-sensitiver exakter Objektzuordnung, automatisch gewählte ID ohne Enter, Mindestlänge und doppelte Titel anhand gepinnter Avalonia-12.2.1-Quelle und vier echter Headless-Zustände am vorhandenen Beispiel. Keine neue Lieferabhängigkeit, keine tatsächliche Fachaktion oder Native-/Screenreader-/asynchrone Datenquellenprüfung.

- **31.12.2026, #400:** Grundlagen DE/EN: StorageProvider-Auswahl, Datei-URI, optionaler lokaler Pfad und tatsächlicher Stream getrennt. Gepinnte Originalquellen/Tests 12.2.1/12.2.2; eigenes Locked-Konsolenbeispiel mit fünf künstlichen URI-Fällen, zwei Nicht-Datei-URIs und eigener temporärer Datei vor/nach Löschung. Keine neue Paketversion oder ausgelieferte Fremddatei; keine Native-/UNC-/Berechtigungsprüfung.

- **01.01.2027, #402:** ToggleSplitButton als 61. kuratierter Typ, eigene DE/EN-Referenz und Control-Basics-Reiter. Boolescher TwoWay-Zustand getrennt vom Hauptcommand und Flyout-Modus; Headless 12.2.1 prüft Reihenfolge, Handled ohne Zustandsrollback und Deaktivierung beider Teile. Gepinnte 12.2.1-/12.2.2-Quellen bytegleich; keine neue Lieferabhängigkeit, keine Native-/Screenreaderprüfung.

- **01.01.2027, #404:** Dialog-Entwurf DE/EN: vorhandener Cancel-Button nach Closing-Veto zunächst rot (Blair erwartet, Vetoed result übernommen), dann explizites Close(null). Tatsächliche 12.2.1-Headless-Gegenprobe bewahrt das bestätigte Profil, unterscheidet rohes Close(), abgewiesenes Cancel und erneutes Confirm. Keine neue Lieferabhängigkeit oder Native-Prüfung.

- **01.01.2027, #406:** Grundlagen DE/EN: RoutedEvent-Registrierung, Tunnel/Bubble, Source/sender und Handled; zwei getrennte Locked-Headless-Profile 12.2.1/12.2.2 am künstlichen StackPanel/Border/Button-Baum, mit Direkt-/Standardregistrierung und explizitem handledEventsToo-Beobachter. Gepinnte Originalquellen; keine neue Lieferabhängigkeit, keine native Eingabe oder Fachaktionsprüfung.

- **01.01.2027, #408:** Menu als eigene DE/EN-Referenz des bereits inventarisierten Controls, vorhandener MenuItem-Reiter; tatsächliche Locked-Fluent-Headless-12.2.1-Prüfung von Open/Close und Wiederholungen, Auswahl, Untermenü und Command-Zähler einschließlich direkter Untermenüänderung ohne weiteres Opened. Gepinnte 12.2.1/12.2.2-Quellen; keine neue Lieferabhängigkeit, keine Native-/Screenreaderprüfung.

- **01.01.2027, #410:** Threshold-Praxis DE/EN: gültiger, noch nicht übernommener Zahlenentwurf, nicht parsebarer sichtbarer Text, fehlgeschlagenes Enter und echter Apply-Klick nach Fokusverlust. Eigene Locked-Fluent-Headless-12.2.1-Probe, gepinnte Originalquelle; strikte Rohtextbestätigung als getrennte Empfehlung, keine Produkt-/Lieferabhängigkeitsänderung oder Native-Prüfung.

- **01.01.2027, #412:** Grundlagen/DE/EN: logischer Owner, visueller Parent und DataContext-Vererbung am ContentControl; eigener Locked-Fluent-Headless-Prüffall mit direktem und DataTemplate-erzeugtem Inhalt, explizitem Presenter-Override und ClearValue. Gepinnte Originalquelle 12.2.1; keine neue Lieferabhängigkeit, keine allgemeine RelativeSource- oder Native-Prüfung.

- **01.01.2027, #414:** Expander DE/EN: Veto als Coercion, gebundener Header kann abweichen; Dispatcher-Abschlussmeldungen lesen aktuellen Zustand statt ursprünglicher Anforderung. Eigene Locked-Fluent-Headless-12.2.1-Probe mit sechs Zuständen, deaktivierter ContentTransition; gepinnte 12.2.1/12.2.2-Quellen. Keine neue Lieferabhängigkeit, keine Animation-/Native-/Screenreaderprüfung.

- **01.01.2027, #416:** Praxis/DE/EN: Mindestlänge beim Anzeigenamen nach Trim als drei .NET-Textbestandteile statt UTF-16-Codeeinheiten; echter 12.2.1-Headless-Gegenfall `😀a` am bisherigen ViewModel rot, sechs Unicode-Eingaben mit unverändertem Entwurf und getrenntem Apply geprüft. Gepinnte .NET-10.0.15-StringInfo-Quelle; keine neuen Pakete und keine Normalisierung, Native-/IME-/Screenreaderprüfung.

- **01.01.2027, #418:** Grundlagen DE/EN: RelativeSource FindAncestor mit explizitem logischen Owner und standardmäßig visuellem Presenter am vorhandenen ContentControl; bei lokalem Presenter-Kontext bleiben die Quellen unterscheidbar, fehlender logischer Presenter führt zum Fallback. Locked-Fluent-Headless 12.2.1, vier Originaldateien 12.2.1/12.2.2 bytegleich; keine neue Lieferabhängigkeit, keine CompiledBinding-/XAML-Parser-/Native-Prüfung.

- **01.01.2027, #420:** TabControl DE/EN: AlwaysSelected kann bei unveränderter sichtbarer Auswahl einen null-Quellwert bestehen lassen; fester Seitenbestand im Beispiel schützt null und wertgleiche Fremdinstanzen, Auswahl anderer gültiger Seiten bleibt möglich. Echter roter Basistest und separater Locked-Fluent-Headless-12.2.1-Diagnosepfad; zwei gepinnte 12.2.1-/12.2.2-Originaldateien bytegleich. Keine neue Lieferabhängigkeit, keine Native- oder 12.2.2-Laufzeitprüfung.

- **01.01.2027, #422:** Zeilenaktion DE/EN: ursprünglicher Command nimmt fremde Records an (zwei rote Basistests); feste Listenmitgliedschaft in CanExecute/Execute. Gezielte 12.2.1-Fluent-Headless-Probe mit vier ungültigen Parametern, wertgleichen Wechseln und veraltetem Buttonzustand, Klick-Sperre und direktem Aufruf. Vier Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, dynamische Liste/Native/Autorisierung nicht geprüft.

- **01.01.2027, #424:** Grundlagen DE/EN: StatusBadge zeigt bei Animation-Priorität einen anderen wirksamen Wert als den lokalen Basiswert. Locked-Fluent-Headless 12.2.1 prüft lokale Änderung, ClearValue während des Overrides, Dispose, ClearValue danach und Metadaten-Default ohne expliziten Basiswert. Vier Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, zeitgesteuerte Animation, Native- oder 12.2.2-Laufzeitprüfung.

- **01.01.2027, #426:** Controls DE/EN: CheckBox im binären Klickmodus akzeptiert weiterhin einen gebundenen null-Wert; Wechsel von IsThreeState allein ändert den Wert nicht. Locked-Fluent-Headless-12.2.1-Prüfung mit Klickfolge, Pseudoklassen und Ereigniszählung; zwei gepinnte 12.2.1-/12.2.2-Originaldateien bytegleich. Keine neue Lieferabhängigkeit oder Native-/12.2.2-Laufzeitprüfung.

- **01.01.2027, #428:** Praxis DE/EN: ProgressBar-Anzeigegrenzen und fachlicher Zähler getrennt; Locked-Fluent-Headless 12.2.1 prüft sechs tatsächliche Zustände bei OneWay, Coercion, gleichen Grenzen und altem Percentage im indeterminate-Modus. Zwei Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit oder Native-/12.2.2-Laufzeit-/Pixelprüfung.

- **01.01.2027, #430:** Grundlagen DE/EN: DynamicResource gegenüber einmaliger Ressourcenabfrage, näherer null-Schlüssel und fehlender Schlüssel zeigen Metadatenstandard statt Style im geprüften lokalen Binding; Wiederherstellung und Dispose getrennt. Tatsächlicher roter Ersttest und eigene Locked-Fluent-Headless-12.2.1-Probe; sechs gepinnte 12.2.1/12.2.2-Originaldateien bytegleich. Keine neue Lieferabhängigkeit, XAML-Parser-/Theme-/Native-/12.2.2-Laufzeitprüfung.

- **01.01.2027, #432:** Controls DE/EN: Image Measure/Arrange/Render getrennt; tatsächliche IImage.Draw-Rechtecke von sechs Stretch-/StretchDirection-Profilen, Nullfläche und Quellentfernung. Uniform/UpOnly kann mittig zuschneiden, UniformToFill/DownOnly unbefüllte Fläche haben. Fünf gepinnte 12.2.1/12.2.2-Originaldateien bytegleich; eigener Locked-Headless-12.2.1-Nachweis ohne Pixel/Native/12.2.2-Laufzeit, keine neue Lieferabhängigkeit.

- **01.01.2027, #434:** Praxis Async-Preview DE/EN: synchrone Cancellation- und PropertyChanged-Rückrufe können neue Vorschau C starten. Zwei rote Basistests und separater roter Negativtest ohne zweite Identitätsprüfung; korrigierter Linux-Fluent-Headless-12.2.1-Lauf verhindert veraltetes Loading/Cancel und unnötigen Loader B. .NET 10.0.15-Originalquellen gepinnt; keine neue Lieferabhängigkeit oder allgemeine Reentranz-, Ausnahme- oder Native-Garantie.

- **01.01.2027, #436:** Grundlagen DE/EN: IsEnabled, wirksamer Eingabezustand, CanExecute und :disabled getrennt; sieben echte Fluent-Headless-12.2.1-Zustände mit Eltern-/Kind-Deaktivierung, Benachrichtigung und tatsächlicher Klickzählung. Zwei Originaldateien 12.2.1/12.2.2 bytegleich; keine neue Lieferabhängigkeit, keine Native-/Fokus-/Screenreader-/12.2.2-Laufzeit- oder Autorisierungsprüfung.

- **01.01.2027, #438:** TextBox DE/EN: MaxLength begrenzt eingegebene UTF-16-Einheiten; direkte Textzuweisung und nachträgliches Senken truncieren nicht, Auswahlersetzung berücksichtigt freigegebene Einheiten; isolierter hoher Surrogatwert und verlorener Combining-Akzent tatsächlich beobachtet. Sieben Locked-Fluent-Headless-12.2.1-Fälle; gepinnte 12.2.1/12.2.2-Quellen, MaxLength-Pfad unverändert, Undo-Echo geändert. Keine neue Lieferabhängigkeit, keine Native-/IME-/Clipboard-/Screenreader-/12.2.2-Laufzeitprüfung.

- **01.01.2027, #440:** Praxis Inspektionszeit DE/EN: importierter nicht rasterkonformer Wert mit Sekunden/Bruchteilen bleibt beim Öffnen/Escape, Bestätigung ohne weitere Eingabe kann ihn ändern; sichtbare Sekunden bleiben bei Rasterwert erhalten, Bruchteile nicht. Fünf echte Zustände des gebundenen Locked-Fluent-Headless-12.2.1-Beispiels, drei Originaldateien 12.2.1/12.2.2 bytegleich. Keine allgemeine Rundungsregel, keine Native-/Pixel-/Kultur-/12.2.2-Laufzeit-/Fachspeicherprüfung, keine neue Lieferabhängigkeit.

- **01.01.2027, #442:** Grundlagen DE/EN: Instanzhandler-Route bleibt trotz RemoveHandler im Tunnel bestehen, doppelte Registrierung und nächste Route unterschieden, lokaler Zustands-Guard verhindert Wirkung beim verbleibenden Aufruf. Vier zusätzliche tatsächliche Locked-Linux-Headless-Fälle je Avalonia 12.2.1/12.2.2; gepinnte Interactive-/EventRoute-Quellen. Keine neuen Lieferabhängigkeiten, keine Klassenhandler-, Native-, asynchrone oder allgemeine Reentranzprüfung.

- **01.01.2027, #444:** Controls DE/EN: NumericUpDown F2-Anzeige und gebundene Dezimalpräzision getrennt; unverändertes Enter bewahrt den ursprünglichen Wert, eine andere parsebare Schreibweise ändert ihn, F1 und Spinner nutzen weiterhin den zugrunde liegenden Dezimalwert. Fünf echte Locked-Fluent-Headless-12.2.1-Fälle, Originaldatei 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine Native-/12.2.2-Laufzeit-/allgemeine Kultur-/Fachrundungsprüfung.

- **01.01.2027, #446:** Praxis DE/EN: MaskedTextBox-Pflichtziffern können auch bei AsciiOnly=true arabisch-indische und Fullwidth-Ziffern akzeptieren; ASCII-Fachprüfung in Apply bleibt getrennt. Vier tatsächliche gebundene Locked-Fluent-Headless-12.2.1-Gegenproben, gepinnte 12.2.1/12.2.2- und .NET-10.0.15-Quellen; keine neue Lieferabhängigkeit, keine Native-/IME-/Clipboard-/12.2.2-Laufzeitprüfung.

- **01.01.2027, #448:** Grundlagen DE/EN: LostFocus-/Explicit-Zielentwurf wird durch Source-/Context-Wechsel nicht geschützt; Rückschreiben, erneutes Lesen und fachliche Abnahme getrennt. Sieben tatsächliche Zustandsgruppen im Locked-Fluent-Headless-12.2.1 mit ReflectionBinding, drei Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine Native-/IME-/CompiledBinding-/12.2.2-Laufzeit- oder Datenbankprüfung.

- **02.01.2027, #450:** Controls DE/EN: dynamisches Zusammenführen zweier ausgewählter RadioButton-Gruppen führt nicht von selbst zur Einzelauswahl. Sechs tatsächliche Locked-Fluent-Headless-12.2.1-Zustände (Gruppenwechsel, unveränderter Klick, neue Auswahlflanke, explizite Leerauswahl und erneute Auswahl); zwei Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine Native-/12.2.2-Laufzeit-/dynamische Binding-Prüfung.

- **02.01.2027, #452:** Praxis DE/EN: DatePicker beim Wechsel zweier UTC-gleicher, kalendarisch verschiedener DateTimeOffset-Werte. Sechs tatsächliche gebundene Locked-Fluent-Headless-12.2.1-Zustände vergleichen ViewModel, Zielwert, Tagestext und Ereignisse; gepinnte 12.2.1/12.2.2-DatePicker-/EffectiveValue- und .NET-10.0.15-Quellen. Keine neue Lieferabhängigkeit, keine Native-/DST-/Persistenz-/12.2.2-Laufzeitprüfung.

- **02.01.2027, #454:** Grundlagen DE/EN: Focus()-Rückgabe, tatsächliches Fokusziel, IsKeyboardFocusWithin und geroutete GotFocus/LostFocus-Ereignisse bei Geschwisterwechsel, Abbruch, Umleitung und Ausblenden getrennt. Sieben tatsächliche Locked-Fluent-Headless-12.2.1-Zustände; vier Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine Native-/Tab-/Screenreader-/12.2.2-Laufzeitprüfung.

- **02.01.2027, #456:** Controls DE/EN: ListBox SelectionMode und Selection.SingleSelect können nach direktem Modellwechsel divergieren; SelectedItem bleibt unverändert trotz drei ausgewählter Container. Neun tatsächliche gebundene Locked-Fluent-Headless-12.2.1-Zustände prüfen Indexmenge, Primärwert, Container und Ereignisse; drei Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine Native-/Virtualisierungs-/Screenreader-/12.2.2-Laufzeitprüfung.

- **02.01.2027, #458:** Praxis Stable Selection DE/EN: ursprünglicher synchroner Items-Empfänger sieht alten Record außerhalb neuer Liste; roter Basistest nach erfolgreichen UI-Prüfungen. Zusammengehörige Liste und Auswahl vor der ersten Meldung setzen, nach Items-Rückmeldung erneut bestätigen. Drei tatsächliche synchrone Modellbeobachtungen und vier bestehende gebundene UI-Abläufe unter Locked-Linux-Headless 12.2.1, gepinnte 12.2.1/12.2.2-Originaldatei bytegleich. Keine neue Lieferabhängigkeit, keine allgemeine atomare Binding-Transaktion/Native-/Reentranz-Prüfung.

- **02.01.2027, #460:** Grundlagen DE/EN: zwei bedingte Styles im selben Host besitzen gleiche Priorität; der spätere passende Setter gewinnt trotz zusätzlicher Klasse des früheren. Sieben tatsächliche Locked-Linux-Fluent-Headless-12.2.1-Zustände prüfen sichtbare Caption, DirectProperty, lokales Override, ClearValue, Klassenwechsel und nachträglich angehängten Style; fünf Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine allgemeine Style-Host-/XAML-Parser-/Native-/12.2.2-Laufzeitprüfung.

- **02.01.2027, #462:** Controls DE/EN: TreeView-Datenwahl kann bei eingeklapptem oder fremdem Knoten ohne sichtbaren gewählten Container bestehen; AutoScrollToSelectedItem öffnet im geprüften Beispiel keine Eltern. Sechs tatsächliche gebundene Locked-Fluent-Headless-12.2.1-Zustände prüfen Objektidentität, Auswahlmenge, Container, Detail und Ereignisse; zwei Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine Native-/Scrollposition-/dynamische Baumänderungs-/12.2.2-Laufzeitprüfung.

- **02.01.2027, #464:** Praxis Statuskarten DE/EN: ursprünglicher Array-Austausch lässt Review-Text Pending trotz Modell Approved (roter Basistest). Private ObservableCollection und ReadOnlyObservableCollection, tatsächlicher Approve-review-Button, Record-Identität und genau ein Replace-Ereignis, Wiederholung ohne Änderung. Locked-Linux-Fluent-Headless 12.2.1; drei Originaldateien 12.2.1/12.2.2 bytegleich, .NET 10.0.15 gepinnt. Keine neue Lieferabhängigkeit, keine Native-/12.2.2-Laufzeit-/Hintergrundthread-/dynamische Reihenfolgeprüfung.

- **02.01.2027, #466:** Grundlagen DE/EN: Objektfehler, Property-Fehlerliste und HasErrors getrennt; leere/null ErrorsChanged-Benachrichtigung löst erneute benannte Abfrage aus, fremder Name nicht. Sechs echte Locked-Fluent-Headless-12.2.1-Zustände, absichtlich inkonsistenter HasErrors-Pfad als Negativkontrolle, drei Originaldateien 12.2.1/12.2.2 bytegleich. Keine neue Lieferabhängigkeit, keine allgemeine Formular-/Native-/Nebenläufigkeits-/CompiledBinding-/Persistenzprüfung.

- **02.01.2027, #468:** Controls DE/EN: SelectableTextBlock hält numerische Endpunkte bei Textwechsel; kurzer Text klemmt beide Werte, längerer Text kann Auswahl wiederherstellen. Sechs tatsächliche Locked-Fluent-Headless-12.2.1-Zustände prüfen Bindung, CanCopy und abgefangene Kopieranforderung, expliziter Reset. Gepinnte 12.2.1/12.2.2-Quellen; keine neue Lieferabhängigkeit, keine Native-/Clipboard-/IME-/12.2.2-Laufzeitprüfung.

- **02.01.2027, #470:** Praxis ProfileSelection DE/EN: feste eindeutige Profil-ID ordinal in bestehender Liste auflösen statt neues Objekt erzeugen; unbekannte/leere ID leert Auswahl, Wiederholung bleibt unverändert. Sieben tatsächliche Locked-Linux-Fluent-Headless-12.2.1-Buttonpfade, Referenz, Index, Detail und Ereignisse; zwei 12.2.1-/12.2.2-Originaldateien bytegleich. Keine neue Lieferabhängigkeit, keine tatsächliche Settings-Persistenz, dynamische Liste, Native-/12.2.2-Laufzeitprüfung.
