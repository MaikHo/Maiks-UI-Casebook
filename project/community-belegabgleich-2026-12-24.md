# Community-Belegabgleich · 24.12.2026

Fortsetzung von [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137) und dem [Profilinventar](community-profilinventar-2026-12-23.csv). Ausgangsstand `e374c004de3b948bcf7d24d75189bf9391dde8cc`.

## Belegzuordnung statt erneuter Zufallssichtung

Der [Belegindex](community-belegindex-2026-12-24.csv) enthält jede der 1.062 Inventarzeilen genau einmal, über das Paar Profil/Repository ohne Beachtung der Großschreibung zugeordnet. Dies ist ein **Belegindex, keine abgeschlossene fachliche Abnahme**. Er verknüpft bestehende öffentliche Berichtszeilen und Issue-Kommentare mit vollständigen SHA-gelinkten GitHub-Originaldateien oder Bäumen, ergänzt dokumentierte Original-Link-Verweise aus früherer Quellsichtung und unterscheidet leere Repositories, bereits katalogisierte Verweise und reine Erstklassifikation.

| Profil | Gesamt | PUB | PIN | EMPTY | CAT | META |
|---|---:|---:|---:|---:|---:|---:|
| Dirkster99 | 47 | 12 | 0 | 0 | 0 | 35 |
| kekekeks | 182 | 61 | 52 | 2 | 0 | 67 |
| grokys | 213 | 69 | 17 | 127 | 0 | 0 |
| wieslawsoltes | 620 | 327 | 199 | 1 | 26 | 67 |
| **Gesamt** | **1.062** | **469** | **268** | **130** | **26** | **169** |

- **PUB**: SHA-gepinnter Link in einem veröffentlichten Bericht oder einem der 104 gelesenen Issue-Kommentare; der Nachweisanker `#137:comment:<ID>` bedeutet `https://github.com/MaikHo/Maiks-UI-Casebook/issues/137#issuecomment-<ID>`. Ein Link kann auch eine Vergleichsquelle sein; die dortige konkrete Entscheidung muss beim Abschluss geprüft werden. Keine automatische Übernahme.
- **PIN**: ergänzender öffentlicher SHA-gepinnter Original-Link aus früherer Sichtung; fachliche Zuordnung/Entscheidung separat abgleichen. Nur öffentliche Links, keine internen Notizen oder personenbezogenen Arbeitsdaten.
- **EMPTY**: API-Größe 0 und tatsächlich keine Branches beim jeweiligen datierten Einzelcheck. Keine erreichbare Quellrevision oder Versions-/Lizenzprüfung; kein Katalogeintrag. 127 grokys-TestProject-Repositories wurden am 22.12. einzeln geprüft; drei weitere unten am 24.12.
- **CAT**: Repo-URL steht im vorhandenen deutschen Softwarekatalog am Ausgangscommit, aber kein Treffer eines exakten SHA-Links im Belegabgleich. Kein zweiter Eintrag; konkreten Quellstand und Entscheidung später zuordnen.
- **META**: nur Erstklassifikation und Repo-Link verknüpft. Nicht automatisch Ausschluss, insbesondere bei offenem/unklarem UI-Hinweis. Das ursprüngliche Inventar enthält Archivstatus, Fork und Pushdatum. Metadaten sind keine aktuelle Wartungszusage.

Die Kategorien sind disjunkt; Mehrfachquellen bleiben beim kanonischen Repo verbunden. Ein scheinbar fehlender Link beweist nicht fehlende Vorarbeit. 169 META-Zeilen und 26 CAT-Verweise sind die nächste gezielte Abgleichgruppe, nicht die Zahl offener Akzeptanzkriterien. Auch bei PUB/PIN werden konkrete Entscheidungen vor Abschluss überprüft. Keine vollständige Dateiinhalts-, Laufzeit- oder Lieferlizenzprüfung behauptet.

## Neun neue Einzelentscheidungen

Sieben zuvor ohne gepinnte Verknüpfung verbliebene wieslawsoltes-Forks anhand von Metadaten, 14 vollständigen rekursiven Default-Branch-Bäumen, SHA-genauen Originaldateien und Parent-Vergleich geprüft. Kein Avalonia-/AXAML-Dateipfad im jeweiligen gelesenen Baum; die folgende Entscheidung stützt sich zusätzlich auf die konkreten Projekt-/README-Dateien, nicht nur den Namen. Keine Software ausgeführt, keine Fremdübernahme.

