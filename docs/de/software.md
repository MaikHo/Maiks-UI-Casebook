# NuGets und Software

Hier findest du Pakete und Beispielanwendungen für AvaloniaUI mit C#. Die Einträge sind Quellen zum Nachschlagen und Ausprobieren. Sie sind keine Empfehlung, eine Abhängigkeit ungeprüft zu übernehmen.

## Avalonia

**NuGet-Paket · Avalonia 12.2.1**

Das UI-Framework verbindet C# mit XAML. Diese Version ist die Referenz für die Controls im Casebook. Wenn du einen Ausschnitt nachbauen möchtest, prüfe zuerst die Version des vollständigen Beispielprojekts.

[NuGet-Paket Avalonia 12.2.1](https://www.nuget.org/packages/Avalonia/12.2.1) · [Framework-Quellcode](https://github.com/AvaloniaUI/Avalonia)

## Solitaire

**Beispielanwendung · kein NuGet-Eintrag**

Die Avalonia-Beispielanwendung zeigt, wie Desktop, Browser und mobile Einstiegspunkte eine gemeinsame Oberfläche nutzen können. Der Link dient zum Lesen der Projektstruktur; das Casebook liefert keinen Code und keine Assets der App aus.

[Solitaire auf GitHub](https://github.com/AvaloniaUI/Solitaire) · [Geprüfter README-Stand](https://github.com/AvaloniaUI/Solitaire/blob/82fa813c35ac120931b1568ce24d1bb1cc68043c/README.md)

## Avalonia.Labs

**Quellenprojekt · experimentell**

Avalonia erprobt hier unter anderem neue Layouts und Controls. Die APIs können sich ändern; Labs ist kein Nachweis dafür, dass ein Control in der stabilen Avalonia-Version enthalten ist.

[Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Labs/blob/8707493da327e8dccd57bddee2478be66cfc7edb/README.md)

## Avalonia.Controls.WebView

**NuGet-Paket · plattformabhängig**

Bettet Webinhalte in ein Avalonia-Fenster ein. `NativeWebView`, `NativeWebDialog` und `WebAuthenticationBroker` sind verschiedene Einstiegspunkte. Paket- und Plattformbedingungen separat prüfen.

[Avalonia.Controls.WebView auf NuGet](https://www.nuget.org/packages/Avalonia.Controls.WebView/12.1.2) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Controls.WebView/blob/d5b824eb9cbf2bbc0737eee6555958303085e86d/Readme.md)

## Avalonia.Templates

**NuGet-Templatepaket · Entwicklungswerkzeug**

Projektvorlagen für `dotnet new`. Der geprüfte README-Stand nennt .NET 11 als Standard und .NET 10 als Option. Das Paket wird nicht als Laufzeitbibliothek in die Anwendung eingebunden.

[Avalonia.Templates auf NuGet](https://www.nuget.org/packages/Avalonia.Templates/) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Templates/blob/8ca601628057e0b5fa45af11b97091c3d4a9e741/README.md)

## Avalonia.ContributionBot

**Entwicklungswerkzeug · GitHub Actions**

Hilft dem Avalonia-Projekt, Beiträge und die Zustimmung zum Contributor License Agreement zu verwalten. Kein UI-Control und keine Anleitung zur Installation im Casebook.

[Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.ContributionBot/blob/342e8e379de1b9c6789dd5f22a610744885ab943/README.md)

## Avalonia.BuildServices

**NuGet-Paket · Build-Zeit**

Paket für Build-Dienste einschließlich Build-Telemetrie laut Upstream. Dieser Eintrag beschreibt die Projektfunktion, nicht das gemessene Netzwerkverhalten eines bestimmten Builds.

[Avalonia.BuildServices auf NuGet](https://www.nuget.org/packages/Avalonia.BuildServices/12.0.0) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.BuildServices/blob/fe6497bf58496241fa06aa73a120ecb7fb8cb2ae/README.md)

## AvaloniaEdit

**NuGet-Pakete · Editor und separate TextMate-Anbindung**

Texteditor-Control mit Zeilennummern, Syntaxhervorhebung und Codefaltung. `AvaloniaEdit.TextMate` ist separat; für eine Übernahme müssen die Lizenzen der tatsächlich verwendeten Grammatiken und Themes geprüft werden.

[Avalonia.AvaloniaEdit auf NuGet](https://www.nuget.org/packages/Avalonia.AvaloniaEdit/12.0.0) · [AvaloniaEdit.TextMate auf NuGet](https://www.nuget.org/packages/AvaloniaEdit.TextMate/12.0.0) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/AvaloniaEdit/blob/9eeba9bd10ebfc96d1a20ec95f42789debf99e51/README.md)

## Avalonia.Controls.DataGrid

**NuGet-Paket · abgekündigt**

Tabellen-Control für bestehende Anwendungen. Das Upstream-README nennt Fehlerkorrekturen trotz Abkündigung und verweist für lesende Tabellen auf `TableView`. Ein Austausch in bestehendem Code ist damit nicht getestet.

[Avalonia.Controls.DataGrid auf NuGet](https://www.nuget.org/packages/Avalonia.Controls.DataGrid/12.1.2) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Controls.DataGrid/blob/ce88ee161f3cddb58bdeccabec0a4a9198bb2482/readme.md)

## Avalonia.Controls.ItemsRepeater

**NuGet-Paket · historisch, Repository archiviert**

Stellt Elemente wiederholt dar, ohne eine vollständige Listenansicht vorzugeben. Das Projekt wurde eingestellt. Der Paketlink dient zum Nachschlagen bei älterem Code.

[Avalonia.Controls.ItemsRepeater auf NuGet](https://www.nuget.org/packages/Avalonia.Controls.ItemsRepeater/) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Controls.ItemsRepeater/blob/ab77648f78ceb715138642d01546bc1710229a00/readme.md)

## Avalonia.Controls.TreeDataGrid

**NuGet-Paket · öffentliches Altprojekt archiviert**

Kombiniert Baum- und Tabellendarstellung. Das Upstream-README nennt Avalonia Accelerate als unterstützte Nachfolge. Lizenz und Wartung der Nachfolgeversion ergeben sich nicht aus dem alten Paketlink.

[Avalonia.Controls.TreeDataGrid auf NuGet](https://www.nuget.org/packages/Avalonia.Controls.TreeDataGrid/) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Controls.TreeDataGrid/blob/914572f49ac4b51a2e1ea037a86ff3a494385a5f/readme.md)

## Avalonia.Headless.Integrations

**NuGet-Pakete · Testwerkzeuge**

Bindet die Avalonia-Headless-Plattform an xUnit und NUnit an. Die Plattform selbst bleibt im Avalonia-Hauptrepository. Headless-Tests ersetzen keine Prüfung eines nativen Fensters.

[Avalonia.Headless.XUnit auf NuGet](https://www.nuget.org/packages/Avalonia.Headless.XUnit/12.2.1) · [Avalonia.Headless.NUnit auf NuGet](https://www.nuget.org/packages/Avalonia.Headless.NUnit/12.2.1) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Headless.Integrations/blob/1e773a49d57e439439e7e51613c639ebc7cfad4f/README.md)

## Avalonia.HtmlRenderer

**NuGet-Paket · begrenztes HTML-Rendering**

Stellt ausgewählte HTML-Inhalte dar, ist aber kein Ersatz für einen modernen WebView. Das README weist auf enthaltenen BSD-3-Clause-Code hin; hier ist das Paket nur verlinkt.

[Avalonia.HtmlRenderer auf NuGet](https://www.nuget.org/packages/Avalonia.HtmlRenderer/12.0.0) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/blob/f8f24758d480566859466f8fa4cf9dffe425c11d/README.md)

## ControlCatalog.Avalonia.Standalone

**Beispielanwendung · kein NuGet**

Eigenständige Control-Galerie. Die Projektdateien deklarieren .NET 10 für Browser, Desktop, Android und iOS. Der Workflow zielt auf das Browserprojekt; ein erfolgreicher Lauf auf diesen Plattformen wurde hier nicht geprüft.

[Geprüfter Quell- oder Release-Stand](https://github.com/timunie/ControlCatalog.Avalonia.Standalone/tree/dd3ce1e18e3a68901b4a0485ed99585ef6ba8120)

## AdvancedTodoList

**Beispielanwendung · Vorführprojekt**

Das Repository dient der Bereitstellung einer Avalonia-Aufgabenliste. Die Lernquelle bleibt Avalonia.Samples; dieses Repo ist weder eine zweite Anleitung noch ein NuGet-Paket.

[Geprüfter Quell- oder Release-Stand](https://github.com/timunie/AdvancedTodoList/tree/43c22cf1c13b1f777704dbfd9bc69b33edfffe86)

## IconPacks.Avalonia

**NuGet-Paket · Icons**

Icon-Controls, Markup Extensions und Converter für Avalonia. Lizenzen der einzelnen Iconsets vor einer Übernahme prüfen, nicht aus der Projektlizenz ableiten.

[NuGet-Paket](https://www.nuget.org/packages/IconPacks.Avalonia/2.0.0) · [Geprüfter Quell- oder Release-Stand](https://github.com/MahApps/IconPacks.Avalonia/tree/44ee23acd22e33da887df383e9b2a53293b7cee6)

## FluentAvaloniaUI

**NuGet-Paket · WinUI-inspirierte Controls**

Das Paket 3.1.0 zielt auf .NET 10 und nennt Avalonia ab 12.1.0. Das geprüfte README beschreibt einen älteren Stand. Für die Abhängigkeiten gilt das konkret gewählte Paket, nicht die README-Version.

[NuGet-Paket](https://www.nuget.org/packages/FluentAvaloniaUI/3.1.0) · [Geprüfter Quell- oder Release-Stand](https://github.com/amwx/FluentAvalonia/tree/e6def96e6281b79cb859e7984c7807e911e90878)

## LiveMarkdown.Avalonia

**NuGet-Paket · nur verlinkt, Apache-2.0**

Stellt Markdown dar, das nach und nach eintrifft. Keine Bibliothek, Quelltexte oder Assets ins Casebook übernommen.

[NuGet-Paket](https://www.nuget.org/packages/LiveMarkdown.Avalonia/3.1.0) · [Geprüfter Quell- oder Release-Stand](https://github.com/DearVa/LiveMarkdown.Avalonia/tree/7e1af727ced7d5ee2623501432124b003965527e)

## AvaloniaGraphControl

**NuGet-Paket · Graphdarstellung**

Zeigt Graphen über `GraphPanel` und bündelt eine angepasste MSAGL-Fassung. Die mitgelieferten Komponenten und die Eignung für die gewünschte Avalonia-Version separat prüfen.

[NuGet-Paket](https://www.nuget.org/packages/AvaloniaGraphControl/0.7.0) · [Geprüfter Quell- oder Release-Stand](https://github.com/Oaz/AvaloniaGraphControl/tree/8e076840dd332610580e1c6d68935cc7889bd724)

## CSharpEditor

**NuGet-Paket · nur verlinkt, GPL-3.0**

C#-Editor mit Codevervollständigung und Compilerdiagnose. Keine Übernahme; aktuelle Avalonia-Kompatibilität nicht getestet.

[NuGet-Paket](https://www.nuget.org/packages/CSharpEditor/1.1.6) · [Geprüfter Quell- oder Release-Stand](https://github.com/arklumpus/CSharpEditor/tree/41c1941c8878d1b46f8ebd349fa285e7b3ecdfe3)

## NP.Ava.Visuals

**NuGet-Paket · Controls und Helfer**

Visuelle Controls und Behaviors. Laut NuGet zielt Paket 1.0.55 auf .NET 10 und Avalonia ab 12.1.0; die geprüfte Projektdatei nennt eine ältere Version.

[NuGet-Paket](https://www.nuget.org/packages/NP.Ava.Visuals/1.0.55) · [Geprüfter Quell- oder Release-Stand](https://github.com/npolyak/NP.Ava.Visuals/tree/018fd5502f92abad95b3f78fe3bab53516aabe14)

## Deadpikle.AvaloniaProgressRing

**NuGet-Paket · Fortschrittsanzeige**

Ringförmige Anzeige von Fortschritt. Der stabile geprüfte Paketstand ist 0.11.0. Vorabversionen in NuGet und GitHub-Tags nicht als denselben Veröffentlichungsstand behandeln.

[NuGet-Paket](https://www.nuget.org/packages/Deadpikle.AvaloniaProgressRing/0.11.0) · [Geprüfter Quell- oder Release-Stand](https://github.com/Deadpikle/AvaloniaProgressRing/tree/ee9704480d3e1d435a60534420bbe76dcd69341c)

## MayShow

**Software · nur verlinkt, eigene Lizenz**

Avalonia-Desktop-App, die Bilder und PDF-Dateien zu einem PDF-Bericht zusammenfasst. Die als `MIT NON-AI License` bezeichnete Lizenz enthält zusätzliche Einschränkungen und ist keine Standard-MIT-Lizenz.

[Geprüfter Quell- oder Release-Stand](https://github.com/Deadpikle/MayShow/releases/tag/1.5.2b) · [Lizenzbedingungen](https://github.com/Deadpikle/MayShow/blob/7d1b11696b248ae727506e7e4a9c765d8082e7e9/LICENSE.md)
