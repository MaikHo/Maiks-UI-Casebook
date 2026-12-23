# Community-Profilabgleich am 23.12.2026

Fortsetzung von [#137](https://github.com/MaikHo/Maiks-UI-Casebook/issues/137). Die erste paginierte Bestandsaufnahme vom 13.12.2026 enthielt 1.060 Repositories; seitdem sind im wieslawsoltes-Profil zwei zusätzliche Projekte sichtbar. Am 23.12. erneut GitHub-API `users/{owner}/repos?type=owner&per_page=100&page=N` bis zur letzten Seite gelesen; anhand der Repository-ID je Profil dedupliziert. [Aktueller CSV-Bestand](community-profilinventar-2026-12-23.csv) enthält genau eine Zeile je Profil/Repository, mit getrenntem Fork-, Archiv- und Push-Datum. Die Erstklassifikation wird als historische Grundlage ausgewiesen, nicht als heutiger Laufzeit-, Aktualitäts- oder Lizenznachweis.

| Profil | Erstinventar | Jetzt | Forks | Archiviert |
| --- | ---: | ---: | ---: | ---: |
| Dirkster99 | 47 | 47 | 8 | 0 |
| kekekeks | 182 | 182 | 86 | 2 |
| grokys | 213 | 213 | 33 | 2 |
| wieslawsoltes | 618 | 620 | 127 | 211 |
| Summe | 1060 | 1062 | 254 | 215 |

Die Namen des Erstinventars sind vollständig wiedergefunden, keine Namenslücke. Metadaten allein beweisen weder Wartung noch Avalonia-Kompatibilität. Bereits veröffentlichte Katalogeinträge, die ursprünglichen Inventartabellen in #137, die nachfolgenden Quellensichtungen, PRs #274–288 und der Projektarbeitsstand bleiben getrennte Detailnachweise. Kein Fremdcode oder Paket übernommen.

## Zusätzliche Quellenentscheidungen

| Repository am geprüften Commit | Befund und Entscheidung |
| --- | --- |
| [FerroUI.Dock](https://github.com/wieslawsoltes/FerroUI.Dock/blob/5249d328a897020acc992c7c7a377156e52f8680/FerroDock.Browser/Cargo.toml) | Neues Rust-/WASM-Browserprojekt mit FerroUI und ProGPU, kein Avalonia-C#-Control. Ausschluss. |
| [LeanTesting](https://github.com/wieslawsoltes/LeanTesting/blob/d920414c036145de7ae30ad4df749e0832c2e616/src/LeanTesting.Tool/LeanTesting.Tool.csproj) | Neues .NET-8/10-Tool für Lean-Beweise und Roslyn-Methodeninventar, kein Avalonia-Beispiel. Allgemeiner Testwerkzeug-Kandidat, außerhalb dieses Avalonia-Katalogs. |
| [GummyCat-Fork](https://github.com/wieslawsoltes/GummyCat/blob/1664fce23fa6d2a2b33c0ad9bb0c747dc3cbae72/src/GummyCat/GummyCat.csproj) | .NET 8, Avalonia 11.0.8, Tool 0.2.1; kanonischer Originaleintrag GummyCat 0.3.0 statt Dublette. |
| [WalletWasabi-Fork](https://github.com/wieslawsoltes/WalletWasabi/blob/37285eeb8b0ebc6f4aeeb7ba94f1e0c61606589c/WalletWasabi.Fluent.Desktop/WalletWasabi.Fluent.Desktop.csproj) | Avalonia-Desktop-Host. Kanonischer Originaleintrag Wasabi Wallet als Architekturquelle, kein Sicherheits- oder Finanzproduktnachweis. |
| [PdfSharpTextExtractor](https://github.com/wieslawsoltes/PdfSharpTextExtractor/blob/fef50e4359c868037df89ba66c6645c3ddf05a7f/PdfSharpTextExtractor.csproj) | .NET Standard 2/PDFsharp, kein Avalonia-UI-Beispiel. Ausschluss. |
| [pretext](https://github.com/wieslawsoltes/pretext/blob/b0b86e11ae72c56ee5f4182ce51c2698b15d204a/package.json) | TypeScript-Textlayout 0.0.5, kein Avalonia-C#. Ausschluss. |
| [wskia](https://github.com/wieslawsoltes/wskia/blob/69e1f60e0451a7689d39e4836e2d9c1ed3448485/wskia.csproj) | .NET-6-CLI, SkiaSharp/WASM/AOT-Experiment, keine Avalonia-Abhängigkeit. Ausschluss. |
| [AvalonEdit](https://github.com/wieslawsoltes/AvalonEdit/blob/ed0bd149059469ac9bd39b13cf8a341b12a6c1da/ICSharpCode.AvalonEdit/ICSharpCode.AvalonEdit.csproj) | Baum identisch zu icsharpcode/AvalonEdit, WPF 6.3.2, nicht der Avalonia-Port. Ausschluss. |
| [avalonia-dotnet-templates](https://github.com/wieslawsoltes/avalonia-dotnet-templates/blob/140d605aeaadc8e8a0f5f10693430826b51fc51c/Avalonia.Templates.csproj) | Historischer 0.10.18-Fork; aktueller kanonischer Templates-Eintrag bereits im Katalog. |
| [Avalonia.Ide](https://github.com/wieslawsoltes/Avalonia.Ide/blob/88d5e6e8a1933b100d4b950757db395572f84b16/samples/Editor.Avalonia/Editor.Avalonia.csproj) | .NET Core 2.1, Avalonia 0.7.0; historische IDE-Quelle, keine aktuelle Installationsempfehlung. |
| [Avalonia.Markup.Declarative](https://github.com/wieslawsoltes/Avalonia.Markup.Declarative/blob/32a3a1918b95e40723156d12ebfa76ba5d329fc9/src/Avalonia.Markup.Declarative/Avalonia.Markup.Declarative.csproj) | .NET 8/9, Avalonia 11.3.7, MIT-Deklaration; kanonische Bibliothek bereits im Katalog. |
| [AvaloniaAnalyzers](https://github.com/wieslawsoltes/AvaloniaAnalyzers/blob/c8a1c261977fb31964aa79a1800e7e52b3ee774f/AvaloniaAnalyzers/AvaloniaAnalyzers/AvaloniaAnalyzers.csproj) | Baum identisch zum Parent productinfo; Roslyn 4.0, netstandard2.0. Historischer Entwicklungswerkzeug-Verweis, kein geprüftes aktuelles NuGet. |
| [AvaloniaRibbon](https://github.com/wieslawsoltes/AvaloniaRibbon/blob/23df92b21b30947983721151c40022649eac228f/AvaloniaUI.Ribbon/AvaloniaUI.Ribbon.csproj) | Identischer Parent-Baum, AvaloniaUIRibbon 1.1.0-beta bereits katalogisiert. |
| [AvaloniaVS](https://github.com/wieslawsoltes/AvaloniaVS/blob/9d436c761eb8e07513785276240afe5b09fec858/AvaloniaVS.VS2022/AvaloniaVS.VS2022.csproj) | Historischer VS2022-Extension-Fork, .NET Framework 4.7.2; Quellenverweis, kein aktuell getestetes IDE-Plugin. |
| [AvalonStudio.TerminalEmulator](https://github.com/wieslawsoltes/AvalonStudio.TerminalEmulator/blob/c8ad965266185d6919cb0489b23401fcdd947ef7/src/AvalonStudio.TerminalEmulator/AvalonStudio.TerminalEmulator.csproj) | Identischer Parent-Baum, .NET Core 2.2 und Avalonia 0.7.1-CI, historische Quelle bereits im Katalog. |
| [uno](https://github.com/wieslawsoltes/uno/blob/a480ab79d14137e656f2335c8a1c024376b8a1d9/README.md) | WinUI-API gemäß README, kein Avalonia-Codebeispiel. Ausschluss. |
| [XamlX](https://github.com/wieslawsoltes/XamlX/blob/2597a8da228a45539b210546f7094b2f2285471f/src/XamlX/XamlX.csproj) | Allgemeiner XAML-Compiler, .NET 10/8/standard2.0. Grundlagen-Quellenverweis, kein Avalonia-Control und keine ungeprüfte Paketübernahme. |

Die drei neuen Verweise und ProGPU-Ergänzung aus [#288](https://github.com/MaikHo/Maiks-UI-Casebook/pull/288) sind bereits veröffentlicht. Dieser ergänzende Abgleich belegt die aktuellen Profilzählungen, die neuen Namen, die zusätzlich gelesenen Dateien und die kanonische Einordnung. Er ersetzt nicht die ursprünglichen 1.060 Einzelbewertungen oder beweist anhand einer Namensübereinstimmung deren Vollständigkeit; vor Abschluss von #137 sind die Nachweise abzugleichen. Keine fremden Programme ausgeführt. Website- und Lizenznachweise siehe zugehörigen PR.

GummyCat-Paketnachweis: [NuGet-Manifest 0.3.0](https://api.nuget.org/v3-flatcontainer/gummycat/0.3.0/gummycat.nuspec) benennt Commit 472265d1c555c621a2b44519187e6b64a5716120 und DotnetTool, ohne eigenes Lizenzfeld. Die öffentliche Katalogseite verwendet die offizielle NuGet-Paketseite als Link.