| Repository | Fork/Original-Commitdatum (UTC) · Zustand Fork | Entscheidung | Konkreter Beleg |
|---|---|---|---|
| vello | 2026-10-02 / 2026-12-21 · nicht archiviert | Rust-GPU-Renderer; kein Avalonia-C#-Original, nur Rendering-Vergleich; VelloSharp separat. Cargo-Workspace 0.11.0 / 0.12.1, Rust 1.89. | [Fork](https://github.com/wieslawsoltes/vello/blob/f3000c8d9e7a9c7e6abb09b9587238bf8b4860ff/Cargo.toml) · [Original](https://github.com/linebender/vello/blob/b14c41d4efb5aa1127c8509366185559cbd08720/Cargo.toml) |
| windirstat | 2026-08-20 / 2026-12-23 · nicht archiviert | Windows-Datenträgeranalyse; Treemap-Idee, keine Avalonia/C#-Übernahme. | [Fork](https://github.com/wieslawsoltes/windirstat/blob/03d324198a1de33ee865a252d4173eb973ab80f7/README.md) · [Original](https://github.com/windirstat/windirstat/blob/e0078ef38a7d2561434b8803e628a12451d47085/README.md) |
| winforms-datavisualization | 2021-12-16 / 2022-09-01 · nicht archiviert | WinForms-Chart-Bibliothek netcoreapp3.0; kein Avalonia-Control. | [Fork](https://github.com/wieslawsoltes/winforms-datavisualization/blob/0c5cd04e59ebbd19022f6547b30f64b39808cc62/src/System.Windows.Forms.DataVisualization/ChartWin.csproj) · [Original](https://github.com/dotnet/winforms-datavisualization/blob/022f396f0561532c58d3af6f16cba8daa4386ce6/src/System.Windows.Forms.DataVisualization/ChartWin.csproj) |
| wmf | 2023-04-10 / 2017-04-12 · nicht archiviert | WMF-Reader/Writer ohne Avalonia-UI; Fork netstandard2.0/net6/net7/net461, Original .NET 3.5. | [Fork](https://github.com/wieslawsoltes/wmf/blob/a99e43a470ea0d14cfc9b437dc3606921c83dba2/src/library/Library.csproj) · [Original](https://github.com/papnkukn/wmf/blob/16d427e26276034df67750ecfe790e6f3bb48617/library/Library.csproj) |
| XmlParser-Roslyn | 2026-02-05 / 2026-08-19 · nicht archiviert | XML-Parser net8/netstandard2.0; Visual-Studio-WPF-Editor net472, kein Avalonia-Control. | [Fork](https://github.com/wieslawsoltes/XmlParser-Roslyn/blob/8ae78cc7ae08e968e44758910ade7ef44e8e3420/src/Microsoft.Language.Xml.Editor/Microsoft.Language.Xml.Editor.csproj) · [Original](https://github.com/KirillOsenkov/XmlParser/blob/818cd03f1bab0443a242c774db7457eb33601f22/src/Microsoft.Language.Xml.Editor/Microsoft.Language.Xml.Editor.csproj) |
| XmlSyntaxVisualizer | 2019-06-16 / 2019-06-16 · nicht archiviert | React-16-Webanwendung, identischer Fork/Original-Commit; kein C#/Avalonia. | [Fork](https://github.com/wieslawsoltes/XmlSyntaxVisualizer/blob/201d6703ddc9b29d1ce4094b421e32f933343017/package.json) · [Original](https://github.com/garuma/XmlSyntaxVisualizer/blob/201d6703ddc9b29d1ce4094b421e32f933343017/package.json) |
| XmlSyntaxVisualizerUWP | 2020-04-14 / 2020-04-14 · nicht archiviert | UWP-Projekt (UAP 10.0.18362.0), identischer Commit; keine Avalonia-UI. | [Fork](https://github.com/wieslawsoltes/XmlSyntaxVisualizerUWP/blob/c54d15d9f06f0f3f098c7c1882321431ba96b1e3/XmlSyntaxVisualizerUwp.csproj) · [Original](https://github.com/michael-hawker/XmlSyntaxVisualizerUWP/blob/c54d15d9f06f0f3f098c7c1882321431ba96b1e3/XmlSyntaxVisualizerUwp.csproj) |
| kekekeks/nrfb | nicht archiviert · Größe 0 · kein Branch | Keine erreichbare Quellrevision; kein Katalogeintrag. | [Repository](https://github.com/kekekeks/nrfb) · [Branch-Liste](https://api.github.com/repos/kekekeks/nrfb/branches) |
| kekekeks/test-repo-to-check-issue-discussion-interaction | nicht archiviert · Größe 0 · kein Branch | Keine erreichbare Quellrevision; kein Katalogeintrag. | [Repository](https://github.com/kekekeks/test-repo-to-check-issue-discussion-interaction) · [Branch-Liste](https://api.github.com/repos/kekekeks/test-repo-to-check-issue-discussion-interaction/branches) |

Vello selbst ist Rust, während die gesondert katalogisierte .NET-Brücke VelloSharp einen anderen Beleg verlangt. WinDirStat kann als unverbindliche Treemap-Idee dienen, nicht als Avalonia-Code. XML-Parser, React-Visualizer und UWP-Sample sind unterschiedliche Technologien. Kein neuer Software-/NuGet-Eintrag, keine Installation und keine behauptete MIT-Freigabe ausgelieferter Abhängigkeiten.

## Fünfzehn weitere Einzelentscheidungen

Zuvor im Belegindex nur als META verknüpfte Nicht-Forks konkret zugeordnet (24.12.2026). Einige waren bereits fachlich eingeordnet; dieser Schritt sichert ihre genauen Nachweise statt eine neue Katalogprüfung vorzutäuschen. Vierzehn vollständige rekursive Default-Branch-Bäume ohne Avalonia-/AXAML-Dateipfade sowie die angegebenen Originaldateien geprüft. Für UnoEdit API-Größe 0 und leere Branch-Liste bestätigt. Pushdatum ist Metadatenstand, keine Wartungszusage. Keine Programme ausgeführt oder Inhalte übernommen.

| Repository | Letzter Push (UTC) · Zustand | Entscheidung | Konkreter Beleg |
|---|---|---|---|
| UnoEdit | 2026-10-08 · nicht archiviert | Größe 0; keine Branches und keine erreichbare Revision. | [Quelle 1](https://api.github.com/repos/wieslawsoltes/UnoEdit/branches) |
| Veldra3D | 2026-09-10 · nicht archiviert | Privater Node-Paketmanifeststand 0.2.0; Browser-NURBS-Modellierer mit WebGPU/CPU, keine Avalonia-UI. | [Quelle 1](https://github.com/wieslawsoltes/Veldra3D/blob/79e9549be68392fe334faded98160892e92668a1/package.json) |
| Vellum | 2026-11-21 · nicht archiviert | 0.1.0; lokal orientierter HTML/CSS/JavaScript-Designeditor mit WebGPU, kein Avalonia-Control. | [Quelle 1](https://github.com/wieslawsoltes/Vellum/blob/2f569049253edc34c5d11ce31ba16d7ba349df85/README.md) |
| Velora | 2026-09-12 · nicht archiviert | 0.1.0; Next.js 16.3.4 und React 19.2.6, browserbasierte Designanwendung. | [Quelle 1](https://github.com/wieslawsoltes/Velora/blob/68cb6dc4d0298e121d8e82e60febd3272ed2d59d/package.json) |
| Velsign | 2026-09-12 · nicht archiviert | 0.1.0; Next.js/React, PDF-Lib und PDF.js, kein Avalonia-Projekt. | [Quelle 1](https://github.com/wieslawsoltes/Velsign/blob/8365539ca7c151c8e43034e56136b003f3a6f9ac/package.json) |
| VertexForge | 2026-09-07 · nicht archiviert | 1.0.0; Node/JavaScript Polygonmodellierer mit WebGPU, kein Avalonia-Control. | [Quelle 1](https://github.com/wieslawsoltes/VertexForge/blob/35912a0d5a996d8749f5ad08ea07db9d805c26f2/package.json) |
| Veyra | 2026-09-21 · nicht archiviert | 0.1.0; Next.js/React und JavaScript-Pakete, kein Avalonia-UI-Projekt. | [Quelle 1](https://github.com/wieslawsoltes/Veyra/blob/6791115f1d1a77961a83c9149491b74083ad4b88/package.json) |
| VeyraStudio | 2026-09-20 · nicht archiviert | 0.1.0; Next.js/React, separate JavaScript-Pakete für Studio/Controls/Renderer; keine Avalonia-Bibliothek. | [Quelle 1](https://github.com/wieslawsoltes/VeyraStudio/blob/eb330153ff4efdbb68814f009af911359093fa86/package.json) |
| VeyraWorkspace | 2026-10-04 · nicht archiviert | 1.1.0; frameworkfreier Browser-Arbeitsbereich mit WebGPU/WebRTC und Node-SQLite, keine Avalonia-UI. | [Quelle 1](https://github.com/wieslawsoltes/VeyraWorkspace/blob/c76644555e2841e46c5127ce20a72269a90bac99/package.json) |
| VisualizeScene | 2026-10-14 · nicht archiviert | C#-Graph-Editor, Uno.Sdk net10.0-desktop/browserwasm mit SkiaRenderer; als Uno-Vergleich, nicht Avalonia-Control. | [Quelle 1](https://github.com/wieslawsoltes/VisualizeScene/blob/ef632b18283a8c5d8641ca43ad5eb58dc4aabd1f/src/VisualizeScene.Controls.Uno/VisualizeScene.Controls.Uno.csproj) · [Quelle 2](https://github.com/wieslawsoltes/VisualizeScene/blob/ef632b18283a8c5d8641ca43ad5eb58dc4aabd1f/samples/VisualizeScene.Workbench/VisualizeScene.Workbench.csproj) |
| VoltWeave | 2026-09-07 · nicht archiviert | 1.0.0; WebGPU-Schaltplaneditor in JavaScript, kein Avalonia-Projekt. | [Quelle 1](https://github.com/wieslawsoltes/VoltWeave/blob/0384b23585b735eda745596b9ea95335a1f2a7e7/package.json) |
| VoltWeaveCircuitStudio | 2026-09-09 · nicht archiviert | 0.1.0; Browser-Schaltplaneditor und Simulation, kein Avalonia-Projekt. | [Quelle 1](https://github.com/wieslawsoltes/VoltWeaveCircuitStudio/blob/1b4bd4732d5003f9988e8ddd63cde858756619ab/package.json) |
| VoltWeaveStudio | 2026-09-06 · nicht archiviert | 1.0.0; WebGPU/Web-Worker für grafische Programmierung/virtuelle Instrumente, keine Avalonia-UI. | [Quelle 1](https://github.com/wieslawsoltes/VoltWeaveStudio/blob/580693be95da646ca19b77d4298172ee3ea1f1f4/package.json) |
| VortexFX | 2026-09-06 · nicht archiviert | 1.0.0; JavaScript/WebGPU-Editor für prozedurale 3D-Szenen, kein Avalonia-Projekt. | [Quelle 1](https://github.com/wieslawsoltes/VortexFX/blob/499731d50e33d1e1750c92c1222f423902414c13/package.json) |
| WpfUnitTests | 2021-10-03 · archiviert | Archiviertes WPF-Testprojekt, net5.0-windows, UseWPF=true; historischer Testvergleich, keine Avalonia-Bibliothek. | [Quelle 1](https://github.com/wieslawsoltes/WpfUnitTests/blob/593a5b04eb58b9cade72cfb2782dbc75b1c81cb6/tests/WpfUnitTests/WpfUnitTests.csproj) |

VisualizeScene ist ein C#-Vergleich für Graph-Editoren auf Uno, WpfUnitTests ein historischer WPF-Testvergleich. Die Browser-Projekte bleiben mögliche Gestaltungsreferenzen, nicht Avalonia-C#-Software. Keine neue Katalogaufnahme und keine Übernahme von Code, Assets oder Abhängigkeiten.

## Nächster Schritt

Priorität: die noch nicht verknüpften echten UI-Kandidaten aus den 67 wieslawsoltes-META-Zeilen, danach kompakte Belege für die verbleibenden Metadaten-Ausschlüsse in allen Profilen; 26 bekannte Katalog-Links nicht nochmals aufnehmen. #137 bleibt bis zum belegten Entscheid pro Repository offen. Die Anzahl hier ist eine Eingangs-/Belegzählung, keine Anzahl eigenständiger Softwareprodukte.
