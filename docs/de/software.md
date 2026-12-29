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

## Avalonia.Labs.Notifications

**NuGet-Paket · plattformabhängige Systembenachrichtigungen · MIT deklariert**

Mit `WithAppNotifications` richtet die Anwendung einen zur Plattform passenden Manager ein. Das Katalogbeispiel verbindet Buttons in XAML mit Methoden im ViewModel: `NativeNotificationManager.Current` liefert den Manager, `CreateNotification` erzeugt eine Meldung, `Show` reicht sie an die Plattform weiter und `NotificationCompleted` meldet unterschiedliche Benutzeraktionen (Antwort, Auswahl, Aktivierung oder Wegwischen). Die Anzeige einer Meldung ist kein Nachweis ihrer Zustellung oder fachlichen Bearbeitung. Auf Apple-Plattformen benötigt die Initialisierung eine Bundle-ID; die Berechtigung und das Systemverhalten müssen separat geprüft werden.

**Versionsgrenze (29.12.2026):** Der offizielle NuGet-Index führt 12.2.0; dessen Manifest nennt MIT, Avalonia ab 12.1.0 und für net8.0 Tmds.DBus.Protocol ab 0.94.1. Es nennt den Release-Commit `6f7ec1eb12ff25a3ead5c7bfe3a3c8bfde52748b`. Der geprüfte Main-Stand `22a3085a62caaa8d331ce79e5e57153c14a1e83d` enthält 13 zusätzliche Commits gegenüber dem Release (13 voraus, 0 zurück); folgende Korrekturen sind in den verglichenen Release-Quelldateien **noch nicht vorhanden**.

| Verhalten | Release-Quellstand 12.2.0 | Späterer Main-Quellstand |
| --- | --- | --- |
| Mehrere Meldungen bei offener Apple-Berechtigungsabfrage | Jeder Show-Aufruf fragt separat an. | Eine ausstehende Berechtigungsaufgabe wird wiederverwendet. |
| Wegwischen | Default-Kategorie wird bei Bedarf erst in CreateNotification ergänzt. | Kategorie vor Registrierung bereitstellen, CustomDismissAction setzen und Wegwischen getrennt melden. |
| Schließen / Ablauf | Nur ausstehende Apple-Anfragen werden entfernt. | Ausstehende und bereits ausgelieferte Meldungen werden entfernt; Close entfernt auch den lokalen Eintrag. |
| Unicode-Antwort | Im CFString-Fallback wird UTF-16-Länge als UTF-8-Bytebudget verwendet. | UTF-16-Codeeinheiten werden direkt kopiert. |
| Windows-Ablaufzeit | Expiration ist vorhanden, aber nicht an den Toast übergeben. | Ablaufzeit wird gesetzt; bei Fehler wird trotzdem angezeigt. |

Die Apple-Implementierung startet das Hinzufügen weiterhin ohne Await; `ActiveNotifications` ist die lokale Manager-Liste, kein belegter Zustellstatus. Der [Apple-Systemvertrag](https://developer.apple.com/documentation/UserNotifications/UNUserNotificationCenter) unterscheidet ausstehende und ausgelieferte Benachrichtigungen; [Microsofts ExpirationTime](https://learn.microsoft.com/en-us/uwp/api/windows.ui.notifications.toastnotification.expirationtime) bezeichnet eine Ablaufzeit, nicht einen Bestätigungsmechanismus.

[NuGet 12.2.0](https://www.nuget.org/packages/Avalonia.Labs.Notifications/12.2.0) · [Paketmanifest](https://api.nuget.org/v3-flatcontainer/avalonia.labs.notifications/12.2.0/avalonia.labs.notifications.nuspec) · [MIT-Quelllizenz](https://github.com/AvaloniaUI/Avalonia.Labs/blob/6f7ec1eb12ff25a3ead5c7bfe3a3c8bfde52748b/LICENSE) · [Release–Main-Vergleich](https://github.com/AvaloniaUI/Avalonia.Labs/compare/6f7ec1eb12ff25a3ead5c7bfe3a3c8bfde52748b...22a3085a62caaa8d331ce79e5e57153c14a1e83d) · [AppBuilder](https://github.com/AvaloniaUI/Avalonia.Labs/blob/22a3085a62caaa8d331ce79e5e57153c14a1e83d/src/Avalonia.Labs.Notifications/AppBuilderExtensions.cs) · [XAML-Ansicht](https://github.com/AvaloniaUI/Avalonia.Labs/blob/22a3085a62caaa8d331ce79e5e57153c14a1e83d/samples/Avalonia.Labs.Catalog/Views/NativeNotifications.axaml) · [ViewModel](https://github.com/AvaloniaUI/Avalonia.Labs/blob/22a3085a62caaa8d331ce79e5e57153c14a1e83d/samples/Avalonia.Labs.Catalog/ViewModels/NativeNotificationsViewModel.cs)

**Prüfgrenze:** Quelltexte und NuGet-Manifest geprüft, kein Paket installiert, keine Fremddateien/Assets übernommen, keine transitive Lieferlizenzprüfung oder native Ausführung. Änderungen im späteren Main-Quellstand nicht als nachgewiesene Fähigkeiten des veröffentlichten Pakets ausgeben.

## Avalonia.Controls.WebView

**NuGet-Paket · plattformabhängig**

Bettet Webinhalte in ein Avalonia-Fenster ein. `NativeWebView`, `NativeWebDialog` und `WebAuthenticationBroker` sind verschiedene Einstiegspunkte. Paket- und Plattformbedingungen separat prüfen.

[Avalonia.Controls.WebView auf NuGet](https://www.nuget.org/packages/Avalonia.Controls.WebView/12.1.2) · [Geprüfter Quellstand](https://github.com/AvaloniaUI/Avalonia.Controls.WebView/blob/d5b824eb9cbf2bbc0737eee6555958303085e86d/Readme.md)

## NativeWebView

**NuGet-Paket · plattformspezifische Backends**

Dieses Community-Projekt von wieslawsoltes ist nicht das oben genannte Paket `Avalonia.Controls.WebView`. Die Anleitung trennt das Control vom Backend, etwa `NativeWebView.Platform.Windows`. Die Plattformmatrix führt den nativen Dialog für Desktop auf; gleiche Funktionen auf allen Plattformen sind nicht belegt. Der geprüfte Paketstand 12.2.0.4 zielt auf .NET 10. MIT-Quelllizenz. Nur verlinkt; kein Paket installiert und keine Laufzeit oder Lieferabhängigkeiten geprüft.

[NativeWebView auf NuGet](https://www.nuget.org/packages/NativeWebView/12.2.0.4) · [Geprüfte Plattformmatrix](https://github.com/wieslawsoltes/NativeWebView/blob/d732a11d13f1851a7e0a1066ffe19fe1a131af68/site/articles/reference/platform-support-matrix.md) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/NativeWebView/blob/d732a11d13f1851a7e0a1066ffe19fe1a131af68/LICENSE)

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

## ProTest

**NuGet-Testwerkzeug · nur verlinkt**

ProTest stellt eine Headless-Plattform für Avalonia bereit. Damit lassen sich beispielsweise Eingaben simulieren und die sichtbaren Elemente eines Tests ohne natives Fenster prüfen. Die getrennten Adapter unterstützen xUnit 3 und 4. Beide Adapter verwenden als Abhängigkeit den Paketnamen `xunit.v3.extensibility.core`; die zulässige Hauptversion unterscheidet sich.

Die geprüften Pakete 12.2.2 unterstützen .NET 8 und .NET 10. Das Basispaket verlangt Avalonia, Avalonia.Fonts.Inter und Avalonia.HarfBuzz jeweils exakt in Version 12.2.2. Das Casebook verwendet 12.2.1; für diesen Stand gibt es eigene ProTest-Pakete 12.2.1. ProTest ersetzt die offiziellen Headless-Pakete im jeweiligen Testprojekt, statt neben ihnen eingebunden zu werden. MIT laut Quellcode und Paketmetadaten. Nicht installiert, nicht ausgeliefert und nicht im Casebook oder in einem nativen Fenster getestet.

[Headless](https://www.nuget.org/packages/ProTest.Avalonia.Headless/12.2.2) · [xUnit 3](https://www.nuget.org/packages/ProTest.Avalonia.Headless.XUnit.v3/12.2.2) · [xUnit 4](https://www.nuget.org/packages/ProTest.Avalonia.Headless.XUnit.v4/12.2.2) · [Release 12.2.2](https://github.com/wieslawsoltes/ProTest/releases/tag/v12.2.2) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/ProTest/blob/b37f6f783538b46e8180e50c6d5618e98cad7a8c/licence.md)

## Avalonia.HtmlRenderer

**NuGet-Paket · begrenztes HTML-Rendering**

Zeigt unterstützte HTML- und CSS-Inhalte ohne Browser-Engine an. Das ist kein Ersatz für einen modernen WebView. Der Upstream-Release 12.1.0 dokumentiert unter anderem eine Korrektur beim CSS-Parsing unter thailändischen Regionseinstellungen. Das Hauptprojekt steht unter MIT; das Paket enthält außerdem bearbeiteten HTML-Renderer-Code unter BSD-3-Clause. Nur verlinkt, nicht im Casebook ausgeliefert.

[Upstream-Release 12.1.0](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/releases/tag/12.1.0) · [NuGet-Paket 12.0.0](https://www.nuget.org/packages/Avalonia.HtmlRenderer/12.0.0) · [Lizenzhinweise](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/blob/f8f24758d480566859466f8fa4cf9dffe425c11d/THIRD-PARTY-NOTICES.txt)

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

## DialogHost.Avalonia

**NuGet-Paket · nur verlinkt**

Dialoge im Fenster als Overlay. Kein natives Dialogfenster; für den ViewModel-Aufruf und die Darstellung getrennte Zuständigkeiten vorsehen.

[NuGet-Paket](https://www.nuget.org/packages/DialogHost.Avalonia/0.12.4) · [Geprüfter Quellstand](https://github.com/AvaloniaUtils/DialogHost.Avalonia/tree/73462c71dc1072857955987ee10d6a7f7badfa0a)

## AsyncImageLoader.Avalonia

**NuGet-Paket · nur verlinkt**

Lädt Bitmaps asynchron für das Image-Control. Netzwerk, Cache und Abbruch für die gewählte Quelle separat prüfen.

[NuGet-Paket](https://www.nuget.org/packages/AsyncImageLoader.Avalonia/4.0.0) · [Geprüfter Quellstand](https://github.com/AvaloniaUtils/AsyncImageLoader.Avalonia/tree/9e062ffccf294426b71566ae742e9b930e998ceb)

## ShowMeTheXaml.Avalonia

**NuGet-Paket · nur verlinkt**

Zeigt XAML zu Controls und Styles mithilfe eines Generators an. Apache-2.0, nur als Vergleich verlinkt; kein Ersatz für die Casebook-Snippets.

[NuGet-Paket](https://www.nuget.org/packages/ShowMeTheXaml.Avalonia/1.5.3) · [Geprüfter Quellstand](https://github.com/AvaloniaUtils/ShowMeTheXaml.Avalonia/tree/f6dd7ac242aac688ea16679e93958f0c4ba11dc9)

## Material.Avalonia

**NuGet-Paket · nur verlinkt**

Material Design als Theme mit zusätzlichen Controls und Demos. Die geprüften Pakete **3.22.1** und **2.23.0** zielen beide auf .NET 8 und verlangen mindestens Avalonia 12.2.0. Das GitHub-Release 2.23.0 erschien nach 3.22.1 und nennt geänderte `ToggleSwitch`-Farben. Die niedrigere Hauptversion ist hier kein Hinweis auf Avalonia 11. Die Paketwahl und das Aussehen in der eigenen App separat prüfen; im Casebook wurde kein Paket installiert.

[NuGet 3.22.1](https://www.nuget.org/packages/Material.Avalonia/3.22.1) · [NuGet 2.23.0](https://www.nuget.org/packages/Material.Avalonia/2.23.0) · [Vergleich der beiden Quellstände](https://github.com/AvaloniaCommunity/Material.Avalonia/compare/97dd8bb8834bd9976bd0e49568a9cb45f4d1a3df...5329ff8165b32c59d81fa1b5f0b4c00779b42b63)

## MessageBox.Avalonia

**NuGet-Paket · nur verlinkt**

Vorgefertigte Meldungsdialoge; der Quellprojektname lautet MsBox.Avalonia. Das Paket nutzt DialogHost; es ist nicht dasselbe Paket.

[NuGet-Paket](https://www.nuget.org/packages/MessageBox.Avalonia/12.1.0) · [Geprüfter Quellstand](https://github.com/AvaloniaCommunity/MessageBox.Avalonia/tree/12d48214a63f5ddc9446ccb36d7c197c341f0b05)

## Avalonia.Markup.Declarative

**NuGet-Paket · nur verlinkt**

Deklarativer Aufbau einer Oberfläche in C# statt XAML. Die Bibliothek ist von den Generatoren und Projektvorlagen des Repos zu unterscheiden.

[NuGet-Paket](https://www.nuget.org/packages/Avalonia.Markup.Declarative/12.2.0) · [Geprüfter Quellstand](https://github.com/AvaloniaCommunity/Avalonia.Markup.Declarative/tree/cbcf70e37f231ceace71e715f983516d376f1bc0)

## Notification.Avalonia

**NuGet-Paket · nur verlinkt**

Benachrichtigungen in der App. Dieser Paketstand verweist auf AvaloniaCommunity, nicht auf das gleichnamige historische AvaloniaUtils-Projekt.

[NuGet-Paket](https://www.nuget.org/packages/Notification.Avalonia/2.2.0) · [Geprüfter Quellstand](https://github.com/AvaloniaCommunity/Notification.Avalonia/tree/57e09730a315f1fa5b3c2a9cbdd6e82bb1ade6b3)

## HanumanInstitute.MvvmDialogs.Avalonia

**NuGet-Paket · nur verlinkt**

Avalonia-Adapter für Dialoganfragen aus ViewModels. Im stabilen Paket 2.4.0 ruft das aufrufende ViewModel den Dialogdienst mit seinem eigenen ViewModel als Besitzer und dem ViewModel des Dialogs auf. `ShowDialogAsync` wartet auf das Ergebnis des modalen Dialogs. Das Paket unterstützt .NET 8 und .NET 10; die im Projekt später vorgestellte Navigation mit `ShowAsync` gehört zur Vorabversion 3 und ist kein Beispiel für diesen Paketstand. Nicht installiert und nicht mit der Casebook-Version getestet.

[NuGet-Paket 2.4.0](https://www.nuget.org/packages/HanumanInstitute.MvvmDialogs.Avalonia/2.4.0) · [Projektdatei am Stable-Stand](https://github.com/mysteryx93/HanumanInstitute.MvvmDialogs/blob/f1fc2657534f8e171e7ef1b08876c0b5e4897cad/src/MvvmDialogs.Avalonia/MvvmDialogs.Avalonia.csproj) · [Vertrag von ShowDialogAsync](https://github.com/mysteryx93/HanumanInstitute.MvvmDialogs/blob/f1fc2657534f8e171e7ef1b08876c0b5e4897cad/src/MvvmDialogs/IDialogService.cs) · [Hinweise zur Vorabversion 3](https://github.com/mysteryx93/HanumanInstitute.MvvmDialogs/releases/tag/v3.0-preview2)

## MediaPlayer.Avalonia

**NuGet-Paket · nur verlinkt**

Generische Player-Oberfläche. Das [MPV-Modul](https://www.nuget.org/packages/MediaPlayer.Avalonia.Mpv/2.1.2) ist separat; seine Existenz belegt keine Laufzeitkompatibilität.

[NuGet-Paket](https://www.nuget.org/packages/MediaPlayer.Avalonia/2.1.2) · [Geprüfter Quellstand](https://github.com/mysteryx93/MediaPlayerUI.NET/tree/818e71f1006ddc1ee55ed7a2d698cb78a011563f)

## HanumanInstitute.LibMpv.Avalonia

**NuGet-Paket · nur verlinkt**

Avalonia-Integration für libmpv. Die Paket-ID ist nicht der Repositoryname; native Bibliotheken und Plattformanforderungen separat prüfen.

[NuGet-Paket](https://www.nuget.org/packages/HanumanInstitute.LibMpv.Avalonia/0.10.1) · [Geprüfter Quellstand](https://github.com/mysteryx93/LibMpv-OpenGL/tree/61fd1120e5e5d9791bd637edb4374dcc3f6a3cbe)

## NP.Ava.UniDock

**NuGet-Paket · nur verlinkt**

Docking für Werkzeugfenster. Laut NuGet zielt dieses Paket auf .NET 10; die ältere Bezeichnung des Repos ist kein Kompatibilitätsnachweis.

[NuGet-Paket](https://www.nuget.org/packages/NP.Ava.UniDock/1.0.20) · [Geprüfter Quellstand](https://github.com/npolyak/NP.Ava.UniDock/tree/8833f66696f34615289d5d88c7bc4f14c9dbb7af)

## NP.Ava.Visuals.DG

**NuGet-Paket · nur verlinkt**

DataGrid-Helfer für Filterung und Spaltensichtbarkeit. Das veröffentlichte Paket 1.0.2 nennt für .NET 9 Avalonia.Controls.DataGrid ab 11.3.7 als Abhängigkeit. Der geprüfte, spätere Quellstand referenziert dagegen 12.0.0. Daraus folgt kein Laufzeitnachweis für das veröffentlichte Paket mit Avalonia 12.

[NuGet-Paket](https://www.nuget.org/packages/NP.Ava.Visuals.DG/1.0.2) · [Geprüfter Quellstand](https://github.com/npolyak/NP.Ava.Visuals.DataGrid/tree/2c8d57a237dff2b6cc31064aba1bcc482d3d3598)

## Prism.Avalonia

**NuGet-Paket · nur verlinkt**

MVVM- und Navigationsintegration. Nur als Verweis: Der Wrapper allein belegt nicht die Lizenz der Abhängigkeit [Prism.Core 9](https://github.com/PrismLibrary/Prism#readme).

[NuGet-Paket](https://www.nuget.org/packages/Prism.Avalonia/9.0.537.11321) · [Geprüfter Quellstand](https://github.com/AvaloniaCommunity/Prism.Avalonia/tree/39e3c5482014f1d4b9a3f88f7a7c6fc2dc6f99e8)

## Dock.Avalonia

**NuGet-Paket · nur verlinkt**

Docking für Dokumente und Werkzeugfenster. Das Projekt zeigt, wie Tabs in einem Layout angeordnet oder in eigene Fenster verschoben werden. NuGet führt für die verlinkte Version MIT an; die Abhängigkeiten wurden nicht für eine Auslieferung geprüft.

[NuGet-Paket 12.2.0](https://www.nuget.org/packages/Dock.Avalonia/12.2.0) · [Geprüfter Quellstand vom 23.11.2026](https://github.com/wieslawsoltes/Dock/tree/903b4b2d37a249f90846c694d72303c1217f130d)

## ThemeManager

**NuGet-Paket · Theme-Wechsel**

Wiesław Šoltés' Paket kann mitgelieferte helle und dunkle Themes oder eigene XAML-Theme-Dateien laden. Das Paket heißt bei NuGet `ThemeManager`, das Repository `Avalonia.ThemeManager`. Version 11.3.0 deklariert MIT und nennt Avalonia, Fluent und Simple jeweils ab 11.3.0. Das ist keine bestätigte Kompatibilität mit Avalonia 12.2.1. Nur verlinkt; kein Paket oder Theme übernommen.

[ThemeManager 11.3.0 bei NuGet](https://www.nuget.org/packages/ThemeManager/11.3.0) · [Anleitung am Paket-Commit](https://github.com/wieslawsoltes/Avalonia.ThemeManager/blob/394000839c0c206de22cbc3c153e8a687c17f71e/README.md)

## Classic.Avalonia.Theme

**NuGet-Paket · Windows-9x-Stil**

Ein alternatives Theme für Avalonia. `ClassicTheme` wird in `Application.Styles` eingetragen; der Quellstand dokumentiert zusätzliche Pakete etwa für DataGrid und ColorPicker. Die geprüfte stabile Version 11.3.0.3 deklariert MIT und nennt Avalonia ab 11.3.0 sowie `Classic.CommonControls.Avalonia` ab 11.3.0.3. Das ist keine bestätigte Kompatibilität mit Avalonia 12.2.1. Verlinkt ist das Originalprojekt, nicht der gleichnamige Fork. Kein Paket und keine Assets übernommen.

[Classic.Avalonia.Theme 11.3.0.3 bei NuGet](https://www.nuget.org/packages/Classic.Avalonia.Theme/11.3.0.3) · [Anleitung am Paket-Commit](https://github.com/BAndysc/Classic.Avalonia/blob/43142b75592728bd75e4ad74053f5711d9fbffa0/README.md)

## ThemeEditor.Controls.ColorPicker

**NuGet-Paket · nur verlinkt**

Eigenständiges Farbauswahl-Control für Avalonia. Nicht mit dem Avalonia-eigenen ColorPicker verwechseln: Das Paket hat einen eigenen XAML-Namensraum und eigene Styles. NuGet weist MIT und Avalonia ab 12.0.0 aus; das ist kein Laufzeittest.

[NuGet-Paket 12.0.0](https://www.nuget.org/packages/ThemeEditor.Controls.ColorPicker/12.0.0) · [Geprüfter Quellstand vom 10.04.2026](https://github.com/wieslawsoltes/ColorPicker/tree/04d9baf87b0b6fb81ecc04c1ae016b497bcd8631)

## ProDataGrid

**NuGet-Paket · nur verlinkt**

Eigenständiges Tabellen-Control für Avalonia. Das archivierte DataBox-Projekt verweist auf ProDataGrid als Nachfolger. Trotz der Theme-Ressourcen unter `avares://Avalonia.Controls.DataGrid/` heißt das NuGet-Paket `ProDataGrid`; es ist nicht das offizielle `Avalonia.Controls.DataGrid` und gehört nicht zum Kerninventar. Die beiden Lizenzdateien im geprüften Quellstand verwenden MIT. Abhängigkeiten und Laufzeitkompatibilität mit Avalonia 12.2.1 sind nicht geprüft.

[NuGet 12.2.0.1](https://www.nuget.org/packages/ProDataGrid/12.2.0.1) · [Geprüfte Projektdatei](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/src/Avalonia.Controls.DataGrid/Avalonia.Controls.DataGrid.csproj) · [Lizenz](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/licence.md) · [Avalonia-Lizenz](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/licence-avalonia.md) · [Historischer DataBox-Verweis](https://github.com/wieslawsoltes/DataBox/blob/59863a21fbe7b8ef4663d287693558f912543f79/README.md)

**Verwandtes Paket: ProCharts.Avalonia.** `ProChartView` bindet Diagramme aus ProCharts in Avalonia ein. Es ist ein separates NuGet-Paket aus demselben Repository, kein Bestandteil des Tabellen-Controls. Version 12.2.0.1 enthält Builds für .NET 8 und .NET 10, nennt Avalonia und Avalonia.Skia jeweils ab 12.2.0 und deklariert MIT. Die Paketmetadaten wurden geprüft. Nicht installiert; Laufzeit und transitive Lizenzen wurden nicht geprüft.

[ProCharts.Avalonia bei NuGet](https://www.nuget.org/packages/ProCharts.Avalonia/12.2.0.1) · [ProChartView im Quellcode](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/src/ProCharts.Avalonia/ProChartView.cs)

## NP.Ava.Gidon

**NuGet-Paket · historischer Framework-Verweis**

Gidon verbindet die Struktur einer modularen Avalonia-Anwendung mit Docking. Das Paket `NP.Ava.Gidon` 0.99.2 zielt auf .NET 8 und nennt `NP.Ava.UniDock` als Abhängigkeit. Das ältere `NP.Avalonia.Gidon` 0.99.16 ist eine andere Paket-ID und nennt entsprechend `NP.Avalonia.UniDock`. Der Eintrag dokumentiert beide Namen, ohne Kompatibilität mit Avalonia 12.2.1 oder den Austausch der Pakete zu behaupten. NuGet weist MIT für das Paket aus; transitive Lizenzen und Laufzeit wurden nicht geprüft. Das Casebook liefert das Paket nicht aus.

[NP.Ava.Gidon 0.99.2](https://www.nuget.org/packages/NP.Ava.Gidon/) · [Ältere Paket-ID](https://www.nuget.org/packages/NP.Avalonia.Gidon/0.99.16)

## Xaml.Behaviors.Avalonia

**NuGet-Metapaket · 12.2.0**

Verknüpft Avalonia-Ereignisse mit wiederverwendbaren Aktionen in XAML, etwa wenn eine Aktion ohne eigenen Click-Handler ausgelöst werden soll. Das Metapaket liefert keine eigene Framework-Assembly. NuGet nennt für .NET 8 und .NET 10 Avalonia ab 12.2.0 sowie separate Module für Aktionen, Ereignisse und weitere Interaktionen. Im Projekt ist der Source Generator als Analyzer eingebunden, nicht als Laufzeit-Assembly; das Generatorprojekt kennzeichnet sich als Entwicklungsabhängigkeit. Das separate Scripting-Paket steht nicht in dieser direkten Abhängigkeitsliste und ist nicht Teil dieses Eintrags. Der geprüfte Quellstand verwendet MIT. Transitive Lizenzen und Laufzeitkompatibilität mit Avalonia 12.2.1 sind nicht geprüft; das Casebook liefert das Paket nicht aus.

[NuGet 12.2.0](https://www.nuget.org/packages/Xaml.Behaviors.Avalonia/12.2.0) · [Geprüfte Projektdatei](https://github.com/wieslawsoltes/Xaml.Behaviors/blob/a33fc48a28e8752b0903f784eb0d718eb63577e6/src/Xaml.Behaviors.Avalonia/Xaml.Behaviors.Avalonia.csproj) · [Lizenz](https://github.com/wieslawsoltes/Xaml.Behaviors/blob/a33fc48a28e8752b0903f784eb0d718eb63577e6/LICENSE.TXT)

## Material.Icons.Avalonia

**NuGet-Paket · nur verlinkt**

Icon-Steuerelemente für Avalonia. Der frühere Fork bei AvaloniaUtils ist archiviert und verweist zurück auf das eigenständige Projekt. Das verlinkte NuGet nennt .NET 8; das ist kein Nachweis für Avalonia 12.2.1. Die Rechte der tatsächlichen Icon-Assets sind vor einer Übernahme separat zu prüfen.

[NuGet 3.0.2](https://www.nuget.org/packages/Material.Icons.Avalonia/3.0.2) · [Geprüfte Quelle](https://github.com/SKProCH/Material.Icons)

## HyperText.Avalonia

**NuGet-Paket · nur verlinkt**

Bibliothek zur Darstellung von Text mit Links. Das verlinkte .NET-Standard-2.0-Paket nennt Avalonia und Avalonia.Desktop ab 11.0.5. Historischer Verweis, kein Test mit Avalonia 12.2.1.

[NuGet 2.0.0](https://www.nuget.org/packages/HyperText.Avalonia/2.0.0) · [Geprüfte Quelle](https://github.com/AvaloniaUtils/HyperText.Avalonia/blob/6de318a65a2192978d2b23358ad93f8b146bea6c/HyperText.Avalonia/HyperText.Avalonia.csproj)

## Paginator.Avalonia

**NuGet-Paket · nur verlinkt**

Control zum Blättern zwischen Seiten. Das verlinkte .NET-Standard-2.0-Paket nennt Avalonia und Avalonia.ReactiveUI ab 0.10.0. Dieser frühe Stand ist keine Empfehlung für aktuelle Projekte.

[NuGet 1.0.0](https://www.nuget.org/packages/Paginator.Avalonia/1.0.0) · [Geprüfte Quelle](https://github.com/AvaloniaUtils/Paginator.Avalonia/blob/a14593388e8d77f8508777e9cfb6a79021fc5ec1/src/Paginator.Avalonia/Paginator.Avalonia.csproj)

## SynthMultiViewer

**Eigenständige Software · nur verlinkt**

Ein Editor und Viewer für VapourSynth- und AviSynth-Skripte. Der veröffentlichte Stand 1.5 verwendet .NET 10 und Avalonia 12.1.6. Das Release listet Windows-, macOS- und Linux-Pakete. ScriptAssist ist im selben Repository als Editorhilfe zu finden; das macht die Desktop-Anwendung nicht zu einem allgemeinen ScriptAssist-NuGet. Keine Installation oder Laufzeitprüfung und keine Übernahme von mitgelieferten Assets oder nativen Abhängigkeiten.

[Release 1.5](https://github.com/mysteryx93/SynthMultiViewer/releases/tag/v1.5) · [Geprüfter Quellstand](https://github.com/mysteryx93/SynthMultiViewer/tree/e43db26055f4307a09df032a5d51a5ba9cb7b4bb)

## Core2D

**Eigenständige Software · nur verlinkt**

Ein in C# entwickelter Diagrammeditor für datenbezogene Vektorgrafiken. Der geprüfte Quellstand verwendet Avalonia 11.3.12. Das veröffentlichte GitHub-Release 11.0.0-rc1.1 von 2023 belegt keine Binärdateien des neueren Quellstands. Stamm-Lizenz MIT; gebündelte Abhängigkeiten und Desktop-Lauffähigkeit nicht geprüft.

[Geprüfter Quellstand](https://github.com/wieslawsoltes/Core2D/tree/76f36a7c3522a781c24ce76ca71124bfc9d27f21) · [Avalonia](https://github.com/wieslawsoltes/Core2D/blob/76f36a7c3522a781c24ce76ca71124bfc9d27f21/Directory.Packages.props) · [Release 11.0.0-rc1.1](https://github.com/wieslawsoltes/Core2D/releases/tag/11.0.0-rc1.1)

## GroupBox.Avalonia

**NuGet-Paket · beschrifteter Rahmen für Formularfelder**

Fasst zusammengehörige Felder unter einer Überschrift zusammen, etwa die Angaben zu einer Lieferadresse. Der geprüfte Paketstand 12.0.0 verwendet .NET 8 und Avalonia 12.0.0. Die Quelllizenz ist MIT. Nur verlinkt; Laufzeit mit der Casebook-Version und transitive Abhängigkeiten wurden nicht geprüft.

[NuGet-Paket 12.0.0](https://www.nuget.org/packages/GroupBox.Avalonia/12.0.0) · [Geprüftes ControlTheme](https://github.com/wieslawsoltes/GroupBox.Avalonia/blob/9ba00e897ed87d956b794845fe175916e6f24ba7/GroupBox.Avalonia/GroupBox.axaml) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/GroupBox.Avalonia/blob/9ba00e897ed87d956b794845fe175916e6f24ba7/LICENSE)

## ConnectedAnimation.Avalonia

**Historisches NuGet-Paket · nur verlinkt**

Animiert den Übergang zwischen einem Element der alten und einem Element der neuen Ansicht. Das archivierte Beispiel weist darauf hin, dass ein zu früher Start während des Seitenwechsels das Ziel verschieben kann. Das stabile NuGet-Paket 1.0.0 nennt Avalonia 0.10.18 als Mindestversion; der geprüfte Quellstand verwendet Avalonia 11.0.0-preview4. Beides belegt keine Kompatibilität mit Avalonia 12. Kein Paket installiert, kein Code oder Asset übernommen.

[Stabiles NuGet-Paket 1.0.0](https://www.nuget.org/packages/ConnectedAnimation.Avalonia/1.0.0) · [Vorabversion 1.1.0-preview2](https://www.nuget.org/packages/ConnectedAnimation.Avalonia/1.1.0-preview2) · [Geprüfter Beispielcode](https://github.com/yuto-trd/ConnectedAnimation.Avalonia/blob/355a91b880610388e3ae6b818b145c9a9d3de0e5/SampleApp/MainWindow.axaml.cs) · [MIT-Quelllizenz](https://github.com/yuto-trd/ConnectedAnimation.Avalonia/blob/355a91b880610388e3ae6b818b145c9a9d3de0e5/LICENSE.txt)

## Svg.Skia (Avalonia)

**Zwei NuGet-Pakete · nur verlinkt**

Für SVG-Symbole oder Illustrationen in einer Avalonia-Ansicht bietet das Projekt zwei Varianten. `Svg.Controls.Avalonia` verwendet den eigenen SVG-Szenengraphen; `Svg.Controls.Skia.Avalonia` nutzt den Skia-Renderer aus `Svg.Skia` und deklariert zusätzlich native SkiaSharp-Assets für Linux. Der geprüfte Quellstand verwendet Avalonia 12.2.0, beide Pakete zielen auf .NET 8 und .NET 10. Das Casebook verwendet Avalonia 12.2.1; diese Kombination ist nicht getestet. MIT-Quelllizenz; kein Paket, Code oder Asset übernommen und keine Lieferabhängigkeiten vollständig geprüft.

[Svg.Controls.Avalonia 12.2.0.1](https://www.nuget.org/packages/Svg.Controls.Avalonia/12.2.0.1) · [Svg.Controls.Skia.Avalonia 12.2.0.1](https://www.nuget.org/packages/Svg.Controls.Skia.Avalonia/12.2.0.1) · [Quellstand und Nutzung](https://github.com/wieslawsoltes/Svg.Skia/blob/fae8a41cef7c5170eba753535b17672ade7d7f63/README.md) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/Svg.Skia/blob/fae8a41cef7c5170eba753535b17672ade7d7f63/LICENSE.TXT)

## Numerge.MSBuild

**Historisches Build-Werkzeug · NuGet-Paket abgekündigt**

Das Paket fügt einen MSBuild-Schritt hinzu, der mehrere bereits erzeugte NuGet-Pakete zusammenführt. Es ist kein Avalonia-Control und keine Laufzeitbibliothek für die Oberfläche. Der Paketstand 0.1.10 vom 7. September 2024 zielt auf .NET Standard 2.0. NuGet kennzeichnet ihn als nicht mehr gewartet. Der Eintrag dokumentiert ein früheres Werkzeug aus dem Avalonia-Umfeld; das Casebook installiert oder verwendet es nicht.

[NuGet-Paket 0.1.10](https://www.nuget.org/packages/Numerge.MSBuild/0.1.10) · [Geprüfte Paketdefinition](https://github.com/AvaloniaUtils/Numerge/blob/b5685a6ad711cdb37ed1ef11127d983be24aaca3/Numerge.MSBuild/Numerge.MSBuild.csproj) · [MIT-Quelllizenz](https://github.com/AvaloniaUtils/Numerge/blob/b5685a6ad711cdb37ed1ef11127d983be24aaca3/license.md)

## ScottPlot.Avalonia

**NuGet-Paket · interaktive Diagramme**

Das Control `AvaPlot` zeigt Messreihen und andere numerische Daten, etwa als Kurve, Streudiagramm oder Heatmap. Die im [Paket-README verlinkte Kurzanleitung](https://github.com/ScottPlot/ScottPlot/blob/bc63e28105ea69f08ded3c890aa236a9e73daf65/src/ScottPlot5/ScottPlot5%20Controls/ScottPlot.Avalonia/nuget-readme.md#avalonia-quickstart) zeigt, wo `AvaPlot` im XAML steht und wie C# die Daten an das Diagramm übergibt. Es ist die Avalonia-Anbindung von ScottPlot, keine eigene Bibliothek aus dem gesichteten Fork.

Version 5.1.59 liefert Builds für .NET 8 und .NET 10. Das NuGet-Paket nennt Avalonia und Avalonia.Skia jeweils ab 12.0.0. Für Linux und macOS verweist die Projektanleitung auf zusätzliche Einrichtungsschritte. Die Paketangaben belegen weder ein lauffähiges Setup auf jedem Betriebssystem noch die Kompatibilität mit der genauen Casebook-Version. Quelllizenz: MIT. Nur verlinkt; kein Paket installiert, keine Lieferabhängigkeiten oder Laufzeit geprüft.

[NuGet-Paket 5.1.59](https://www.nuget.org/packages/ScottPlot.Avalonia/5.1.59) · [Geprüfte Projektdatei](https://github.com/ScottPlot/ScottPlot/blob/bc63e28105ea69f08ded3c890aa236a9e73daf65/src/ScottPlot5/ScottPlot5%20Controls/ScottPlot.Avalonia/ScottPlot.Avalonia.csproj) · [MIT-Quelllizenz](https://github.com/ScottPlot/ScottPlot/blob/bc63e28105ea69f08ded3c890aa236a9e73daf65/LICENSE)

## RoslynPad

**Desktop-Anwendung · C#-Editor mit Avalonia**

RoslynPad ist ein eigenständiger C#-Editor. Er bietet unter anderem Codevervollständigung, Signaturhilfe und Diagnosen. Für Avalonia-Entwickler ist er ein Beispiel dafür, wie eine Desktop-App den Editor Morgania mit den C#-Sprachdiensten von Roslyn verbindet. Wer stattdessen einen Editor in die eigene App einbinden will, findet in der Paketübersicht die getrennten Morgania-Bibliotheken. Die RoslynPad-App selbst ist kein Avalonia-Control.

Release 22.1 bietet Downloads für Windows, macOS und Linux, jeweils für x64 und Arm64. Zum Kompilieren eigener Programme benötigt RoslynPad laut Projekt ein unterstütztes .NET SDK. MIT-Quelllizenz; nur verlinkt. Installation, Laufzeit und Lieferabhängigkeiten wurden nicht geprüft.

[Release 22.1](https://github.com/roslynpad/roslynpad/releases/tag/22.1) · [Paketübersicht am geprüften Quellstand](https://github.com/roslynpad/roslynpad/blob/b62fdd819d6d1dd647b9999b6f34b47e1205c2d8/docs/packages/README.md) · [Geprüfte Projektdatei](https://github.com/roslynpad/roslynpad/blob/b62fdd819d6d1dd647b9999b6f34b47e1205c2d8/src/RoslynPad/RoslynPad.csproj) · [MIT-Quelllizenz](https://github.com/roslynpad/roslynpad/blob/b62fdd819d6d1dd647b9999b6f34b47e1205c2d8/LICENSE)

## AvaloniaUIRibbon

**Historisches NuGet-Paket · Menüband für Avalonia 0.10**

Das Beispiel gruppiert Befehle in Registerkarten und Gruppen. Im Fenster-XAML stehen die Tastenkürzel am jeweiligen Befehl; in der App werden Styles und Sprachressourcen getrennt eingebunden. Das ist eine Quelle für den Aufbau eines Menübands, kein aktuelles Avalonia-Control für neue Projekte.

Die Vorabversion 1.1.0-beta wurde im März 2021 veröffentlicht. Das Paket zielt auf .NET Standard 2.0 und nennt Avalonia, Avalonia.Desktop und Avalonia.ReactiveUI ab 0.10.0. Der geprüfte Quellstand referenziert jeweils 0.10.0. Die Mindestversion ist kein Beleg dafür, dass das Paket mit Avalonia 12 läuft. MIT-Quelllizenz; nur verlinkt, kein Paket installiert und keine Laufzeit oder Lieferabhängigkeiten geprüft.

[NuGet-Paket 1.1.0-beta](https://www.nuget.org/packages/AvaloniaUIRibbon/1.1.0-beta) · [Fensterbeispiel](https://github.com/Splitwirez/ribbon-for-avalonia/blob/23df92b21b30947983721151c40022649eac228f/AvaloniaUI.Ribbon.Sample/Views/MainWindow.xaml) · [Paketdefinition](https://github.com/Splitwirez/ribbon-for-avalonia/blob/23df92b21b30947983721151c40022649eac228f/AvaloniaUI.Ribbon/AvaloniaUI.Ribbon.csproj) · [MIT-Quelllizenz](https://github.com/Splitwirez/ribbon-for-avalonia/blob/23df92b21b30947983721151c40022649eac228f/LICENSE)

## StaticViewLocator

**NuGet-Paket 0.8.0 · C# Source Generator für Avalonia**

Der Generator ordnet ViewModels beim Kompilieren ihren Views zu. Das Beispiel bindet den Locator als Avalonia DataTemplate ein. So wird die passende View aus dem ViewModel erzeugt, ohne ihren Typ zur Laufzeit über einen Namensstring zu suchen. Abweichende Namen lassen sich explizit zuordnen.

Der Generator wird als Analyzer ausgeliefert; das geprüfte Beispiel verwendet .NET 10 und Avalonia 12.1.5. Das Casebook nutzt 12.2.1. Diese Kombination wurde nicht ausgeführt. MIT-Quelllizenz; nur verlinkt, kein Paket oder Beispielcode übernommen.

[NuGet-Paket 0.8.0](https://www.nuget.org/packages/StaticViewLocator/0.8.0) · [ViewLocator im Beispiel](https://github.com/wieslawsoltes/StaticViewLocator/blob/9c51e21abe94d0ccccd1210cc15172650ff2e787/StaticViewLocatorDemo/ViewLocator.cs) · [Gepinnte Paketversionen](https://github.com/wieslawsoltes/StaticViewLocator/blob/9c51e21abe94d0ccccd1210cc15172650ff2e787/Directory.Packages.props) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/StaticViewLocator/blob/9c51e21abe94d0ccccd1210cc15172650ff2e787/LICENSE.TXT)

## PanAndZoom

**NuGet-Paket · Inhalte verschieben und vergrößern**

`ZoomBorder` umschließt den Inhalt im XAML und macht ihn verschieb- und zoombar, etwa für einen Plan oder eine größere Zeichnung. Das verlinkte Beispiel trennt die Koordinaten im Originalinhalt von den Koordinaten im Control. Das ist hilfreich, wenn ein Klick auch nach dem Zoomen noch dem richtigen Punkt im Plan zugeordnet werden soll.

NuGet 12.2.0 enthält Builds für .NET 8 und .NET 10 und nennt Avalonia ab 12.2.0. Der geprüfte Quellstand verwendet Avalonia 12.2.0; das Zusammenspiel mit der Casebook-Version 12.2.1 wurde nicht getestet. MIT-Quelllizenz; nur verlinkt, kein Paket installiert und keine Lieferabhängigkeiten geprüft.

[NuGet-Paket 12.2.0](https://www.nuget.org/packages/PanAndZoom/12.2.0) · [Beispiel zur Koordinatenumrechnung](https://github.com/wieslawsoltes/PanAndZoom/blob/d96c57c4d87d89e5534a6c89acf2ae3abf846e27/samples/AvaloniaDemo.Base/Views/CoordinateConversionView.axaml) · [Geprüfte Paketversionen](https://github.com/wieslawsoltes/PanAndZoom/blob/d96c57c4d87d89e5534a6c89acf2ae3abf846e27/Directory.Packages.props) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/PanAndZoom/blob/d96c57c4d87d89e5534a6c89acf2ae3abf846e27/LICENSE.TXT)

## RibbonControl

**NuGet-Pakete · Menüband für Avalonia-Desktopanwendungen**

Ein Ribbon bündelt Befehle in Registerkarten und Gruppen, statt alle Aktionen in einer langen Symbolleiste unterzubringen. Das Hybrid-Beispiel zeigt, wie feste Registerkarten aus XAML und dynamische Registerkarten aus einem ViewModel in einem Ribbon zusammenkommen. Das ist zum Beispiel für einen Editor nützlich, der Grundfunktionen immer zeigt und weitere Befehle passend zur aktuellen Auswahl ergänzt.

`RibbonControl.Core` 12.0.0 enthält Builds für .NET 8 und .NET 10 und benötigt laut NuGet Avalonia ab 12.0.0. `RibbonControl.Persistence.Json` ist ein getrenntes, optionales Paket zum Speichern des Ribbon-Zustands. Der Eintrag ist nicht das historische [AvaloniaUIRibbon](#avaloniauiribbon). MIT-Quelllizenz; nur verlinkt, kein Paket installiert, keine Lieferabhängigkeiten geprüft und kein Laufzeittest mit Avalonia 12.2.1.

[Core-Paket 12.0.0](https://www.nuget.org/packages/RibbonControl.Core/12.0.0) · [Optionale JSON-Speicherung](https://www.nuget.org/packages/RibbonControl.Persistence.Json/12.0.0) · [Hybrid-Beispiel in XAML](https://github.com/wieslawsoltes/RibbonControl/blob/d7f9835c303025e59bade33a574a033aadd57a32/src/RibbonControl.Samples.Hybrid/MainWindow.axaml) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/RibbonControl/blob/d7f9835c303025e59bade33a574a033aadd57a32/LICENSE)

## ProMarkdown

**NuGet-Paket · Markdown in einer Avalonia-Oberfläche darstellen**

`MarkdownTextBlock` zeigt formatiertes Markdown direkt in einer Avalonia-Ansicht. Das verlinkte Beispiel stellt links einen eigenständigen Editor mit AvaloniaEdit und TextMate bereit und zeigt rechts die gerenderte Vorschau mit ProMarkdown. So sieht man, welches Control den Rohtext bearbeitet und welches die formatierte Ansicht liefert. AvaloniaEdit und TextMate gehören zur Beispielanwendung; das Core-Paket listet sie nicht als direkte Abhängigkeiten.

Die geprüfte NuGet-Version 0.3.3 enthält Builds für .NET 10 und .NET 11 und nennt Avalonia ab 12.2.2 sowie Markdig ab 1.6.0. Das Casebook verwendet Avalonia 12.2.1; die Mindestanforderung des Pakets liegt darüber. MIT-Quelllizenz; nur verlinkt, kein Paket installiert, keine Lieferabhängigkeiten geprüft und kein Laufzeittest.

[NuGet-Paket 0.3.3](https://www.nuget.org/packages/ProMarkdown/0.3.3) · [Editor und Vorschau im XAML-Beispiel](https://github.com/wieslawsoltes/ProMarkdown/blob/5ca5dfba8ccdc84b174b938299c55b17ce857081/src/ProMarkdown.Sample/Views/MainWindow.axaml#L40-L101) · [Core-Projektdatei](https://github.com/wieslawsoltes/ProMarkdown/blob/5ca5dfba8ccdc84b174b938299c55b17ce857081/src/ProMarkdown/ProMarkdown.csproj) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/ProMarkdown/blob/5ca5dfba8ccdc84b174b938299c55b17ce857081/LICENSE)

## XamlPlayground

**NuGet-Paket · XAML-Editor und Vorschau für Avalonia**

Der Editor trennt zwei Aufgaben: Im Run Mode probierst du das Verhalten der Oberfläche mit Maus und Tastatur aus. Im Design Mode wählst du stattdessen Elemente auf der Vorschaufläche aus und verschiebst sie. Das ist nützlich, wenn du ein Layout bearbeitest, ohne beim Auswählen eines Buttons versehentlich dessen Aktion auszulösen. Im verlinkten XAML sitzt der Schalter dafür in der Vorschau-Werkzeugleiste.

NuGet 0.1.0 (21.06.2026) enthält einen Build für .NET 10 und nennt Avalonia ab 12.0.4. Dock.Avalonia, ProDataGrid und Octokit gehören zu den deklarierten Abhängigkeiten; der Editor ist kein Standard-Control von Avalonia. MIT-Quelllizenz; nur verlinkt, kein Paket installiert, keine Lieferabhängigkeiten geprüft und kein Laufzeittest.

[NuGet-Paket 0.1.0](https://www.nuget.org/packages/XamlPlayground/0.1.0) · [Release 0.1.0](https://github.com/wieslawsoltes/XamlPlayground/releases/tag/v0.1.0) · [Schalter für den Design Mode im XAML](https://github.com/wieslawsoltes/XamlPlayground/blob/05e58ce1fca525ebd701934385d1d4c811bf579a/src/XamlPlayground/Views/Docking/PreviewDockView.axaml#L12-L22) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/XamlPlayground/blob/05e58ce1fca525ebd701934385d1d4c811bf579a/LICENSE.md)

## WpfToAvaloniaAnalyzers

**NuGet-Vorabversion · historisches Migrationswerkzeug**

Roslyn-Analyzer und Codefixes für einzelne WPF-Muster auf dem Weg zu Avalonia, etwa die Registrierung einer `DependencyProperty`. Der Analyzer meldet ein konkretes Muster; der zugehörige Codefix bietet eine Änderung an. Das ist keine vollständige Konvertierung einer WPF-App und kein Avalonia-Control. Das Beispiel am veröffentlichten Quellstand ist ein WPF-Projekt für .NET 8 unter Windows und referenziert Avalonia 11.3.7.

Das Bündel 0.1.0-beta.2 (04.11.2025) enthält selbst keine DLL. Es verweist auf zwei .NET-Standard-2.0-Pakete, deren DLLs unter `lib/` liegen. Ob eine heutige IDE die Analyzer und Codefixes nach der Paketinstallation automatisch lädt, wurde nicht geprüft. Das Repository ist archiviert; Paketmetadaten und Quelllizenz nennen MIT. Nur verlinkt, nichts installiert, ausgeführt oder übernommen.

[NuGet 0.1.0-beta.2](https://www.nuget.org/packages/WpfToAvaloniaAnalyzers/0.1.0-beta.2) · [Analyzer im Release-Quellstand](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/src/WpfToAvaloniaAnalyzers/DependencyPropertyAnalyzer.cs#L9-L35) · [Codefix im Release-Quellstand](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/src/WpfToAvaloniaAnalyzers.CodeFixes/DependencyPropertyCodeFixProvider.cs#L14-L47) · [WPF-Beispielprojekt](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/samples/WpfToAvaloniaAnalyzers.Sample.Wpf/WpfToAvaloniaAnalyzers.Sample.Wpf.csproj) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/LICENSE)

## XamlToCSharpGenerator

**NuGet-Vorabversion · alternativer XAML-Compiler für Avalonia**

Der Source Generator erzeugt beim Build C# aus Avalonia-XAML. Das verlinkte Beispiel schaltet den Backend-Wechsel im Projekt mit `AvaloniaXamlCompilerBackend=SourceGen` ein und bindet im App-Start `UseAvaloniaSourceGeneratedXaml()` ein. Ohne Backend-Auswahl nennen die mitgelieferten MSBuild-Props weiterhin `XamlIl` als Standard. Das Beispiel zielt auf .NET 10 und verwendet Avalonia 11.3.12; das ist kein Nachweis für Avalonia 12.2.1 im Casebook.

Die Vorabversion 0.1.0-alpha.28 (01.04.2026) gibt es als Anwendungspaket mit Analyzer-, MSBuild- und Laufzeitdateien sowie als separates Roslyn-Backend `XamlToCSharpGenerator.Generator`. Das Backend enthält Analyzer-DLLs, aber nicht die MSBuild- und Laufzeitdateien des Anwendungspakets. Beide Pakete verweisen auf denselben Release-Commit. Die Quelllizenz ist MIT; die Paketarchive deklarieren keine eigene Lizenz. Nur verlinkt, nicht installiert oder übernommen. Mitgelieferte Abhängigkeiten und Laufzeit nicht abgenommen.

[Anwendungspaket auf NuGet](https://www.nuget.org/packages/XamlToCSharpGenerator/0.1.0-alpha.28) · [Roslyn-Backend auf NuGet](https://www.nuget.org/packages/XamlToCSharpGenerator.Generator/0.1.0-alpha.28) · [Release](https://github.com/wieslawsoltes/XamlToCSharpGenerator/releases/tag/v0.1.0-alpha.28) · [Projekteinstellung](https://github.com/wieslawsoltes/XamlToCSharpGenerator/blob/0ff89a4d1458bd6cebaced70ef93141da6238b99/samples/SourceGenXamlCatalogSample/SourceGenXamlCatalogSample.csproj#L3-L30) · [App-Start](https://github.com/wieslawsoltes/XamlToCSharpGenerator/blob/0ff89a4d1458bd6cebaced70ef93141da6238b99/samples/SourceGenXamlCatalogSample/Program.cs#L17-L27) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/XamlToCSharpGenerator/blob/0ff89a4d1458bd6cebaced70ef93141da6238b99/LICENSE)

## AvaloniaRider

**IDE-Plugin · Avalonia-XAML-Vorschau in JetBrains Rider**

Das Plugin zeigt die Oberfläche neben dem XAML im Editor. Die Vorschau braucht ein gebautes, startbares Projekt. Wenn das Control in einer Bibliothek liegt, wählst du deshalb im Vorschaufenster ein passendes ausführbares Projekt, das dieses Control verwendet. Die Vorschau hilft beim Layout; sie ersetzt keinen Test der gestarteten Anwendung.

Die stabile Version 1.15.1 ist im Marketplace ab Rider 2026.3 gelistet. Das geprüfte Release-Archiv nennt den IDE-Build `263` als Untergrenze und deklariert Rider, den JetBrains-XAML-Previewer und JCEF als Abhängigkeiten. Das ist eine IDE-Anforderung, keine Mindestversion von Avalonia. MIT-Quelllizenz; nur verlinkt, nicht installiert. Vorschau, Betriebssysteme und mitgelieferte Abhängigkeiten wurden nicht abgenommen.

[Marketplace-Verweis im Release-README](https://github.com/ForNeVeR/AvaloniaRider/blob/8f3d1f8d12360d5e9fd435c4ed8807c47e83ddbd/README.md#L7-L11) · [Release und Download](https://github.com/ForNeVeR/AvaloniaRider/releases/tag/v1.15.1) · [Vorschau-Projekt wählen](https://github.com/ForNeVeR/AvaloniaRider/blob/8f3d1f8d12360d5e9fd435c4ed8807c47e83ddbd/README.md#L50-L60) · [MIT-Quelllizenz](https://github.com/ForNeVeR/AvaloniaRider/blob/8f3d1f8d12360d5e9fd435c4ed8807c47e83ddbd/LICENSE.md)

## Simplecto.Avalonia.RichTextBox

**NuGet-Paket · formatierter Text für Avalonia**

Das Control bearbeitet formatierten Text in Absätzen und Tabellen. Die Auswahl kann über Absatzgrenzen reichen. Wenn deine Oberfläche nur einen unformatierten Eingabewert braucht, reicht das Standard-Control [TextBox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/text-box/).

Das Paket 1.11.6 zielt auf .NET 10 und verlangt Avalonia und Avalonia Desktop ab 12.1.3. Das Paket deklariert MIT und enthält einen eigenen Lizenzhinweis für den eingebundenen RTF-Parser. Eine separate Parser-DLL liegt nicht bei. Nur verlinkt; kein Paket oder Code übernommen. Die vollständige Abhängigkeitskette und die Laufzeit unter Avalonia 12.2.1 wurden nicht geprüft.

[Paket 1.11.6 bei NuGet](https://www.nuget.org/packages/Simplecto.Avalonia.RichTextBox/1.11.6) · [Quellstand des Pakets](https://github.com/cuikp/AvRichTextBox/blob/7705247abc4eafa54f501d730412cd9bfeed1b6c/README.md) · [Lizenzhinweis zum RTF-Parser](https://github.com/cuikp/AvRichTextBox/blob/7705247abc4eafa54f501d730412cd9bfeed1b6c/AvRichTextBox/SaveAndLoadFormats/RtfConversions/RTFDomParserAv/_RTFDomParserAv_LICENSE.txt)

## XamlVisualEditor

**Desktop-Software · visueller XAML-Editor für Avalonia**

Der Editor zeigt XAML-Quelltext und eine Live-Vorschau in derselben Oberfläche. So kannst du beim Bearbeiten eines Layouts direkt sehen, welche Wirkung eine Änderung hat. Das Werkzeug ist kein Control und kein Ersatz für einen Test der gestarteten Anwendung.

Die stabil veröffentlichte Version 0.4.0 bietet ZIP-Archive für Windows, Linux und macOS (jeweils x64 und Arm64). Die Release-Anleitung nennt die .NET-10-Runtime; der zugehörige Quellstand verwendet Avalonia 12.1.3. MIT-Quelllizenz. Nur verlinkt; keine Installation, Bedienprüfung oder Prüfung der ausgelieferten Abhängigkeiten.

[Release 0.4.0](https://github.com/wieslawsoltes/XamlVisualEditor/releases/tag/v0.4.0) · [Geprüfte Anleitung](https://github.com/wieslawsoltes/XamlVisualEditor/blob/ca74e6ccd5ceda996bdc96379cba336a56d5feda/README.md) · [Avalonia-Version im Quellstand](https://github.com/wieslawsoltes/XamlVisualEditor/blob/ca74e6ccd5ceda996bdc96379cba336a56d5feda/Directory.Packages.props) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/XamlVisualEditor/blob/ca74e6ccd5ceda996bdc96379cba336a56d5feda/LICENSE)

## AvaloniaInside.MonoGame

**NuGet-Paket · MonoGame in einem Avalonia-Desktopfenster**

Mit `MonoGameControl` lässt sich eine bestehende MonoGame-`Game`-Instanz in eine Avalonia-Ansicht einbetten, etwa für eine interaktive 2D-Vorschau neben gewöhnlichen Avalonia-Bedienelementen. Es ist kein Avalonia-Standardcontrol.

Version 1.0.2 zielt auf .NET 8 und .NET 10. Das Release-Projekt nennt Avalonia 11.3.9 und MonoGame.Framework.DesktopGL 3.8.4.1. Das belegt keine Kompatibilität mit Avalonia 12.2.1. MIT-Quelllizenz. Nur verlinkt; kein Paket oder Code übernommen, keine Laufzeit oder Lieferabhängigkeiten geprüft.

[NuGet-Paket 1.0.2](https://www.nuget.org/packages/AvaloniaInside.MonoGame/1.0.2) · [Release-Projektdatei](https://github.com/AvaloniaInside/AvaloniaInside.MonoGame/blob/34426011c513c3b7a4fb5028d3643c58d471f828/src/AvaloniaInside.MonoGame/AvaloniaInside.MonoGame.csproj) · [Quellcode des Controls](https://github.com/AvaloniaInside/AvaloniaInside.MonoGame/blob/34426011c513c3b7a4fb5028d3643c58d471f828/src/AvaloniaInside.MonoGame/MonoGameControl.cs) · [MIT-Quelllizenz](https://github.com/AvaloniaInside/AvaloniaInside.MonoGame/blob/34426011c513c3b7a4fb5028d3643c58d471f828/LICENSE)

## Avalonia Visual Basic 6

**Desktop-Software · historisches Beispiel für eine Entwicklungsumgebung**

Das Projekt bildet die Visual-Basic-6-IDE und ihre Sprache in C# mit Avalonia nach. Die separat gebauten Projekte für Editor und Standalone-Laufzeit zeigen, wie sich beide Teile trennen lassen. Der geprüfte Quellstand verwendet Avalonia 11.2.1; er ist kein Beispiel für Avalonia 12.

Release v0.0.1 bietet Archive für Linux x64, macOS Arm64 und Windows x64. Die MIT-Lizenz im Quellrepository ist kein Nachweis für jedes mitgelieferte Asset. Nur verlinkt; keine Installation, Bedien- oder Lieferprüfung.

[Release v0.0.1](https://github.com/BAndysc/AvaloniaVisualBasic6/releases/tag/v0.0.1) · [Geprüfte Anleitung](https://github.com/BAndysc/AvaloniaVisualBasic6/blob/750942e99bd688046432ce5fb0f845031459fadf/README.md) · [Versionsvorgaben im Quellstand](https://github.com/BAndysc/AvaloniaVisualBasic6/blob/750942e99bd688046432ce5fb0f845031459fadf/Directory.Build.props) · [MIT-Quelllizenz](https://github.com/BAndysc/AvaloniaVisualBasic6/blob/750942e99bd688046432ce5fb0f845031459fadf/LICENSE)

## Iciclecreek.Avalonia.SixelBuffer

**NuGet-Paket · Avalonia-Oberflächen im Terminal**

Das Paket ersetzt die native Fensterplattform durch eine Ausgabe im Terminal. Es wandelt gerenderte Bilder in Sixel-Grafik um; das Terminal muss Sixel unterstützen. Das ist kein Terminal-Control, das man in ein normales Avalonia-Fenster einbaut.

Der geprüfte Paketstand 1.0.1 zielt auf .NET 8. NuGet gibt Avalonia ab 12.0.2 an. Die Paketdokumentation verlangt wegen privater Avalonia-APIs jedoch die genaue Version 12.0.2. Daraus folgt keine Freigabe für Avalonia 12.2.1. Die Versionsangabe 2.0.0 in der neueren Projektdatei ist kein belegtes NuGet-Release. Nur verlinkt; keine Installation oder Laufzeitprüfung.

[NuGet-Paket 1.0.1](https://www.nuget.org/packages/Iciclecreek.Avalonia.SixelBuffer/1.0.1) · [Neuere Projektdatei](https://github.com/tomlm/Iciclecreek.Avalonia.SixelBuffer/blob/d600615e3f0258f77a64b5b3ee012f99dd1e5120/src/Iciclecreek.Avalonia.SixelBuffer/Iciclecreek.Avalonia.SixelBuffer.csproj) · [MIT-Quelllizenz](https://github.com/tomlm/Iciclecreek.Avalonia.SixelBuffer/blob/d600615e3f0258f77a64b5b3ee012f99dd1e5120/LICENSE)

## BlazorBindings.AvaloniaBindings

**Bibliothek im Quellcode · Razor-Komponenten für native Avalonia-Controls**

Razor beschreibt die Oberfläche. Die Bibliothek setzt die Komponenten in echte Avalonia-Controls um, statt eine HTML-Oberfläche in einer WebView anzuzeigen. Der geprüfte Stand bei warappa zielt auf .NET 11 und referenziert Avalonia 12.2.1. Seine Anleitung verweist auf selbst gebaute Pakete. Das ähnlich benannte veröffentlichte Paket `BlazorBindingsAvalonia` 0.1.2 verweist dagegen auf Epicteks Repository und belegt kein Release dieses Quellstands.

[Geprüfte Anleitung](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/Readme.md) · [Ziel-Framework](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/src/BlazorBindings.AvaloniaBindings/BlazorBindings.AvaloniaBindings.csproj) · [Paketversionen](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/Directory.Packages.props) · [MIT-Quelllizenz](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/LICENSE)

## SvgToXaml

**Entwicklungswerkzeug · SVG in XAML-Ressourcen umwandeln**

Das Projekt wandelt SVG-Dateien in XAML um, etwa für ein ResourceDictionary mit Icons. Der geprüfte Quellstand enthält ein .NET-10-Beispiel mit Avalonia 12.0.0 sowie eine separate MSBuild-Aufgabe. Das bestätigte NuGet-Paket `SvgToXaml.Converter` 11.2.0 ist die Konverterbibliothek, nicht die MSBuild-Aufgabe `SvgToXaml.Build`. Für Letztere ist am öffentlichen Paketfeed keine Veröffentlichung belegt. MIT-Quelllizenz; kein Einbau oder Laufzeittest.

[Konverter 11.2.0 auf NuGet](https://www.nuget.org/packages/SvgToXaml.Converter/11.2.0) · [Geprüfte Anleitung](https://github.com/wieslawsoltes/SvgToXaml/blob/1beb52777c564c218f460ee0510f73cba21c6d69/README.md) · [Avalonia-Referenz des Beispiels](https://github.com/wieslawsoltes/SvgToXaml/blob/1beb52777c564c218f460ee0510f73cba21c6d69/build/Avalonia.props)

## Direct2D1.Avalonia

**Quellenprojekt · Windows-Rendering**

Separates Direct2D-/DirectWrite-Backend für Windows. Der geprüfte Stand nennt .NET 10 für Windows und bindet sich wegen privater APIs an Avalonia 12.0.1. Der Win32-Einstieg nutzt standardmäßig Software-Rendering und eine Redirection Surface; die über Komposition eingebundenen AngleEgl-Modi sind laut Upstream noch nicht angeschlossen. Kein plattformübergreifender Ersatz und keine Prüfung mit der Casebook-Version 12.2.1.

[Geprüfte Plattformgrenzen](https://github.com/wieslawsoltes/DirectWrite.Avalonia/blob/d0e283f9970f550316316bec9fa7e5438ada4c40/README.md) · [Projektdatei des Backends](https://github.com/wieslawsoltes/DirectWrite.Avalonia/blob/d0e283f9970f550316316bec9fa7e5438ada4c40/src/Avalonia.Direct2D1/Direct2D1.Avalonia.csproj)

## HexView

**NuGet-Paket · Binärdaten anzeigen und bearbeiten**

Avalonia-Control für die hexadezimale Ansicht von Binärdaten. Die Dokumentation zeigt auch eine Seitenansicht zum Vergleichen zweier Dateien und Bearbeitungsfunktionen. Paket 12.0.0 ist verfügbar; die Bibliothek zielt auf .NET 8 und der geprüfte Quellstand referenziert Avalonia 12.0.0. Die Desktop- und Konsolenbeispiele sind separate .NET-10-Projekte. Nur verlinkt; kein Nachweis zur Leistung mit großen Dateien oder zur Casebook-Version 12.2.1.

[HexView 12.0.0 auf NuGet](https://www.nuget.org/packages/HexView/12.0.0) · [Geprüfte Funktionen](https://github.com/wieslawsoltes/HexView/blob/13f9e563e55dead02c2c5ba9342588b6880858ce/README.md) · [Projektdatei](https://github.com/wieslawsoltes/HexView/blob/13f9e563e55dead02c2c5ba9342588b6880858ce/src/HexView/HexView.csproj)

## Inspector

**Entwicklungswerkzeug · Avalonia-Elementbäume untersuchen**

Inspector zeigt den visuellen und den logischen Elementbaum sowie Eigenschaften einzelner Controls. Das kann bei der Fehlersuche helfen, wenn ein Element vorhanden ist, aber nicht wie erwartet dargestellt wird. Laut Projekt sind Live-Baum und Eigenschaften im Prozessmodus an veröffentlichte Snapshots gebunden; ohne sie liefert der Modus nur Prozessmetadaten. Das Werkzeug kann auch zustandsverändernde Aktionen ausführen. Die verlinkten .NET-10-Pakete 0.1.0 sind verfügbar; die Beispiel-App nutzt Avalonia 11.3.11. Nur als Quelle aufgenommen, nicht auf Avalonia 12.2.1 ausgeführt.

[Inspector.Cli.Tool 0.1.0 auf NuGet](https://www.nuget.org/packages/Inspector.Cli.Tool/0.1.0) · [Inspector.Host 0.1.0 auf NuGet](https://www.nuget.org/packages/Inspector.Host/0.1.0) · [Geprüfte Dokumentation](https://github.com/wieslawsoltes/Inspector/blob/887ac581ae66fac355e3020b17dda283177af4d2/README.md)

## AvalonStudio.TerminalEmulator

**Historisches Quellenprojekt · eingebettetes Terminal**

Das AvalonStudio-Control bindet eine Terminalansicht in eine Avalonia-Oberfläche ein. Die geprüfte Projektdatei zielt auf .NET Core 2.2 und referenziert eine Avalonia-0.7.1-Betaversion. Der Community-Fork zeigt denselben Commit wie das verlinkte Original. Historische Quelle, keine Einbauempfehlung oder Aussage zur Kompatibilität mit Avalonia 12.

[Geprüfte Projektdatei](https://github.com/VitalElement/AvalonStudio.TerminalEmulator/blob/c8ad965266185d6919cb0489b23401fcdd947ef7/src/AvalonStudio.TerminalEmulator/AvalonStudio.TerminalEmulator.csproj) · [Originalprojekt](https://github.com/VitalElement/AvalonStudio.TerminalEmulator)

## CompositorDemos

**Archivierte Beispielanwendung · Composition-Animationen**

Die Desktop-Beispiele zeigen Animationen auf der Composition-Ebene. Eine Seite leitet die Deckkraft einer Fläche aus dem Verhältnis ihrer Breite zur Fensterbreite ab. Das Projekt verwendet .NET 8 und Avalonia 11.0.10. Für den geprüften Stand ist keine Repository-Lizenz nachgewiesen. Deshalb nur als historische Quelle verlinkt; kein Code übernommen und nicht mit Avalonia 12.2.1 ausgeführt.

[Projektdatei](https://github.com/wieslawsoltes/CompositorDemos/blob/07ccdedbc06d981e243408a4770fbbf2bc5bc178/CompositorDemos/CompositorDemos.csproj) · [Beispiel für eine Ausdrucksanimation](https://github.com/wieslawsoltes/CompositorDemos/blob/07ccdedbc06d981e243408a4770fbbf2bc5bc178/CompositorDemos/Pages/ExpressionAnimationPage.axaml.cs)

## CustomControlDemo

**Archivierte Beispielanwendung · eigenes Control mit Template**

Das Beispiel zeigt eine selbst gebaute Checkbox: Die C#-Klasse deklariert die Styled Property `IsChecked`, die Oberfläche wird separat in XAML beschrieben. Der gezeigte Zustandswechsel läuft über `PointerPressed`; das Beispiel belegt weder Tastaturbedienung noch Barrierefreiheit. Geprüfter Quellstand: .NET 5, Avalonia 0.10.0, MIT-Quelllizenz. Nur verlinkt, kein aktuelles Casebook-Beispiel.

[Control in C#](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/CustomControlDemo/CustomCheckBox.axaml.cs) · [XAML-Template](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/CustomControlDemo/CustomCheckBox.axaml) · [Projektdatei](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/CustomControlDemo/CustomControlDemo.csproj) · [Lizenz](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/LICENSE)

## AvalonStudio.Shell

**Historisches NuGet-Paket · Anwendungsrahmen mit Docking**

Wiederverwendbare Shell-Komponenten aus AvalonStudio. Das Original und der gesichtete Fork zeigen denselben Commit. Das NuGet-Paket 0.9.9 zielt auf .NET Standard 2.0 und deklariert Avalonia und Dock 0.9.9. Der geprüfte Quellstand nennt dagegen jeweils 0.10.0. Das Quell-Repository verwendet die LGPL 2.1; die Paketmetadaten belegen nicht, dass dieses Paket aus dem geprüften Commit gebaut wurde. Nur historischer Verweis, keine Übernahme ins MIT-Beispielangebot und keine Prüfung mit Avalonia 12.

[NuGet-Paket 0.9.9](https://www.nuget.org/packages/AvalonStudio.Shell/0.9.9) · [Projektdatei](https://github.com/VitalElement/AvalonStudio.Shell/blob/67ab35a4a2db88ca8e2dc8da2f2c9d709e4bff1e/src/AvalonStudio.Shell/AvalonStudio.Shell.csproj) · [Versionsdatei](https://github.com/VitalElement/AvalonStudio.Shell/blob/67ab35a4a2db88ca8e2dc8da2f2c9d709e4bff1e/src/Versions.props) · [Quelllizenz](https://github.com/VitalElement/AvalonStudio.Shell/blob/67ab35a4a2db88ca8e2dc8da2f2c9d709e4bff1e/LICENSE)

## KnobControlDemo

**Archivierte Beispielanwendung · Drehregler**

Das Beispiel zeigt, wie ein eigenes Control einen Zahlenwert als Styled Property anbietet. Pointer-Ereignisse an der Kreisfläche und die Plus-/Minus-Flächen ändern den Wert. Der Quellstand nutzt .NET 5 und Avalonia 0.10.7. Für den geprüften Stand ist keine Repository-Lizenz belegt; hier ist nur der Quellverweis zu finden. Tastaturbedienung und Kompatibilität mit Avalonia 12 wurden nicht geprüft.

[Control in C#](https://github.com/wieslawsoltes/KnobControlDemo/blob/d701a11077defb00a12eb56830066df025e3f379/KnobControlDemo/Knob.axaml.cs) · [Projektdatei](https://github.com/wieslawsoltes/KnobControlDemo/blob/d701a11077defb00a12eb56830066df025e3f379/KnobControlDemo/KnobControlDemo.csproj)

## ResizingControlDemo

**Archivierte Beispielanwendung · Elemente im Editor verschieben und skalieren**

Ein `TemplatedControl` legt Bediengriffe über das ausgewählte Element. Ein `Thumb` behandelt das Verschieben, vier Eckgriffe behandeln das Vergrößern oder Verkleinern. Der geprüfte Stand verwendet .NET 8 und Avalonia 11.1.4. Das Repository hat eine MIT-Lizenz; die verlinkte Anwendung samt Assets und Abhängigkeiten wurde nicht übernommen. Ein Lauf mit Avalonia 12 ist nicht belegt.

[Bediengriffe und Ereignisse](https://github.com/wieslawsoltes/ResizingControlDemo/blob/68d1a79c84e2c9150c74968c1c0f3e7a39070ef4/ResizingControlDemo/Controls/ResizingAdornerControl.axaml.cs) · [Projektdatei](https://github.com/wieslawsoltes/ResizingControlDemo/blob/68d1a79c84e2c9150c74968c1c0f3e7a39070ef4/ResizingControlDemo/ResizingControlDemo.csproj) · [Lizenz](https://github.com/wieslawsoltes/ResizingControlDemo/blob/68d1a79c84e2c9150c74968c1c0f3e7a39070ef4/LICENSE)

## TilePanelDemo

**Archivierte Beispielanwendung · eigenes Kachellayout**

Ein eigenes Panel platziert Kacheln verschiedener Größen in Zeilen. Die gemeinsame Layout-Routine wird aus `MeasureOverride` und `ArrangeOverride` aufgerufen. Das ist eine Quelle zum Zusammenspiel von Messen und Anordnen, nicht zum Verhalten eines aktuellen Standardcontrols. Geprüfter Quellstand: .NET 5, Avalonia 0.10.4 und MIT-Lizenz. Nur verlinkt, nicht als aktuelles Beispiel ausgeführt.

[Panel in C#](https://github.com/wieslawsoltes/TilePanelDemo/blob/03deb74cf6b34c70bf409dceb4a9706fdf0db402/TilePanelDemo/TilePanel.cs) · [Projektdatei](https://github.com/wieslawsoltes/TilePanelDemo/blob/03deb74cf6b34c70bf409dceb4a9706fdf0db402/TilePanelDemo/TilePanelDemo.csproj) · [Lizenz](https://github.com/wieslawsoltes/TilePanelDemo/blob/03deb74cf6b34c70bf409dceb4a9706fdf0db402/LICENSE)


## ProItemsRepeater

**Community-NuGet · Spalten mit Repeater-Layout**

Im geprüften Beispiel definiert `RepeaterDataGrid.Columns` die Spalten über `BindingPath`. Das XAML kombiniert feste, automatische und anteilige Breiten. Das Paket 12.0.0 nennt denselben Git-Commit, zielt auf .NET 8 und .NET 10 und setzt Avalonia ab 12.0.0 voraus. Der Quellstand enthält eine MIT-Lizenz für den Avalonia-Code; die geprüfte Paketmetadatei enthält keine Lizenzangabe. Nur verlinkt, keine Paketübernahme und kein Laufzeitnachweis mit der Casebook-Version.

[ProItemsRepeater 12.0.0 auf NuGet](https://www.nuget.org/packages/ProItemsRepeater/12.0.0) · [Spalten im Beispiel-XAML](https://github.com/wieslawsoltes/ProItemsRepeater/blob/d6ac501ce738863fd3affe5bb4478eae1f3eb648/samples/Avalonia.Controls.ItemsRepeater.Samples/RepeaterDataGridPage.axaml) · [Quelllizenz](https://github.com/wieslawsoltes/ProItemsRepeater/blob/d6ac501ce738863fd3affe5bb4478eae1f3eb648/LICENSE-AVALONIA)

## TreeDataGridEx

**Archiviertes Community-NuGet · Spalten für Baumtabellen in XAML**

Dieses Experiment baut auf `Avalonia.Controls.TreeDataGrid` auf. Im Beispiel lassen sich Spalten direkt am Control oder über einen Style mit `TreeDataGridColumnsTemplate` definieren. Das MIT-Paket 11.1.1 zielt auf .NET 6 und deklariert Avalonia ab 11.2.5 und TreeDataGrid ab 11.1.1. Der verlinkte Beispielstand ist der Commit aus den Paketmetadaten, nicht der letzte Archivstand. Kein Nachweis für Avalonia 12, Native AOT oder Trimming; keine Übernahme.

[TreeDataGridEx 11.1.1 auf NuGet](https://www.nuget.org/packages/TreeDataGridEx/11.1.1) · [XAML am Paket-Commit](https://github.com/wieslawsoltes/TreeDataGridEx/blob/e38ca9e7b6e087c59bd91e1585d2a9a43dceaefa/TreeDataGridExDemo/Views/MainWindow.axaml)

## TemplatedDataGrid

**Archiviertes Community-NuGet · Tabellen-Template mit ListBox**

Der Fluent-Style des Controls trennt Spaltenköpfe vom Zeilenbereich. Die Zeilen stellt das Template mit einer `TemplatedListBox` dar; die Spaltenköpfe haben einen eigenen Presenter. Das MIT-Paket 11.2.0 deklariert Avalonia ab 11.2.0 und System.Reactive ab 5.0.0. Der verlinkte Quellstand stammt aus den Paketmetadaten. Nur Referenz für den Template-Aufbau, kein Ersatz für das Standard-DataGrid und kein Laufzeittest.

[TemplatedDataGrid 11.2.0 auf NuGet](https://www.nuget.org/packages/TemplatedDataGrid/11.2.0) · [Fluent-Template am Paket-Commit](https://github.com/wieslawsoltes/TemplatedDataGrid/blob/c4d2ff3c6c9a06b1841690bc397efbd6a5b73bcd/src/TemplatedDataGrid/Themes/Fluent.axaml)


## Development Plugin for Avalonia

**Community-Plugin für Codex · Kein NuGet-Paket**

Das Plugin bündelt spezialisierte Skills für C#, XAML, Binding, Styling und UI-Migration. Das Manifest trägt die Version 0.1.0; die allgemeine Anleitung bezieht sich auf Avalonia 11.3.12. Für den Umstieg auf Avalonia 12 gibt es einen eigenen Leitfaden. Dessen generierte API-Referenz basiert auf 12.0.0-rc1, nicht auf einer aktuellen stabilen 12er-Version. Das Repository steht unter MIT. Hier nur als externe Quelle verlinkt; weder installiert noch in Codex ausgeführt.

[Plugin-Manifest](https://github.com/wieslawsoltes/development-plugin-for-avalonia/blob/95cccf7118f42d9e7fbd479ccedeb3b012f4d421/.codex-plugin/plugin.json) · [Migrationsleitfaden](https://github.com/wieslawsoltes/development-plugin-for-avalonia/blob/95cccf7118f42d9e7fbd479ccedeb3b012f4d421/references/68-avalonia-12-migration-guide.md) · [Quelllizenz](https://github.com/wieslawsoltes/development-plugin-for-avalonia/blob/95cccf7118f42d9e7fbd479ccedeb3b012f4d421/LICENSE)


## FastTreeDataGrid

**Archivierte NuGet-Vorabversion · Baumtabelle mit Canvas-Rendering**

Das Paket `FastTreeDataGrid.Control` zeichnet hierarchische Daten auf einer Canvas-Oberfläche. Die separate Engine bereitet die Daten für die Anzeige auf; Widgets und Engine sind eigene Pakete. Die geprüfte Vorabversion 0.1.0-alpha.1 zielt auf .NET 8, setzt Avalonia ab 11.3.4 voraus und deklariert MIT. Das archivierte Projekt verweist auf ProDataGrid. Das ist keine Zusage, dass sich beide Controls austauschen lassen. Kein Leistungsvergleich, keine Paketübernahme und kein Test mit Avalonia 12.

[Control auf NuGet](https://www.nuget.org/packages/FastTreeDataGrid.Control/0.1.0-alpha.1) · [Engine auf NuGet](https://www.nuget.org/packages/FastTreeDataGrid.Engine/0.1.0-alpha.1) · [Projektdatei am Paket-Commit](https://github.com/wieslawsoltes/FastTreeDataGrid/blob/cc7d746f225c64033c3f8a9a48e3d4ee7aff055e/src/FastTreeDataGrid.Control/FastTreeDataGrid.Control.csproj) · [Hinweis zur Einstellung](https://github.com/wieslawsoltes/FastTreeDataGrid/blob/328636f8578e6c75b92b5334091aed103ae4afc4/README.md)

## DiagnosticsTools

**Historische NuGet-Vorabversion · Avalonia-DevTools als getrennte Pakete**

Das ehemalige Community-Projekt beschreibt Werkzeuge für den visuellen Baum, die Inspektion von Eigenschaften und Layoutdiagnosen. Die geprüfte Version 11.3.7-beta.4 deklariert MIT, zielt auf .NET 6, .NET 8 und .NET Standard 2.0 und nennt Avalonia ab 11.3.7. Die Paketmetadaten verweisen auf `AvaloniaUI/DiagnosticsTools`; der dort angegebene Paket-Commit war öffentlich nicht abrufbar. Die verlinkte archivierte Anleitung ist daher ein separater Quellstand. Kein Einbau und kein Nachweis zur Kompatibilität mit Avalonia 12.

[NuGet-Vorabversion](https://www.nuget.org/packages/DiagnosticsTools/11.3.7-beta.4) · [Archivierte Anleitung](https://github.com/wieslawsoltes/DiagnosticsTools/blob/8b2431ed61bebcae179b1e9fac762ef1d41faad2/README.md)

## DraggableControls

**Archivierte Beispielanwendung · Elemente auf einem Canvas verschieben**

`CanvasDragBehavior` reagiert auf Pointer-Ereignisse und verschiebt Elemente über `Canvas.Left` und `Canvas.Top`. Die XAML-Styles hängen das Verhalten an passende Controls; das Demo zeigt zusätzlich eine Variante mit datengebundenen Elementen. Der Quellstand verwendet .NET 5 und Avalonia 0.10.0 und steht unter MIT. Hier nur als historische Quelle verlinkt; kein Nachweis für Tastaturbedienung oder aktuelle Avalonia-Versionen.

[Behavior in C#](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/DraggableDemo/Behaviors/CanvasDragBehavior.cs) · [Style in XAML](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/DraggableDemo/Styles/DraggableStyles.axaml) · [Projektdatei](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/DraggableDemo/DraggableDemo.csproj) · [Quelllizenz](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/LICENSE.TXT)


## NodeEditorAvalonia

**NuGet-Paket · Visueller Editor für Knoten und Verbindungen**

Für Anwendungen, in denen Benutzer einen Graphen bearbeiten, etwa Signalpfade oder einen Ablaufplan. Das Projekt trennt die Avalonia-Controls vom Modellpaket `NodeEditorAvalonia.Model`. Im Basisbeispiel bindet die XAML-View die `DrawingSource` des Editors an `Editor.Drawing` im ViewModel. Das Modellpaket deklariert in Version 12.2.0 keine direkten NuGet-Abhängigkeiten; das separate MVVM-Paket dagegen unter anderem ReactiveUI und CommunityToolkit.Mvvm. Damit ist das Paket ein Einstieg für die Oberfläche, keine Zusage, dass es die dargestellten Abläufe ausführt. Die geprüfte Paketversion 12.2.0 zielt auf .NET 8 und .NET 10, nennt Avalonia und Avalonia.Skia jeweils ab 12.2.0 und deklariert MIT. Keine Aussage über die Lizenzkette einer späteren Auslieferung, keine Installation und kein Laufzeittest.

[NuGet 12.2.0](https://www.nuget.org/packages/NodeEditorAvalonia/12.2.0) · [Projektdatei](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/src/NodeEditorAvalonia/NodeEditorAvalonia.csproj) · [Beispiel-View](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/samples/NodeEditor.Base/Views/MainView.axaml) · [Beispiel-ViewModel](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/samples/NodeEditor.Base/ViewModels/MainViewViewModel.cs) · [Quelllizenz](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/LICENSE.TXT)

## ProText

Die Bibliothek enthält Avalonia-Controls zum Anzeigen und Bearbeiten von Text. Die Beispielansicht zeigt ProTextBlock für Textausgabe, ProTextPresenter für formatierte Textteile und ProTextBox für Eingaben. NuGet 0.1.0 liefert .NET 10, nennt Avalonia und Avalonia.Skia jeweils ab 12.0.2 und deklariert MIT. Die Paketangaben belegen keine Laufzeitkompatibilität mit der Casebook-Version.

[NuGet 0.1.0](https://www.nuget.org/packages/ProText/0.1.0) · [Beispielansicht am Release-Commit](https://github.com/wieslawsoltes/ProText/blob/88ecca4dcd915645cc174ab3cccd91ea565c4a4c/samples/ProText.Sample/MainWindow.axaml)

## SkiaCharts.Avalonia

Historisches Chart-Control: Die Anleitung bindet `SkiaChartView.Chart` an ein Chart-Objekt im ViewModel. Das archivierte Projekt hat ein NuGet-Paket 0.1.0-alpha.1 für .NET 9 mit Avalonia, Avalonia.Skia und Avalonia.ReactiveUI ab 11.3.8. Das Paket deklariert MIT; im geprüften Release-Baum wurde keine separate Quelllizenz gefunden. Deshalb wird hier kein Quellcode übernommen.

Am späteren archivierten Default-HEAD erzeugt das Zoom-/Pan-Beispiel 501 Datenpunkte mit festem Zufallsseed und bindet `Chart` sowie `ViewportInfo`. Die gezeigte AXAML verdrahtet die `OnZoom`-/`OnPan`-Methoden jedoch nicht; ein tatsächlich synchronisierter Viewport-Status oder die Interaktionsleistung ist damit nicht belegt.

[NuGet 0.1.0-alpha.1](https://www.nuget.org/packages/SkiaCharts.Avalonia/0.1.0-alpha.1) · [Binding-Beispiel am Release-Commit](https://github.com/wieslawsoltes/SkiaCharts/blob/0afe8953c6086e8852c02b6ce9db987509cac074/README.md) · [Zoom-/Pan-Ansicht](https://github.com/wieslawsoltes/SkiaCharts/blob/dd34f5e2fe70a9c03f4dfac84ceb55707fdf036a/samples/SkiaCharts.Gallery/Views/InteractiveDemos/ZoomPanView.axaml) · [Zoom-/Pan-ViewModel](https://github.com/wieslawsoltes/SkiaCharts/blob/dd34f5e2fe70a9c03f4dfac84ceb55707fdf036a/samples/SkiaCharts.Gallery/ViewModels/InteractiveDemos/ZoomPanViewModel.cs)

## SkiaMarkdown.Avalonia

Historisches Markdown-Control. Im Playground bearbeitet AvaloniaEdit den Rohtext und `MarkdownView` stellt die Vorschau dar. Das archivierte Projekt hat ein NuGet-Paket 0.1.0-alpha.1 für .NET 9 mit Avalonia ab 11.3.8. Der Quellstand enthält eine MIT-Lizenz, das geprüfte NuGet-Manifest nennt jedoch keine Lizenz. Paket und Quellstand deshalb getrennt bewerten; keine Übernahme.

Der spätere archivierte Default-HEAD bricht beim Detach die Parse-Anfrage ab, entsorgt das Dokument und prüft vor der UI-Übernahme die Identität des aktuellen CancellationTokenSource. Achtung für fremde Markdown-Dokumente: `OpenLink` meldet das Link-Ereignis und ruft anschließend den System-Shell-Handler auf. In den geprüften Dateien fehlen eine sichtbare Schemafreigabe und eine Handled-Option am Event; keine Empfehlung zur ungeprüften Linköffnung und keine Sicherheitsabnahme.

[NuGet 0.1.0-alpha.1](https://www.nuget.org/packages/SkiaMarkdown.Avalonia/0.1.0-alpha.1) · [Playground-Ansicht am Release-Commit](https://github.com/wieslawsoltes/SkiaMarkdown/blob/0edd305a866bc9b72f27b6fef7743e2b59a465c3/samples/SkiaMarkdown.AvaloniaPlayground/MainWindow.axaml) · [Parse- und Link-Lebenszyklus](https://github.com/wieslawsoltes/SkiaMarkdown/blob/10d39e505a46fce796bb755eb9174a6422095ac4/src/Avalonia/Controls/MarkdownView.cs) · [Link-Ereignisargumente](https://github.com/wieslawsoltes/SkiaMarkdown/blob/10d39e505a46fce796bb755eb9174a6422095ac4/src/Avalonia/Controls/MarkdownLinkEventArgs.cs)

## ReactiveNavigation

Historisches Navigations-Control. In der Beispielansicht bindet `NavigationControl` seinen DataContext an die Eigenschaft `Control` des äußeren ViewModels. NuGet bietet 11.0.0 ohne Vorschau-Suffix, obwohl die GitHub-Release-Liste nur die frühere 11er-Vorschau nennt. Das Paket für .NET 6, .NET 8 und .NET Standard 2.0 setzt Avalonia 11.0.0 voraus und deklariert MIT. Das Repository ist archiviert; kein Nachweis für Avalonia 12.

[NuGet 11.0.0](https://www.nuget.org/packages/ReactiveNavigation/11.0.0) · [Beispielansicht am Paket-Commit](https://github.com/wieslawsoltes/ReactiveNavigation/blob/3d697938b225972f86701d3597714f6bea2a647f/ReactiveNavigation.Sample/Views/MainWindow.axaml)

## NXUI

**NuGet-Paket · Avalonia-Oberflächen in C#**

Im Counter-Beispiel entsteht ein StackPanel direkt in C#; ein Klick ändert den Zähler, dessen Wert an die Anzeige gebunden ist. Das Grundpaket NXUI 12.0.0 stellt die Builder bereit, NXUI.Desktop 12.0.0 ergänzt den Desktop-Start. Beide Pakete zielen auf .NET 8 und deklarieren MIT. Die Metadaten nennen Avalonia beziehungsweise Avalonia.Desktop jeweils ab 12.0.0. Mit Avalonia 12.2.1 nicht ausgeführt.

[NXUI 12.0.0](https://www.nuget.org/packages/NXUI/12.0.0) · [NXUI.Desktop 12.0.0](https://www.nuget.org/packages/NXUI.Desktop/12.0.0) · [Counter-Beispiel am Paket-Commit](https://github.com/wieslawsoltes/NXUI/blob/65607360bb27d36e85b9cd701060ff764808e792/samples/7GUIs/Counter/Program.cs)

## Effector

**NuGet-Paket · Eigene Skia-Effekte, greift in Build und Publish ein**

Die Anwendung setzt Effekte weiterhin über `Visual.Effect`; laut Release-Dokumentation ändert das Paket beim Build und Publish lokale Kopien von Avalonia.Base und Avalonia.Skia. Das ist mehr als ein gewöhnliches Styles- oder Control-Paket. NuGet 0.9.3 deklariert MIT, .NET 8 und eine SkiaSharp-Vorabversion. Das Projekt nennt Avalonia 12.0.0 als Unterstützungsstand. Die NuGet-Mindestversion beweist nicht, dass die Build-Schritte auch mit Avalonia 12.2.1 funktionieren. Nur verlinkt; kein Build mit Effector, keine Übernahme.

[NuGet 0.9.3](https://www.nuget.org/packages/Effector/0.9.3) · [Build-Verhalten am Release-Commit](https://github.com/wieslawsoltes/Effector/blob/97a4338c00b2835daa1b5ca808c09d2eb2780815/README.md)

## RivePlayer

**Historisches NuGet-Paket · Rive-Animationen anzeigen**

Das Repository heißt RivePlayer, das Paket `Rive`. Die Anleitung zeigt den StyleInclude für den Player. Das MIT-Paket 11.0.0-preview8 zielt auf .NET 6, .NET 7 und .NET Standard 2.0; es verwendet Avalonia und Avalonia.Skia 11.0.0-preview8 sowie ein separates Rive.RiveSharp-Alpha-Paket. Daraus folgt kein Einsatznachweis für aktuelle Avalonia-Versionen oder eine Aussage über mitgelieferte native Dateien.

[NuGet 11.0.0-preview8](https://www.nuget.org/packages/Rive/11.0.0-preview8) · [Anleitung am Release-Tag-Commit](https://github.com/wieslawsoltes/RivePlayer/blob/1e6531c87ea10c7a38ea3ad1fa668939c8557f70/README.md)

## TimelineControl

**Archiviertes Quellenprojekt · Zeitachse mit Ebenen und Keyframes**

Die Demo bindet Eigenschaften von Ebenen und Keyframes in XAML an ViewModels und ist damit eine Quelle für den Aufbau einer Timeline-Oberfläche. Der geprüfte Bibliotheksstand nennt .NET 10 und Avalonia 11.1.3, mit MIT-Quelllizenz. Für die Paket-ID TimelineControl war im öffentlichen NuGet-Feed kein Eintrag auffindbar. Nur Quellverweis, kein Nachweis für Avalonia 12 und kein übernommenes Beispiel.

[Demo-Ansicht im Archivstand](https://github.com/wieslawsoltes/TimelineControl/blob/c83512373d0d922693559bc16b5265f8ea3718a7/src/TimelineControl.Demo/MainWindow.axaml) · [Bibliotheksprojekt](https://github.com/wieslawsoltes/TimelineControl/blob/c83512373d0d922693559bc16b5265f8ea3718a7/src/TimelineControl/TimelineControl.csproj)

## Minecraftonia

Archivierter C#-Voxel-Sandbox-Prototyp und historisches Beispiel dafür, wie ein eigenes Rendering-Control von der Spiel- und Voxel-Logik getrennt werden kann. Die veröffentlichten Pakete `Minecraftonia.Rendering.Avalonia` und `Minecraftonia.VoxelEngine` liegen jeweils als 0.1.0 für .NET 9 mit MIT-Paketlizenz vor. Nur das Rendering-Paket bindet Avalonia, Avalonia.Desktop und Avalonia.Skia ab 11.3.4 ein. Das README des späteren Archivstands nennt zusätzlich `Minecraftonia.Hosting.Avalonia`; für diese genaue ID lieferte der öffentliche NuGet-Paketindex keinen Eintrag. Der Quelladapter ist vorhanden. Keine Installation oder Kompatibilitätsprüfung mit der Casebook-Version.

[Archiviertes Projekt](https://github.com/wieslawsoltes/Minecraftonia) · [Rendering-NuGet 0.1.0](https://www.nuget.org/packages/Minecraftonia.Rendering.Avalonia/0.1.0) · [VoxelEngine-NuGet 0.1.0](https://www.nuget.org/packages/Minecraftonia.VoxelEngine/0.1.0) · [Rendering-Control am Paket-Commit](https://github.com/wieslawsoltes/Minecraftonia/blob/c472ef9a02c29383a9c09806b8503b0935cc190b/src/Minecraftonia.Rendering.Avalonia/Controls/VoxelRenderControl.cs) · [Quelllizenz](https://github.com/wieslawsoltes/Minecraftonia/blob/c472ef9a02c29383a9c09806b8503b0935cc190b/LICENSE)

## Lottie

**NuGet-Paket · Vektoranimationen in Avalonia**

Spielt Lottie-Animationen in einem Avalonia-Control ab. Die Pakete `AnimationControl`, `CompositionAnimatedControl` und `ShaderAnimatedControl` sind getrennte Bausteine für eigene Animationen und nicht drei Namen für denselben Player. Alle vier Manifeste der Version 12.0.0 nennen .NET 8, 9 und 10 sowie Avalonia 12.0.0. Beim Player und den beiden Skia-basierten Bausteinen steht trotz stabiler eigener Paketversion eine SkiaSharp-Vorabversion (3.119.3-preview.1.1) im Manifest. Die Paketlizenz ist MIT; für den Einsatz im Casebook sind der vollständige Abhängigkeitsgraph, die Rechte an Animationsdateien und die Laufzeitkompatibilität nicht geprüft.

[Lottie](https://www.nuget.org/packages/Lottie/12.0.0) · [AnimationControl](https://www.nuget.org/packages/AnimationControl/12.0.0) · [CompositionAnimatedControl](https://www.nuget.org/packages/CompositionAnimatedControl/12.0.0) · [ShaderAnimatedControl](https://www.nuget.org/packages/ShaderAnimatedControl/12.0.0) · [Quellstand und Beispiele](https://github.com/wieslawsoltes/Lottie/blob/94523554a96cbbc0a4282ef4564b32fe84c667e5/README.md)

## Spline

**NuGet-Paket für Kurvengeometrie · Avalonia-Demo separat**

Berechnet unter anderem kubische B-Splines und Bézier-Pfade. Das MIT-Paket 0.2.0 für .NET 9 listet keine NuGet-Abhängigkeiten; es ist keine Avalonia-Control-Bibliothek. Erst die separate Desktop-Demo `DemoSpline` bringt Avalonia und SkiaSharp ins Spiel und zeigt, wie man die Kurven interaktiv bearbeitet.

[Spline 0.2.0](https://www.nuget.org/packages/Spline/0.2.0) · [Quellstand](https://github.com/wieslawsoltes/Spline/blob/57f600435f83e7784aa619ff8f578808f45c3f69/README.md) · [Avalonia-Demo](https://github.com/wieslawsoltes/Spline/blob/57f600435f83e7784aa619ff8f578808f45c3f69/samples/DemoSpline/DemoSpline.csproj)

## ProCad

**CAD-Anwendung · Avalonia-Controls als separates NuGet-Paket**

Das C#-Projekt trennt die DWG-/DXF-Anwendung von den wiederverwendbaren Viewer- und Editor-Controls. `ProCadSharp.Controls.Avalonia` 0.1.1 deklariert MIT, .NET 10 sowie Avalonia und Avalonia.Skia 12.0.5. Das ist der Stand des veröffentlichten Pakets, kein Nachweis für eine funktionierende Integration mit der Casebook-Version. Wer den Quellbau der Desktop-App untersucht, sollte außerdem die Projektverweise beachten: Der geprüfte Desktop-Host erwartet unter anderem `ProDiagnostics` in einem benachbarten Checkout.

[Controls 0.1.1](https://www.nuget.org/packages/ProCadSharp.Controls.Avalonia/0.1.1) · [Anwendung und Architektur](https://github.com/wieslawsoltes/ProCad/blob/f8a862b3e7634e27664fee02ff5d68774b102985/README.md) · [Desktop-Projekt](https://github.com/wieslawsoltes/ProCad/blob/f8a862b3e7634e27664fee02ff5d68774b102985/ProCad.Desktop/ProCad.Desktop.csproj)

## SpiroNet

**Archiviertes Quellenprojekt · separater Paketstand mit GPL**

C#-Port von libspiro zur Umwandlung von Spiro-Kontrollpunkten in Bézier-Kurven. Im archivierten Quellstand liegt ein Avalonia-Editor als Beispiel. Das NuGet-Paket 0.10.7 deklariert GPL-3.0-or-later und verweist auf einen anderen Quellcommit als der Archivstand. Deshalb nur als historische Referenz verlinkt; kein Code und keine Abhängigkeit übernommen.

[SpiroNet 0.10.7](https://www.nuget.org/packages/SpiroNet/0.10.7) · [Archivierter Quellstand](https://github.com/wieslawsoltes/SpiroNet/blob/70ebd544a1d93d210cad1da2d8c942adb45cf1ea/README.md)

## StockPlot

**Historischer Avalonia-Fork · kein Paket unter der geprüften ID**

Beispiel für Finanzcharts mit ScottPlot 4.1.63 und Avalonia 11.0.0-preview6 auf .NET 7. Unter der geprüften NuGet-ID `StockPlot.Charts` ist kein Paket nachgewiesen; das ist keine Aussage über andere Paketnamen. Im geprüften Fork ist keine Lizenz belegt. Nur zur Orientierung verlinkt, nicht als Vorlage zur Übernahme.

[Geprüftes Chart-Projekt](https://github.com/wieslawsoltes/StockPlot/blob/39fcde4ebbd6eaf646b03a0914902388f98f621c/StockPlot.Charts/StockPlot.Charts.csproj)

## CodexGui

**Community-Desktopanwendung · separates Transportpaket**

Eine unabhängige Avalonia-Oberfläche für das Codex-App-Server-Protokoll. `CodexGui.App` 0.1.0 ist laut Paket-Quellstand ein .NET-10-Tool, `CodexGui.AppServer` 0.1.0 ist die getrennte Bibliothek für Protokoll und Transport. Die zwei NuGets deklarieren MIT und denselben Quellcommit. Dort ist ein lokaler `codex app-server` als Standard beschrieben; die Anwendung sieht daneben eine Remote-Verbindung vor. Die Oberfläche selbst ist weder ein Modell noch eine Zusage, dass Daten lokal bleiben. Das Casebook hat weder den Client gestartet noch Anmeldungen, Verbindungen oder Rechte geprüft.

[Desktop-Tool 0.1.0](https://www.nuget.org/packages/CodexGui.App/0.1.0) · [Transportbibliothek 0.1.0](https://www.nuget.org/packages/CodexGui.AppServer/0.1.0) · [Aufbau am Paket-Commit](https://github.com/wieslawsoltes/CodexGui/blob/9ee551775a8e72c9543e2bad49fc64c88e34fadb/README.md)

## TextEdit

**Archiviertes Quellenprojekt · Code-Editor-Control**

Die Avalonia-Sandbox bindet ein `CodeEditorControl` ein. Im Quellcode sind Editor-Oberfläche, Textpuffer und Rendering getrennt. Das Controls-Projekt verwendet .NET 8 und Avalonia 11.3.8. Für die geprüfte ID `TextEdit.Controls` wurde im öffentlichen NuGet-Index kein Paket gefunden. Nur historischer Quellverweis; Angaben zur Leistung bei sehr großen Dokumenten wurden nicht gemessen.

[Sandbox-XAML](https://github.com/wieslawsoltes/TextEdit/blob/50cbc71da626b29080f73b9472e9d6ebb9783062/samples/TextEdit.Sandbox/MainWindow.axaml) · [CodeEditorControl](https://github.com/wieslawsoltes/TextEdit/blob/50cbc71da626b29080f73b9472e9d6ebb9783062/src/TextEdit.Controls/CodeEditorControl.cs)

## Spreadsheet

**Archiviertes NuGet · experimentelles Raster für Zeilen und Spalten**

Das Projekt zeigt ein virtualisiertes Raster auf Basis von ItemsRepeater und ListBox. `Spreadsheet` 11.0.0 deklariert MIT und nennt Avalonia sowie Avalonia.Controls.ItemsRepeater ab 11.0.0 für .NET 6, .NET 7 und .NET Standard 2.0. Nicht mit einem vollständigen Tabellenkalkulationsprogramm oder dem offiziellen DataGrid gleichsetzen. Die verlinkte Beispielansicht stammt aus dem Quellcommit des Pakets; mit Avalonia 12 nicht ausgeführt.

[Spreadsheet 11.0.0](https://www.nuget.org/packages/Spreadsheet/11.0.0) · [Beispielansicht am Paket-Commit](https://github.com/wieslawsoltes/Spreadsheet/blob/998dfa760a12bbb9c35a433d95d0abb1cfdbf5b4/samples/SpreadsheetSample.Base/MainWindow.axaml)

## VisualEditor

**Archivierter XAML-Editor · Quellverweis**

Das Desktop-Projekt für .NET 8 und Avalonia 11.3.8 trennt Design-Oberfläche, Dokumentmodell und Vorschau in einzelne Projekte. Es ist nicht der separat katalogisierte **XamlVisualEditor**. Der öffentliche Paketindex lieferte für `VisualEditor.Desktop` keinen Eintrag. Der geprüfte Quellstand enthält MIT, die Submodule und die ausführbare Vorschau wurden nicht geprüft.

[Projektaufbau](https://github.com/wieslawsoltes/VisualEditor/blob/0d9244bed883e998ce092941a5f99a9a7c52f393/README.md) · [Desktop-Projekt](https://github.com/wieslawsoltes/VisualEditor/blob/0d9244bed883e998ce092941a5f99a9a7c52f393/src/VisualEditor.Desktop/VisualEditor.Desktop.csproj)

## XamlToCSharp

**Archivierter Compiler-Prototyp · nicht XamlToCSharpGenerator**

Das Experiment erkundet, wie XamlX für Avalonia C#-Code statt IL erzeugen kann. Die .NET-8-Integration bindet Compiler-Erweiterungen aus einem eingebundenen Avalonia-Quellstand ein. Daraus folgt kein eigenständiger, für aktuelle Avalonia-Versionen getesteter Generator. Unter `XamlToCSharp.Avalonia` wurde kein öffentliches NuGet gefunden; der Verweis ist zum Lesen des Compileraufbaus gedacht.

[Compiler-Aufbau](https://github.com/wieslawsoltes/XamlToCSharp/blob/f078ed1bf08222a1bb2328f8c78f8ce1f1d0cb6b/README.md) · [Avalonia-Anbindung](https://github.com/wieslawsoltes/XamlToCSharp/blob/f078ed1bf08222a1bb2328f8c78f8ce1f1d0cb6b/src/XamlToCSharp.Avalonia/XamlToCSharp.Avalonia.csproj)

## XamlX

**Compiler-Quellenprojekt · kein Control und kein Installationshinweis**

Avalonia verwendet XamlX als XAML-Compiler. Beim Build werden XAML-Dokumente in Anweisungen zum Erzeugen und Befüllen von Objekten übersetzt. XamlX selbst ist nicht auf Avalonia festgelegt: Ein Host legt die Sprachtyp-Zuordnung und bei Bedarf Compilertransformationen fest. Die geprüfte Originalquelle richtet sich an .NET 10, .NET 8 und .NET Standard 2.0; das separate Cecil-Backend referenziert Mono.Cecil 0.11.5. MIT-Stammlizenz. Kein Paket eingebunden oder Compiler ausgeführt; die genaue Einbindung in eine konkrete Avalonia-Version muss separat geprüft werden.

[Compiler-Dokumentation](https://github.com/kekekeks/XamlX/blob/f28a1415b91e1161e78f3caeee4705ba38e4f730/README.md) · [Compiler-Projekt](https://github.com/kekekeks/XamlX/blob/f28a1415b91e1161e78f3caeee4705ba38e4f730/src/XamlX/XamlX.csproj) · [Cecil-Backend](https://github.com/kekekeks/XamlX/blob/f28a1415b91e1161e78f3caeee4705ba38e4f730/src/XamlX.IL.Cecil/XamlX.IL.Cecil.csproj)

## ProGPU

**NuGet-Vorschau · WebGPU-Rendering und Desktop-Fenster**

`ProGPU.Avalonia.Rendering` setzt bei der Darstellung an. `ProGPU.Avalonia.SilkNet` übernimmt Desktop-Fenster, Eingabe und Präsentation über Silk.NET. Es sind getrennte Pakete, keine Controls. Beide Paketfamilien veröffentlichen unter derselben jeweiligen Paket-ID eine Linie für Avalonia 11.3.20 und eine für 12.1.1. Die geprüften Vorschauen `11.3.20-preview.70` und `12.1.1-preview.70` sind für .NET 10 und deklarieren MIT. Die Linien nicht mischen. GPU, Treiber und native Paketbestandteile wurden im Casebook nicht getestet.

[Rendering für Avalonia 11](https://www.nuget.org/packages/ProGPU.Avalonia.Rendering/11.3.20-preview.70) · [Silk.NET für Avalonia 11](https://www.nuget.org/packages/ProGPU.Avalonia.SilkNet/11.3.20-preview.70) · [Rendering für Avalonia 12](https://www.nuget.org/packages/ProGPU.Avalonia.Rendering/12.1.1-preview.70) · [Silk.NET für Avalonia 12](https://www.nuget.org/packages/ProGPU.Avalonia.SilkNet/12.1.1-preview.70)


Der separat geprüfte aktuelle Repository-Stand enthält eine .NET-10-Smoke-Anwendung mit Avalonia 12.1.1 und dem voreingestellten Integrationspaket `12.1.1-preview.68`; das ist nicht der Quellnachweis für preview.70. [Smoke-Projekt](https://github.com/wieslawsoltes/ProGPU/blob/5054b4a4d57635571db0678a5d555e1cf9da7303/integration/ProGpuAvaloniaPackageSmoke/ProGpuAvaloniaPackageSmoke.csproj) · [MIT-Lizenz im Stamm](https://github.com/wieslawsoltes/ProGPU/blob/5054b4a4d57635571db0678a5d555e1cf9da7303/LICENSE)

## VelloSharp

**Archiviertes Projekt · ältere NuGet-Alpha**

Das Integrationspaket bindet den VelloSharp-Renderer an Avalonia an und hat getrennte Abhängigkeiten für die gemeinsamen Avalonia-Bausteine und den Winit-Host. `VelloSharp.Avalonia.Vello` und `VelloSharp.Avalonia.Core` sind als `0.5.0-alpha.3` für .NET 8 veröffentlicht und nennen Avalonia 11.3.6. Das Core-Manifest deklariert MIT; das Manifest des Vello-Adapters hat kein Lizenzfeld. Aus der Repository-Lizenz allein folgt keine Freigabe zur Übernahme des Pakets und seiner nativen Lieferbestandteile. Historischer Verweis, kein Test mit Avalonia 12.

[Vello-Adapter](https://www.nuget.org/packages/VelloSharp.Avalonia.Vello/0.5.0-alpha.3) · [Core-Paket](https://www.nuget.org/packages/VelloSharp.Avalonia.Core/0.5.0-alpha.3) · [Archiviertes Repository](https://github.com/wieslawsoltes/VelloSharp) · [Adapter-Quellstand](https://github.com/wieslawsoltes/VelloSharp/blob/c2df9faf8592b4032a0314bf362e58a0f9489c3c/bindings/VelloSharp.Avalonia.Vello/VelloSharp.Avalonia.Vello.csproj) · [Core-Quellstand](https://github.com/wieslawsoltes/VelloSharp/blob/c2df9faf8592b4032a0314bf362e58a0f9489c3c/bindings/VelloSharp.Avalonia.Core/VelloSharp.Avalonia.Core.csproj)

## XamlG

**NuGet-Paket · XAML-Compiler und Avalonia-Anbindung**

`XamlG.Avalonia` bündelt den XAML-zu-C#-Generator und die Avalonia-Laufzeitanbindung. Es ist kein Control. Die geprüfte Version `0.1.0` zielt auf .NET 10. Das separate Paket `XamlG.AvaloniaRuntime` verlangt wegen verwendeter privater APIs exakt Avalonia **12.1.3**. Daraus folgt keine Kompatibilität mit der Avalonia-Referenzversion 12.2.1 des Casebooks. Die beiden Paketmanifeste deklarieren MIT; ihre ausgelieferten oder transitiven Bestandteile wurden nicht zur Übernahme geprüft. Nur verlinkt; kein Paket installiert und keine Laufzeit getestet.

[XamlG.Avalonia 0.1.0](https://www.nuget.org/packages/XamlG.Avalonia/0.1.0) · [Laufzeitpaket 0.1.0](https://www.nuget.org/packages/XamlG.AvaloniaRuntime/0.1.0) · [Exakte Avalonia-Abhängigkeit im Quellcode](https://github.com/wieslawsoltes/XamlG/blob/4fd0d7f6275e4add8bfe7b62c9adb648a04ffb32/src/XamlG.AvaloniaRuntime/XamlG.AvaloniaRuntime.csproj)

## ProTranslate

**NuGet-Paket · Lokalisierung in Avalonia**

`ProTranslate.Avalonia` verbindet XAML-Oberflächen mit den Lokalisierungsfunktionen von ProTranslate. Der Adapter unterstützt Sprachwechsel zur Laufzeit und die Leserichtung der Oberfläche. Das geprüfte Paket `0.1.0` zielt auf .NET 10, deklariert MIT und nennt Avalonia 12.0.2 als Abhängigkeit. Das ist kein Kompatibilitätsnachweis für Avalonia 12.2.1. Das Casebook verlinkt den Adapter, installiert ihn aber nicht.

[NuGet-Paket 0.1.0](https://www.nuget.org/packages/ProTranslate.Avalonia/0.1.0) · [Avalonia-Adapter am Paket-Commit](https://github.com/wieslawsoltes/ProTranslate/blob/67459802956df98f2ef8d921de1ec2aaf3cfd387/src/ProTranslate.Avalonia/ProTranslate.Avalonia.csproj)

## Chrome.DevTools.Avalonia

**NuGet-Pakete · Entwicklungsdiagnostik**

CDP bietet eine Diagnoseanbindung für Avalonia. Für Avalonia 12 gibt es `Chrome.DevTools.Avalonia` als Version `0.1.0` für .NET 10; das Manifest nennt Avalonia 12.0.5. Die getrennte Vorschau für Avalonia 11, `Chrome.DevTools.Avalonia.v11` in Version `0.1.0-preview.34`, zielt ebenfalls auf .NET 10 und verlangt Avalonia ab 11.0.13, aber unter 12.0.0. Beide Manifeste deklarieren MIT. Nur ein Katalogverweis: keine Installation, keine Laufzeitprüfung und keine Empfehlung zur Aktivierung in ausgelieferten Apps.

[Avalonia-12-Paket](https://www.nuget.org/packages/Chrome.DevTools.Avalonia/0.1.0) · [Avalonia-11-Vorschau](https://www.nuget.org/packages/Chrome.DevTools.Avalonia.v11/0.1.0-preview.34) · [Repository](https://github.com/wieslawsoltes/CDP) · [Quellstand Avalonia 12](https://github.com/wieslawsoltes/CDP/blob/8c2f5837787a366e41fe0ebfce8bd794c0deb779/src/Avalonia.Diagnostics.Cdp/Avalonia.Diagnostics.Cdp.csproj) · [Quellstand Avalonia 11](https://github.com/wieslawsoltes/CDP/blob/72a7515e468304391b578946b98cc2b98d175903/src/Avalonia.Diagnostics.Cdp.v11/Avalonia.Diagnostics.Cdp.v11.csproj)

## CatML

**Historisches NuGet-Paket · Alternative XAML-Bausteine**

CatML ist ein archiviertes Experiment für alternative XAML-Bausteine in Avalonia. Das einzige im Paketindex gefundene Paket ist `11.0.0-preview8`. Sein Manifest deklariert MIT und nennt die entsprechende Avalonia-11-Vorschau als Abhängigkeit. Historischer Verweis, kein Beispiel für aktuelle Projekte und nicht mit Avalonia 12 geprüft.

[NuGet-Vorschau](https://www.nuget.org/packages/CatML/11.0.0-preview8) · [Archiviertes Repository](https://github.com/wieslawsoltes/CatML)

## MediaPlayer.Controls

**NuGet-Paket 12.2.0 · .NET 10 · Avalonia 12 · MIT laut Paketmanifest**

Das Control bettet Audio- und Videowiedergabe in eine Avalonia-Oberfläche ein. Das Paketmanifest nennt Avalonia 12.2.0 und LibVLCSharp 3.9.6; native Wiedergabe hängt vom gewählten Backend und von der Plattform ab. Nicht mit dem separat entwickelten [MediaPlayer.Avalonia](#mediaplayer-avalonia) verwechseln. Wiedergabe und native Abhängigkeiten wurden nicht geprüft.

[NuGet-Paket](https://www.nuget.org/packages/MediaPlayer.Controls/12.2.0) · [Geprüfte Projektdatei](https://github.com/wieslawsoltes/MediaPlayer/blob/ada66ae8b6fa416f02a036526f384c052493f604/src/MediaPlayer.Controls/MediaPlayer.Controls.csproj)

## ChatGPT.UI

**Historisches NuGet-Paket 1.0.0-preview.21 · .NET 7 · Avalonia 11 · MIT laut Paketmanifest**

Eine von der Community entwickelte Avalonia-Oberfläche für einen OpenAI-Client, kein offizielles OpenAI-Paket. Die veröffentlichte Vorschau verwendet .NET 7 und Avalonia 11.0.0. Der später gesichtete Projektstand verwendet bereits .NET 9 und ist nicht der Nachweis für die veröffentlichte Vorschau. Die aktuelle API-Anbindung wurde nicht getestet.

[NuGet-Paket](https://www.nuget.org/packages/ChatGPT.UI/1.0.0-preview.21) · [Spätere Projektdatei](https://github.com/wieslawsoltes/ChatGPT/blob/2fbff988695f514378b269dff082e895eead0a03/src/ChatGPT.UI/ChatGPT.UI.csproj)

## VirtualPanel

**Historisches NuGet-Paket 11.2.0 · virtuelles Scroll-Panel · MIT laut Paketmanifest**

Ein Panel für scrollbare Listen, das Einträge im sichtbaren Bereich darstellt. Das Paketmanifest von 11.2.0 verlangt Avalonia ab 11.2.0 und verweist auf einen Commit in DataBox. Das separat archivierte Repository `VirtualPanel` zeigt dagegen die ältere Avalonia-0.10.11-Linie; es ist nicht der Quellstand dieses Pakets. Nur Katalogverweis. Laufzeit, Scrollverhalten und Avalonia 12 wurden nicht geprüft.

[NuGet-Paket](https://www.nuget.org/packages/VirtualPanel/11.2.0) · [Projektdatei am Paket-Commit](https://github.com/wieslawsoltes/DataBox/blob/f0ae8fda7aecea3ba4c71814ee33feb2ac9d9575/src/VirtualPanel/VirtualPanel.csproj) · [Älteres archiviertes Projekt](https://github.com/wieslawsoltes/VirtualPanel/blob/e4c65d3ec7d94ffa7a37f5779cccb4b01d2ab245/src/VirtualPanel/VirtualPanel.csproj)

## DiskAnalyzer

**Archivierte Desktop-Anwendung · .NET 10 · Avalonia 11.2.0**

Ein Werkzeug zur Anzeige der Speicherplatzbelegung. In der Hauptansicht zeigt ein Kreisdiagramm die Belegung, und über eine Pfadleiste lässt sich zwischen Ordnern wechseln. Ansicht und Scan-Dienst liegen in getrennten Dateien. Daran lässt sich nachvollziehen, wie die Scan-Ergebnisse in die Avalonia-Oberfläche gelangen. Das Repository steht unter MIT. Historischer Verweis; die Anwendung und ihre Abhängigkeiten wurden nicht ausgeführt oder übernommen.

[Repository](https://github.com/wieslawsoltes/DiskAnalyzer) · [Hauptansicht](https://github.com/wieslawsoltes/DiskAnalyzer/blob/d97ec091d01117b6a66d0ed864409fdc68c12760/src/DiskAnalyzer/Views/MainView.axaml) · [Scan-Dienst](https://github.com/wieslawsoltes/DiskAnalyzer/blob/d97ec091d01117b6a66d0ed864409fdc68c12760/src/DiskAnalyzer/Services/DiskScanService.cs) · [Projektdatei](https://github.com/wieslawsoltes/DiskAnalyzer/blob/d97ec091d01117b6a66d0ed864409fdc68c12760/src/DiskAnalyzer/DiskAnalyzer.csproj)

## Differ

**Archivierte Desktop-Anwendung · .NET 10 · Avalonia 11.3.11**

Ein Git-Client mit getrennten Ansichten zum Vergleichen und Zusammenführen. Die Diff-Ansicht nutzt AvaloniaEdit und bietet verschiedene Vergleichs- und Darstellungsmodi. Dock.Avalonia 11.3.9 ist in der Projektdatei eingetragen. Am Quellcode lässt sich der Einbau eines Editors in eine Oberfläche mit andockbaren Ansichten nachvollziehen. Das Repository steht unter MIT. Historischer Verweis, kein geprüfter Build und keine Abhängigkeit des Casebooks.

[Repository](https://github.com/wieslawsoltes/Differ) · [Diff-Ansicht](https://github.com/wieslawsoltes/Differ/blob/befa860e7c1077eb6d7dad15532ee09859532f95/src/Differ.App/Views/Documents/DiffDocumentView.axaml) · [Projektdatei](https://github.com/wieslawsoltes/Differ/blob/befa860e7c1077eb6d7dad15532ee09859532f95/src/Differ.App/Differ.App.csproj)

## Animator

**Archivierte Desktop-Anwendung · .NET 6 · Avalonia-11-Vorschau**

Animator ist ein früher Animationseditor. Seine XAML-Ansicht zeigt Stile, Animationen und Keyframes aus den ViewModels als Baum an. Der Quellstand nutzt Avalonia 11.0.0-preview3. Er zeigt, wie man den Editorbaum von seinen Daten trennt, ist aber kein Beispiel für heutige Avalonia-Projekte. Quelllizenz MIT; Anwendung und Abhängigkeiten wurden nicht ausgeführt oder übernommen.

[Hauptansicht](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/Animator/Views/MainView.axaml) · [Animations-ViewModel](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/Animator/ViewModels/Animation/AnimationViewModel.cs) · [Projektdatei](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/Animator/Animator.csproj) · [Lizenz](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/LICENSE)

## Draw2D

**Archivierte Desktop-Anwendung · .NET 7 · Avalonia 11.0.6**

Draw2D ist ein 2D-Zeicheneditor. Das Hauptfenster bindet die Editoransicht ein; ein separates Zeichenflächenmodell hält die Formen. Die gemeinsamen Build-Einstellungen legen Avalonia 11.0.6 und SkiaSharp 2.88.6 fest. Historischer Quellverweis unter MIT; weder ein Build noch die Laufzeit oder eine Übernahme von Abhängigkeiten wurden geprüft.

[Hauptfenster](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/src/Draw2D/Views/MainWindow.axaml) · [Zeichenflächenmodell](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/src/Draw2D/ViewModels/Containers/CanvasContainer.cs) · [Build-Versionen](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/Directory.Build.props) · [Lizenz](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/LICENSE.txt)

## ProDesigner

**Software im Alpha-Stand · .NET 10 · Avalonia 12.1.3**

Ein visueller Editor für Avalonia. Die Alpha unterscheidet eine Browser-Vorschau mit ausgewählten Standardcontrols von der Projektauswertung und dem C#-Refactoring am Desktop. Das GitHub-Release enthält Desktop- und Web-Archive sowie separate Bibliothekspakete. Ein angehängtes Paket belegt keine Veröffentlichung auf NuGet.org. MIT-Quelllizenz; Build und Laufzeit wurden nicht geprüft.

[GitHub-Release](https://github.com/wieslawsoltes/ProDesigner/releases/tag/v0.4.0-alpha.1) · [Build-Versionen](https://github.com/wieslawsoltes/ProDesigner/blob/44e6fdbd361f67249754c0ea85d5648ebedf093a/Directory.Build.props) · [Funktionsgrenzen](https://github.com/wieslawsoltes/ProDesigner/blob/44e6fdbd361f67249754c0ea85d5648ebedf093a/docs/capabilities.md)

## TimelineAnimations Studio

**Archivierte Desktop-Anwendung · .NET 9 · Avalonia 11.3.12**

Ein Animationseditor mit Zeitleiste. Im Hauptfenster sieht man, wie Befehle zum Fokussieren von Bühne, Zeitleiste und Inspektor an das ViewModel angebunden sind. Der Arbeitsbereich nutzt Docking. Historischer Quellenverweis unter MIT, kein aktuelles Avalonia-Beispiel und keine geprüfte Anwendung.

[Hauptfenster](https://github.com/wieslawsoltes/TimelineAnimations/blob/f32d6f6bcfb88e162e2a78f0c8b62699ad2b96bb/src/TimelineAnimations.App/Views/MainWindow.axaml) · [Projektdatei](https://github.com/wieslawsoltes/TimelineAnimations/blob/f32d6f6bcfb88e162e2a78f0c8b62699ad2b96bb/src/TimelineAnimations.App/TimelineAnimations.App.csproj) · [Lizenz](https://github.com/wieslawsoltes/TimelineAnimations/blob/f32d6f6bcfb88e162e2a78f0c8b62699ad2b96bb/LICENSE)

## XamlPlayground

**NuGet-Pakete 0.1.0 · .NET 10 · Avalonia 12**

Ein interaktiver XAML-Editor mit Vorschau. Im dokumentierten Designmodus bearbeitet man das Layout, im Laufmodus lassen sich die Controls normal bedienen. NuGet nennt für die Editorbibliothek Avalonia ab 12.0.4 und führt die AvaloniaEdit-Minimap als separates Paket. Das Browserprojekt ist ein eigener Einstiegspunkt. Die Links sind Katalogverweise, kein Kompatibilitätsnachweis für die Avalonia-Version des Casebooks.

[Editorbibliothek auf NuGet](https://www.nuget.org/packages/XamlPlayground/0.1.0) · [Minimap auf NuGet](https://www.nuget.org/packages/XamlPlayground.AvaloniaEdit.Minimap/0.1.0) · [Paketversionen im Quellcode](https://github.com/wieslawsoltes/XamlPlayground/blob/c3e9739a226e7ec5dfc2e34a6df55822f4a186dc/Directory.Packages.props) · [Browserprojekt](https://github.com/wieslawsoltes/XamlPlayground/blob/c3e9739a226e7ec5dfc2e34a6df55822f4a186dc/src/XamlPlayground.Browser/XamlPlayground.Browser.csproj)

## Consolonia

**NuGet-Metapaket 12.1.4.21 · .NET 8 · Textoberfläche im Terminal**

Consolonia nutzt Avalonia-Layout, XAML und Datenbindung für Textoberflächen im Terminal, nicht für ein natives Desktopfenster. Der Einstieg der Gallery verwendet `StartWithConsoleLifetime`; das Metapaket bündelt mehrere Consolonia-Komponenten. Ein Terminal bietet nicht alle Darstellungs- und Eingabefunktionen eines Desktopfensters. Der Community-Fork ist kein zweiter Paketanbieter. MIT-Quelllizenz; nur als Katalogverweis, nicht im Casebook installiert oder ausgeführt.

[NuGet-Metapaket](https://www.nuget.org/packages/Consolonia/12.1.4.21) · [C#-Einstieg der Gallery](https://github.com/Consolonia/Consolonia/blob/b47a39d1a857e72b121c5a0e4b294ece6963d094/src/Consolonia.Gallery/Program.cs) · [Paketdefinition](https://github.com/Consolonia/Consolonia/blob/b47a39d1a857e72b121c5a0e4b294ece6963d094/src/Consolonia/Consolonia.csproj) · [Terminalgrenzen](https://github.com/Consolonia/Consolonia/wiki/Errors) · [MIT-Quelllizenz](https://github.com/Consolonia/Consolonia/blob/b47a39d1a857e72b121c5a0e4b294ece6963d094/LICENSE)

## DesktopNotifications.Avalonia

**Historisches NuGet-Paket 1.3.1 · Juni 2023 · native Desktop-Benachrichtigungen**

Die Bibliothek verschickt Systembenachrichtigungen, also Meldungen außerhalb des eigenen Fensters. Das veröffentlichte Paket deklariert MIT und nennt Avalonia ab 0.10.11 sowie getrennte Windows- und FreeDesktop-Adapter. Der später geprüfte Profil-Fork referenziert dagegen Avalonia 11.0.1. Das Paketmanifest enthält keinen Quellcommit; der Fork belegt nicht, woraus Paket 1.3.1 gebaut wurde. Das Original ist archiviert. Nur historischer Katalogverweis: keine Installation, kein Laufzeittest, keine bestätigte Kompatibilität mit Avalonia 11 oder 12.

[NuGet-Paket und Abhängigkeiten](https://www.nuget.org/packages/DesktopNotifications.Avalonia/1.3.1#dependencies-body-tab) · [Archiviertes Original](https://github.com/pr8x/DesktopNotifications) · [Projektdatei des späteren Forks](https://github.com/wieslawsoltes/DesktopNotifications/blob/87210913337abfa25b790e75a9f2560e7c438a42/DesktopNotifications.Avalonia/DesktopNotifications.Avalonia.csproj)

## TreeDataGrid.Controls.Avalonia

**NuGet 12.2.0 vom 23.11.2026 · .NET 8 · Avalonia 12.2.0**

Diese eigenständige Community-Paketreihe zeigt hierarchische Daten mit Spalten oder flache Tabellen. `TreeDataGrid.Core` trennt Datenquellen, Spalten, Sortierung und Auswahl von der Avalonia-Oberfläche. Das UI-Paket `TreeDataGrid.Controls.Avalonia` verwendet die Assembly `TreeDataGrid.Avalonia`; das ältere kompatible Paket `TreeDataGrid` die Assembly `Avalonia.Controls.TreeDataGrid`. Beide enthalten dieselben UI-Typen und dürfen laut Projektdokumentation nicht gleichzeitig referenziert werden. Beim Wechsel vom kompatiblen Paket lautet der Theme-Pfad `avares://TreeDataGrid.Avalonia/Themes/Fluent.axaml` statt `avares://Avalonia.Controls.TreeDataGrid/Themes/Fluent.axaml`; die C#-Namespaces und XAML-Controlnamen bleiben laut Projektdokumentation gleich. Nicht mit dem von AvaloniaUI veröffentlichten Paket `Avalonia.Controls.TreeDataGrid` verwechseln.

Die drei NuGet-Manifeste für 12.2.0 nennen denselben Quellcommit. Die beiden UI-Pakete deklarieren Avalonia 12.2.0, System.Reactive 5.0.0 und TreeDataGrid.Core 12.2.0; das Core-Paket nennt keine Paketabhängigkeiten. Die Quelllizenzen des Projekts und des ursprünglichen Upstreams sind MIT; die Manifeste enthalten kein `license`-Element. Keine Prüfung sämtlicher Lieferabhängigkeiten, keine Paketübernahme und kein eigener Laufzeittest.

[UI-Paket 12.2.0](https://www.nuget.org/packages/TreeDataGrid.Controls.Avalonia/12.2.0) · [Core-Paket 12.2.0](https://www.nuget.org/packages/TreeDataGrid.Core/12.2.0) · [Kompatibilitätspaket 12.2.0](https://www.nuget.org/packages/TreeDataGrid/12.2.0) · [Paket- und Assembly-Identitäten](https://github.com/wieslawsoltes/TreeDataGrid/blob/7bc51164fb13f496b6f17f44d4400773960c4932/docs/avalonia-package.md) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/TreeDataGrid/blob/7bc51164fb13f496b6f17f44d4400773960c4932/licence.md) · [MIT-Upstream-Lizenz](https://github.com/wieslawsoltes/TreeDataGrid/blob/7bc51164fb13f496b6f17f44d4400773960c4932/LICENSE-AVALONIA)


## ACDParser

**Archiviertes Quellenprojekt · .NET 7 · Avalonia 11.0.0-preview5**

Eine ältere C#-Anwendung zum Anzeigen von ACD-Animationsdaten. Die MainView verwendet mehrere typisierte `TreeDataTemplate`-Definitionen für Animationen, Frames und Zustände. Ein eigenes `TemplatedControl` namens `Player` übernimmt die animierten Daten über eine StyledProperty; das ControlTemplate verweist über `PART_BitmapControl` auf die Bitmap-Darstellung. Interessant als historisches Beispiel für hierarchische Daten und ControlTemplates. Achtung: Im Player-Quellcode folgt auf die Prüfung `Count >= 0` ein Zugriff auf Index 0; eine leere Frameliste ist dadurch nicht abgesichert. Das spätere ACSParser-Repository enthält auch eine ACDParser-App mit .NET 8. Die Quelle ist MIT-lizenziert; Nutzungsrechte an möglichen Animationsdaten und ausgelieferten Abhängigkeiten wurden nicht geprüft. Kein aktuelles Release, kein Paket und keine Kompatibilität mit Avalonia 12 belegt.

[Projektdatei](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/ACDParser.csproj) · [MainView](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/Views/MainView.axaml) · [Player-Template](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/Controls/Player.axaml) · [Player-C#](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/Controls/Player.axaml.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/LICENSE.txt)

## ACSParser / AcsEditor

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.0.11**

Das Repository trennt die UI-unabhängige Parserbibliothek von der Konsolenanwendung sowie den Avalonia-Programmen ACDParser und AcsEditor. Der Editor bindet den Navigationsbaum an typisierte Animationen und Frames und lädt das AnimationPlayer-Template als Style. Die Projektdatei der Parserbibliothek definiert das Paket `ACSParser` mit Versionspräfix 1.0.0 und Suffix beta.0; eine tatsächliche NuGet-Veröffentlichung ließ sich nicht belegen. Die Editor-Projektdatei enthält zusätzlich einen historischen MCP-SDK-Preview-Verweis, dessen Einsatz hier nicht getestet wurde. MIT-Quelllizenz; kein Programm, Datenformat oder Paket ausprobiert, keine Assets übernommen.

[Parser-Projektdatei](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/ACSParser/ACSParser.csproj) · [Editor-Projektdatei](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/AcsEditor/AcsEditor.csproj) · [Editor-MainView](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/AcsEditor/Views/MainView.axaml) · [App-Styles](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/AcsEditor/App.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/LICENSE.TXT)

## AnimeNet

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.0.***

Laut Portierungsleitfaden ein C#-Port von anime.js 4.1.3. Das Repository trennt die Animationsbibliothek, die Avalonia-Beispielanwendung und Headless-Tests. Die Beispiel-View AnimatableFollowCursor zeigt eine Canvas-Oberfläche, deren Code-Behind Shapes erzeugt und Pointer- sowie Größenänderungen verarbeitet. Die TimelineBasicView zeigt im C#-Code zudem aufeinanderfolgende Animationen und gemeinsame, über Labels definierte Startpositionen. Die Projektdateien verwenden eine variable Avalonia-Paketversion (`11.0.*`); damit ist keine bestimmte tatsächlich aufgelöste Version belegt. MIT-Quelllizenz, keine Vollständigkeit des Ports und keine NuGet-Veröffentlichung nachgewiesen. Keine Laufzeitprüfung oder Übernahme von Code oder Assets.

[Portierungsleitfaden](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/PORTING_GUIDE.md) · [Projektdatei der Bibliothek](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/src/AnimeNet/AnimeNet.csproj) · [Beispiel-View](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/samples/AnimeNet.Sample/AnimatableFollowCursorView.axaml) · [Code-Behind](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/samples/AnimeNet.Sample/AnimatableFollowCursorView.axaml.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/LICENSE) · [Timeline-C#](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/samples/AnimeNet.Sample/TimelineBasicView.axaml.cs)

## Avalonia Basic (BasicDemo)

**Archivierte Beispielsoftware · AGPL-3.0 · nur verlinkt**

Eine historische WYSIWYG-Editor-Anwendung mit PropertyGrid und ResizingAdorner. Die gemeinsame Build-Konfiguration nennt Avalonia 11.0.9 und das Hauptprojekt .NET 8. Die `MainView` instanziiert ihr `MainViewModel` selbst und ordnet links die Toolbox, mittig die Zeichenfläche sowie rechts den logischen Baum und den PropertyGrid an. Baum und Eigenschaftsansicht erhalten denselben gebundenen Baumzustand. Separate .NET-8-Projekte realisieren PropertyGrid und ResizingAdorner; das veranschaulicht die Struktur eines Designers, stellt aber kein geprüftes Framework-Control dar. Das Projekt steht ausdrücklich unter AGPL-3.0. Daher nur ein externer Literatur- und Softwareverweis, kein Material für das MIT-Beispielangebot. Kein Code, keine Assets oder Pakete übernommen und keine aktuelle Laufzeitkompatibilität nachgewiesen.

[Projektbeschreibung](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/README.md) · [Versionskonfiguration](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/Directory.Build.props) · [Hauptprojekt](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/AvaloniaBasicDemo/AvaloniaBasicDemo.csproj) · [AGPL-Lizenz](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/LICENSE) · [Hauptansicht (XAML)](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/AvaloniaBasicDemo/Views/MainView.axaml)

## Diagnostics Visualizer

**Quellenstand 0.1.0-alpha.17 · .NET 8 / .NET 10 · Avalonia 11.3.22**

Ein Diagnosewerkzeug für Avalonia-Anwendungen: Der Quellstand trennt Aufzeichnung, Transport, Analyse und Visualisierung. Der Avalonia-Agent referenziert die Bibliotheken für Laufzeit und Transport, der Desktop-Einstieg verwendet .NET 10. Die Instrumentierung verändert laut Projektdokumentation Ausgabekopien der Anwendung; sie ist kein rein lesender Viewer. Die Browseransicht startet laut README mit synthetischen Beispieldaten, nicht mit einer laufenden Anwendung. Für die Bibliothek `DiagnosticsVisualizer.Agent.Avalonia` war im offiziellen NuGet-Index kein Paket nachweisbar; der Versionswert stammt aus dem Quellcode, die GitHub-Release-Liste war leer. MIT-Quelllizenz, keine Instrumentierung ausgeführt und keine Abhängigkeiten installiert oder übernommen. Der dokumentierte GPU-Timing-Adapter ermittelt auf unterstützten Desktop-OpenGL-Renderpfaden die Zeitspanne zwischen zwei GPU-Zeitstempeln. Das misst weder die GPU-Auslastung noch die Latenz bis zur Bildausgabe. CPU-Zeitstempel bleiben getrennt; die Query-Verwaltung ist begrenzt und kennt eigene Zustände für noch ausstehende oder nicht verfügbare Ergebnisse. Das ist eine Quellenprüfung, keine GPU-Messung.

[Projektbeschreibung](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/README.md) · [Versionskonfiguration](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/Directory.Build.props) · [Avalonia-Agent](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Agent.Avalonia/DiagnosticsVisualizer.Agent.Avalonia.csproj) · [Desktop-Projekt](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Desktop/DiagnosticsVisualizer.Desktop.csproj) · [MIT-Lizenz](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/LICENSE) · [GPU-Messgrenzen](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/docs/gpu-timing.md) · [Ergebnismodell](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Core/GpuTimingEvent.cs) · [Query-Verwaltung](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Runtime/GpuTimestampArena.cs)

## DevToolsBannerRemover

**Archiviertes und als veraltet markiertes NuGet-Paket 11.3.6-beta.1 · .NET 8**

Historischer Verweis auf eine Erweiterung, die mit Fody beim Build in die Avalonia-Diagnoseoberfläche eingreift und ein Werbebanner ausblendet. Das veröffentlichte NuGet-Manifest nennt MIT, Avalonia 11.3.6, Fody 6.9.3 und Quellcommit `29f939e`; der spätere archivierte Repository-Stand markiert das Projekt als veraltet. Build-Eingriffe und Lizenzbedingungen der betroffenen Komponenten müssen getrennt geprüft werden. Keine Empfehlung zum Einsatz, keine Installation, keine Ausführung, kein Code übernommen. Der spätere Quellstand trennt die paketierbare Laufzeitbibliothek (.NET 8) vom Weaver-Projekt (netstandard2.0), das nicht als eigenständiges NuGet-Paket vorgesehen ist. Die Build-Konfiguration bestätigt 11.3.6-beta.1.

[NuGet-Paket](https://www.nuget.org/packages/DevToolsBannerRemover/11.3.6-beta.1) · [Historisches GitHub-Release](https://github.com/wieslawsoltes/DevToolsBannerRemover/releases/tag/v11.3.6-beta.1) · [Spätere Projektbeschreibung](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/README.md) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/LICENSE) · [Runtime-Projekt](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/DevToolsBannerRemover.Runtime/DevToolsBannerRemover.Runtime.csproj) · [Versionskonfiguration](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/Directory.Build.props) · [Weaver-Projekt](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/DevToolsBannerRemover.Fody/DevToolsBannerRemover.Fody.csproj)

## Draw

**Archiviertes Quellenprojekt · .NET 7 · Avalonia 11.0.0-preview4**

Ein kleiner Zeichenprototyp mit gemeinsamer Avalonia-Oberfläche für einen Desktop- und einen Android-Einstieg. `MainView` erzeugt eine `CanvasShape` und übergibt Pointer-Ereignisse und `DrawingContext` an sie. Die Zeichenfläche verwaltet eine Formenliste und ein aktives `LineTool`. Ein nachvollziehbarer Einstieg in Control-Rendering und Eingabeverarbeitung ohne vorgetäuschtes MVVM. Keine Stamm-Lizenzdatei im geprüften Stand; ausschließlich Quellenlink, keine Übernahme. Keine aktuelle Paketfreigabe, Laufzeit oder Plattformkompatibilität nachgewiesen.

[Desktop-Projekt](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Desktop/Draw.Desktop.csproj) · [Android-Projekt](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Android/Draw.Android.csproj) · [MainView](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Base/Views/MainView.axaml.cs) · [CanvasShape](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Base/Shapes/CanvasShape.cs) · [Versionskonfiguration](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Directory.Build.props)

## DxfMatrixSaver

**Archiviertes Quellenprojekt · .NET 9 · Avalonia 11.2.3**

Ein Desktop-Prototyp für animierte Bitmap-Darstellung. `MainWindow` enthält das `MatrixEffectControl`, das beim Anfügen an den visuellen Baum einen `DispatcherTimer` und eine `WriteableBitmap` anlegt. Die Skia-Animation liefert Pixel; das Control kopiert sie in die Bitmap und löst `InvalidateVisual()` aus. Abtrennen und Größenänderungen stoppen bzw. erneuern die Ressourcen. Der unsichere `Buffer.MemoryCopy` setzt eine zusammenhängende Pixelanordnung voraus; unterschiedliche `RowBytes` und native Laufzeit wurden nicht geprüft. Keine Stamm-Lizenzdatei, deshalb nur Quellenverweis; kein Code, Asset oder Paket übernommen.

[Desktop-Projekt](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/DxfMatrixSaver.csproj) · [Hauptfenster](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/MainWindow.axaml) · [Bitmap-Control](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/MatrixEffectControl.cs) · [Animationsmodell](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/MatrixEffect.cs)

## ExpressionCalc

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.0.10**

Ein Rechner mit XAML-Tastenraster, getrennten Ausdrucks- und Ergebnisanzeigen sowie Button- und Tastaturereignissen im Code-Behind. Der Fensterzustand hält die Ausdruckshistorie in einem Stack; die Auswertung ruft `Parser.Parse(...).Eval(...)` aus `SimpleExpressionEngine` auf. Die Engine ist als Git-Submodule und `ProjectReference` eingebunden, nicht als nachgewiesenes ausgeliefertes NuGet dieses Projekts. Nützlich zum Lesen von Layout, Ereignissen und formatierter Ergebnisanzeige; kein MVVM-Beispiel. Keine Stamm-Lizenzdatei, keine Paketfreigabe und kein Laufzeitnachweis; nur Link, keine Übernahme.

[Desktop-Projekt](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/src/ExpressionCalc/ExpressionCalc.csproj) · [Fensteraufbau](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/src/ExpressionCalc/MainWindow.axaml) · [Eingabeverarbeitung](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/src/ExpressionCalc/MainWindow.axaml.cs) · [Submodule-Verweis](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/.gitmodules)

## FastDraw2D

**Archiviertes Quellenprojekt · .NET 9 · Avalonia 11.3.1**

Eine kleine Desktop-Anwendung zur Untersuchung eigener 2D-Zeichenoperationen. Das Hauptfenster bindet ein `CachedDrawControl` ein; das Control verarbeitet Pointer-Bewegungen und Zoom und delegiert das Zeichnen an eine separate Rendering-Bibliothek. Deren `ICustomDrawOperation` verwendet eine von Avalonia bereitgestellte Skia-Lease. `HitTest` prüft die umschließende Bounds-Fläche, nicht die tatsächliche Form; `Equals` liefert stets `false`. Daraus folgt kein Nachweis eines wiederverwendeten Rendercaches. Interessant als Ausgangspunkt für die Themen benutzerdefiniertes Rendering, Koordinatentransformation und Invalidierung. Der geprüfte Stand ist archiviert, ohne GitHub-Releases; keine aktuelle Kompatibilität, keine NuGet-Veröffentlichung und kein Geschwindigkeitsvorteil nachgewiesen. MIT-Quelllizenz; kein Code, keine Assets, Pakete oder Submodule übernommen.

[Desktop-Projekt](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D/FastDraw2D.csproj) · [Hauptfenster](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D/Views/MainWindow.axaml) · [Control](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D.Rendering/CachedDrawControl.cs) · [Zeichenoperation](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D.Rendering/CachedDrawDrawOperation.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/LICENSE)

## FastSkiaSharp

**Benchmark-Quellenprojekt · .NET 10 · Avalonia 11.3.8 · SkiaSharp 3.116.0**

Ein Beispielprogramm zur Untersuchung des Renderings einer animierten CPU-Szene. Die Avalonia-View verbindet einen Slider für die Komplexität, Anzeigen für Framezeit und Bildrate sowie unterschiedliche Rendering-Pfade mit dem ViewModel. Ein Control verwendet SkiaSharp über Avalonias Skia-Lease, ein zweites direkte native Skia-Aufrufe. Auch der native Pfad bezieht `SkCanvas` aus der Avalonia-Lease, prüft das Handle und berücksichtigt `RenderScaling`; er ist kein von Avalonia unabhängiger Renderer. Die Projektdatei nennt feste Paketversionen; die Anwendung ist kein nachgewiesenes eigenständiges NuGet-Paket. Die Repository-Release-Liste war leer. Die Bezeichnung ist kein Leistungsnachweis: Es wurden weder Laufzeit, FPS noch native Interop-Kompatibilität gemessen. Die MIT-Quelllizenz allein belegt nicht die Auslieferungslizenzen der nativen Komponenten. Keine Software, Packages, Assets oder Submodule übernommen.

[Avalonia-Projekt](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/MotionMark.SkiaSharp.Avalonia.csproj) · [View](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/MainView.axaml) · [SkiaSharp-Control](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/Controls/MotionMarkSurface.cs) · [Natives Control](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/Controls/MotionMarkNativeSurface.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/LICENSE)


## Glass (Glass.Avalonia)

**Archiviertes Quellenprojekt · .NET 10 · Avalonia 11.3.12**

Eine Bibliothek für glasähnliche Fenstermaterialien. Im Beispiel setzt das Fenster in AXAML die Attached Properties von `WindowGlass`. Ein Controller verarbeitet die Einstellungen und wählt unter Windows und macOS ein natives Backend; auf anderen Systemen bleibt die Avalonia-Transparenzkonfiguration ohne natives Backend. Der Controller prüft `PlatformImpl`, aktualisiert das native Backend bei Fensteröffnung und Wechsel von `ActualThemeVariant` und entfernt beim Schließen seine Event-Handler, bevor er das Backend zurücksetzt. Der macOS-26-Transparenzhinweis setzt sowohl `LiquidGlass` als auch die passende OS-Version voraus. Auf anderen Plattformen ist das Backend ein No-op: Transparenzhinweise sind keine Garantie für natives Glas oder identische Darstellung unter Linux. Interessant für Attached Properties, Fenster-Lifecycle und plattformabhängige Darstellung. Der archivierte Quellstand enthält eine MIT-Lizenz; die GitHub-Release-Liste war am 25.12.2026 leer; bei einer früheren Prüfung lieferte der NuGet-Index für `Glass.Avalonia` HTTP 404. Native Fensterdarstellung und Auslieferungslizenzen der Abhängigkeiten wurden nicht geprüft. Keine Bibliothek, Software oder Assets übernommen.

[Bibliotheksprojekt](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/Glass.Avalonia.csproj) · [Beispielfenster](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/samples/Glass.Sample/MainWindow.axaml) · [Attached Properties](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/WindowGlass.cs) · [Fenstercontroller](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/WindowGlassController.cs) · [Backend-Auswahl](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/WindowGlassBackends.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/LICENSE)

## GridWeb

**Quellenprojekt · JavaScript-Kern 0.8.0 · .NET-Adapter 0.1.0-preview.1 · Avalonia 12.0.0**

GridWeb kombiniert einen browserbasierten Tabellenkern mit nativen WebView-Hosts. Der Avalonia-Adapter `GridWebControl` kapselt ein `NativeWebView` und stellt Styled Properties für Arbeitsmappe, Auswahl und Darstellung sowie einen asynchronen C#-Client bereit. Der Client ist erst nach Initialisierung verfügbar. Im Beispiel erzeugt die Anwendung das Control in C#, setzt es als Fensterinhalt und füllt die Tabelle nach dem Ready-Ereignis. Die .NET-Projektdateien referenzieren .NET 8, Avalonia 12.0.0 und Avalonia.Controls.WebView 12.1.0. Die Versionswerte von JavaScript-Kern und .NET-Adapter stammen aus unterschiedlichen Manifesten; der NuGet-Index für `WieslawSoltes.GridWeb.Avalonia` lieferte HTTP 404. Das ist kein Nachweis eines veröffentlichten nativen Pakets oder einer rein nativen Tabellen-Engine. MIT-Quelllizenz; keine WebView-Laufzeit, plattformbezogenen Voraussetzungen, transitive Auslieferungslizenzen oder Sicherheit geprüft. Kein Code, keine Pakete oder Assets übernommen. Loaded ist nicht gleich Browserbereitschaft: AdapterCreated, Navigation und der JavaScript-Handshake werden getrennt abgewartet. Die HostSession liest Ereignisse periodisch und beendet das Polling beim Dispose; die lokale eingebettete Hostseite erhält eine CSP und das Control blockiert fremde Navigation und neue Fenster. Diese Maßnahmen sind keine eigenständige Sicherheitsabnahme.

[JavaScript-Manifest](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/package.json) · [.NET-Versionskonfiguration](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/Directory.Build.props) · [Avalonia-Adapterprojekt](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Avalonia/GridWeb.Avalonia.csproj) · [Control](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Avalonia/GridWebControl.cs) · [Beispielanwendung](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/Samples.Avalonia/Program.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/LICENSE) · [Host-Lifecycle](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Client/HostSession.cs) · [Lokale Hostseite](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Client/LocalHostDocument.cs)

## Jailbreak

**Experimentelles Quellenprojekt · JavaScript-Manifest 0.1.0**

Ein unabhängiges Compiler- und Browser-IDE-Projekt, das C#, Avalonia-kompatibles XAML und verwalteten IL-Code in JavaScript übersetzen möchte. Das Counter-Beispiel trennt die AXAML-Oberfläche von den C#-Methoden; seine .NET-8-Projektdatei enthält keine Avalonia-NuGet-Referenz. Die Ausführung ist auf die projektinterne Runtime ausgerichtet. Interessant zum Vergleich von Compiler-, View- und Runtime-Architekturen, aber keine offizielle Avalonia-Distribution. Der eigene Statusbericht erklärt den vollständigen unveränderten Upstream-ControlCatalog ausdrücklich noch nicht für abgenommen. Das Manifest kennzeichnet die JavaScript-Version als privat; die GitHub-Release-Liste war leer und der geprüfte NuGet-Index für `Jailbreak` lieferte HTTP 404. MIT-Quelllizenz; keine Übersetzung, Debuggerfunktion, Kompatibilität, Sicherheit oder native Ausführung eigenständig geprüft. Keine Software oder Assets übernommen. Der Statusbericht bindet seine eigene Evidenz an den Audit-Input 92cfb4dd; der damals letzte erfolgreiche Workflow war ein älterer Stand, seither waren fünf Implementierungs- oder Gatepfade verändert. Die dokumentierte Zielsetzung ist daher nicht mit belegter Vollständigkeit des aktuellen Quellstands gleichzusetzen.

[Projektbeschreibung](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/README.md) · [Implementierungsstatus](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/docs/current-status.md) · [JavaScript-Manifest](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/package.json) · [Counter-Projekt](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/examples/Counter/Counter.csproj) · [Counter-View](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/examples/Counter/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/LICENSE) · [Lauf- und Nachweisgrenze](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/docs/build-and-verification.md)

## JavaScriptSharp (Playground)

**Archiviertes Quellenprojekt · .NET 10 · Avalonia 12.0.3**

Ein Experiment zur Übersetzung von JavaScript in C#. Die Avalonia-Playground-View zeigt JavaScript-Eingabe, erzeugten C#-Text und eine ProGPU-Vorschau. Compiler, Runtime und Playground sind separate Projekte. Die zentrale Paketkonfiguration nennt Avalonia 12.0.3, Acornima 1.6.2 und Roslyn 4.11.0; die Playground-Projektdatei referenziert außerdem ein benachbartes ProGPU-Quellprojekt. Das ist keine standalone einsetzbare Bibliothek oder nachgewiesene Compiler-Vollständigkeit. Die GitHub-Release-Liste war leer. Die NuGet-Indizes für `JavaScriptSharp.Compiler` und `JavaScriptSharp.Playground` lieferten HTTP 404. Achtung Namensgleichheit: Das veröffentlichte NuGet-Paket `JavaScriptSharp` 1.1.0 verweist auf ein anderes Repository (jchristn/JavaScriptSharp), nicht auf diesen Playground. MIT-Quelllizenz, keine Kompatibilitäts- oder Laufzeitprüfung und keine Fremdsoftware übernommen. Die Preview-Funktion kompiliert den erzeugten C#-Text mit Roslyn, lädt die Assembly in den laufenden Prozess und ruft Run oder Main per Reflection auf. Scheitert die Ausführung, kann die Vorschau heuristisch Zeichenoperationen erzeugen. Eine sichtbare Vorschau ist deshalb weder ein Korrektheitsnachweis noch eine Sandbox; keine unvertrauenswürdige Eingabe ausführen.

[Versionskonfiguration](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/Directory.Packages.props) · [Compilerprojekt](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Compiler/JavaScriptSharp.Compiler.csproj) · [Playground-Projekt](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Playground/JavaScriptSharp.Playground.csproj) · [Playground-View](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Playground/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/LICENSE) · [Anderes, gleichnamiges NuGet-Paket](https://www.nuget.org/packages/JavaScriptSharp/1.1.0) · [Preview-Ausführung](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Playground/MainWindow.axaml.cs) · [Compiler-Einstieg](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Compiler/Compiler.cs)

## Mario (Desktop & Editor)

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.2.2**

Ein historisches Spiel- und Level-Editor-Projekt. Die Desktop-Anwendung verbindet ein Avalonia-Fenster mit einer SkiaSharp-Zeichenfläche, trennt Update, Physik und Rendering und setzt die visuelle Aktualisierung über den UI-Dispatcher um. Der Editor baut seine Oberfläche in C# mit Menü, Zeichenfläche, Paletten und Eigenschaftenbereich auf. Interessant als Anschauungsmaterial für den Fenster-Lifecycle und eine eigene Zeichenfläche, nicht als Vorlage für eine neue Anwendung. Das Repository hat eine MIT-Quelllizenz; die GitHub-Release-Liste war leer. Rechte an Spielnamen, Levels, Grafiken und weiteren Assets sowie die Auslieferungslizenzen der Abhängigkeiten wurden nicht belegt. Keine Laufzeitprüfung, Installation oder Übernahme von Code oder Assets. Der GameLoop verwendet einen DispatcherTimer, der beim Öffnen gestartet und beim Schließen gestoppt wird; der Renderer wird beim Schließen freigegeben. Die Zeichenfläche erzeugt pro Render-Aufruf ein SKBitmap, kodiert es als PNG in einen Stream und erstellt daraus ein Avalonia-Bitmap, das an dieser Stelle nicht ausdrücklich freigegeben wird. Das ist kein nachgewiesener performanter Renderpfad. Die Editor-Testfunktion schreibt zudem einen festen temporären Dateinamen; deshalb keine Empfehlung zur Übernahme des Speicher- oder Render-Lifecycles.

[Desktop-Projekt](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Desktop/Mario.Desktop.csproj) · [Spielfenster](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Desktop/GameWindow.cs) · [Editor-Projekt](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Editor/Mario.Editor.csproj) · [Editor-Fenster](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Editor/MainWindow.cs) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/LICENSE) · [Rendering-Projekt](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/GameEngine/GameEngine.Rendering/GameEngine.Rendering.csproj)


## Metriclonia

**Archiviertes Quellenprojekt · .NET 9 · Avalonia 11.3.6**

Zwei Avalonia-Anwendungen zur Darstellung von Diagnosemetriken: Ein Producer sammelt Messwerte mit `MeterListener`, der Monitor empfängt sie über UDP und zeigt Zeitreihen an. Die AXAML-View bindet Serien, sichtbare Dauer und Trigger-Einstellungen an ein eigenes `TimelinePlotControl`, das Styled Properties und SkiaSharp-Rendering verwendet. Ein interessanter Quellverweis für Datenbindung, visuelle Zeitachsen und die Trennung von Datenerfassung und Darstellung. Die Empfangsimplementierung bindet an `IPAddress.Any` und verwendet einen begrenzten Channel mit `DropWrite`; das ist weder ein Nachweis ausschließlich lokaler Übertragung noch einer vollständigen Erfassung. Keine Empfehlung zum Start auf einem öffentlich erreichbaren Rechner. MIT-Quelllizenz; die GitHub-Release-Liste war leer. Keine Netzwerk-, Leistungs-, Sicherheits-, Laufzeit- oder Transitivlizenzprüfung und keine Fremdsoftware übernommen. Der Verlustzähler wird nur bei einem falschen Rückgabewert von TryWrite erhöht. Die .NET-9-Implementierung akzeptiert bei einem vollen DropWrite-Channel den Schreibversuch dagegen mit true und verwirft den eingehenden Wert. Aus dem Zähler lässt sich daher nicht die Zahl verlorener Messwerte ableiten; diese Aussage basiert auf Quellcode, nicht auf einem Lasttest.

[Beschreibung](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/README.md) · [Monitor-Projekt](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Metriclonia.Monitor.csproj) · [Timeline-View](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Controls/TimelineView.axaml) · [Zeichencontrol](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Visualization/TimelinePlotControl.cs) · [UDP-Empfänger](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Metrics/UdpMetricsListener.cs) · [Producer](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Diagnostics/Monitoring/AvaloniaMetricsPublisher.cs) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/LICENSE) · [DropWrite in .NET 9](https://github.com/dotnet/runtime/blob/v9.0.0/src/libraries/System.Threading.Channels/src/System/Threading/Channels/BoundedChannel.cs#L421-L428)

## MigrateToWinUI

**Quellenprojekt · Migrationswerkzeug · .NET 10**

Ein C#-/XAML-Migrationswerkzeug für den Wechsel von Avalonia oder WPF zu WinUI 3 oder Uno. Die CLI trennt Analyse, Planung, Vorschau und tatsächliche Dateiänderungen. Roslyn-Diagnosen kennzeichnen unter anderem erforderliche manuelle Entscheidungen für `DirectProperty`, Binding, Templates und Rendering. Das Avalonia-Eingabebeispiel referenziert Version 11.3.12; die CLI zielt auf .NET 10, der Analyzer auf .NET Standard 2.0 mit Roslyn 5.3.0. Der Eintrag ist ein Quellenverweis zur Bewertung von Framework-Unterschieden, keine Empfehlung zum Frameworkwechsel und keine Zusage einer vollständigen Migration. MIT-Quelllizenz; die GitHub-Release-Liste war leer. Keine Konvertierung, Ausführung oder Auslieferungslizenzprüfung durchgeführt.

[Beschreibung](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/README.md) · [CLI-Projekt](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/src/MigrateToWinUI.Cli/MigrateToWinUI.Cli.csproj) · [CLI-Befehle](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/src/MigrateToWinUI.Cli/Program.cs) · [Avalonia-Diagnosen](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/src/MigrateToWinUI.Analyzers/Rules/AvaloniaMigrationDescriptors.cs) · [Eingabeprojekt](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/samples/AvaloniaInput/AvaloniaInput.csproj) · [MIT-Lizenz](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/LICENSE)

## Paint (Avalonia)

**Archiviertes Quellenprojekt · .NET 5 · Avalonia 0.10.0**

Ein historischer Bildeditor-Prototyp mit AXAML-Menüs, KeyBindings, ReactiveUI-Commands und einem eigenen `ImagePanel`, das ein Bitmap aus seinem DataContext zeichnet. Das Projekt referenziert außerdem PanAndZoom und ImageSharp. Wichtig: Mehrere sichtbare Menüaktionen sind im ViewModel nur Platzhalter, darunter Speichern und Undo; das Menü ist kein Funktionsnachweis. Die Quelllizenz ist MIT, die GitHub-Release-Liste war leer. Historischer Verweis, kein Beispiel für aktuelle Dialog-APIs; keine Bibliothek, Icon oder Asset übernommen und keine Laufzeit-/Transitivlizenzprüfung. ImageViewModel ersetzt beim Invalidieren das vorherige Bitmap (Dispose), serialisiert das Bild über einen BMP-Stream und setzt die Zeichenbegrenzung. Dispose gibt das ImageSharp-Bild und das aktuelle Bitmap frei. Das belegt nur diese Methoden, nicht den vollständigen Lebenszyklus im Fenster.

[Projektdatei](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/Paint.csproj) · [Fenster](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/Views/MainWindow.axaml) · [ViewModel](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/ViewModels/MainWindowViewModel.cs) · [ImagePanel](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/Controls/ImagePanel.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/LICENSE.TXT) · [Bitmap-Lebenszyklus](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/ViewModels/ImageViewModel.cs)

## Painter

**Archiviertes Quellenprojekt · .NET 5 · Avalonia 0.10.0**

Ein eigenständiges, kleines Zeichenexperiment, nicht der oben beschriebene Bildeditor Paint. `PaintView` nimmt Pointer-Ereignisse entgegen und gibt sie an ein Painter-Objekt weiter. Dieses verwaltet Zeichenvorgänge, kombiniert zwei Skia-Bitmaps und präsentiert das Ergebnis über eine historische Implementierung von `ICustomDrawOperation`. Ein anschaulicher Quellverweis für die Trennung von Eingabe, Zeichenoperation und Rendering, jedoch kein aktuelles Tutorial: Die verwendete Skia-DrawingContext-API stammt aus Avalonia 0.10.0. MIT-Quelllizenz, GitHub-Release-Liste leer. Laufzeit, Ressourcenfreigabe und transitive/native Abhängigkeiten wurden nicht geprüft; kein Code oder Asset übernommen. Die beiden SKBitmaps leben im Painter-Objekt; die Zeichenoperation referenziert das Arbeitsbitmap und hat eine leere Dispose-Methode. Der Painter selbst implementiert an diesem Stand keine explizite Dispose-Methode. Daraus folgt weder eine nachgewiesene sichere Ressourcenfreigabe noch ein gemessenes Speicherleck.

[Projektdatei](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/Paint.csproj) · [PaintView](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/Views/PaintView.axaml.cs) · [Painter](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/ViewModels/Drawing/Painter.cs) · [Zeichenoperation](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/ViewModels/Drawing/SkiaBitmapCustomDrawOperation.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/LICENSE.TXT) · [Vollständiger Quellstand](https://github.com/wieslawsoltes/Painter/tree/bf5d9683042f538d301f136aa4f6bf99138ec7b0)


## PhotosSharp

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.3.9**

Eine Desktop-Fotoanwendung mit separatem Core-Projekt, CommunityToolkit.Mvvm und SQLite-Metadaten. Für Avalonia-Entwickler ist insbesondere der Einstieg interessant: `App` baut den DI-Container auf, weist dem Hauptfenster das `MainViewModel` als DataContext zu und das Fenster bindet seinen ContentControl an `Navigation.CurrentViewModel`. Der Konstruktor startet die Navigation mit dem Anmelde-ViewModel; der Settings-Command wechselt zur Einstellungsansicht. `NavigationService.Navigate` setzt die von CommunityToolkit.Mvvm erzeugte Observable Property `CurrentViewModel`; die DataTemplates in `App.axaml` wählen die zu den ViewModel-Typen passenden Views. Der Dienst und das MainViewModel sind als Singleton registriert, die Foto-/Album-/Detail-ViewModels als Transient. Die Dienste für Apple-Anmeldung, Fotos und lokale Speicherung sind getrennt registriert. Die Quelllizenz ist MIT, die GitHub-Release-Liste war leer. Historischer Architekturverweis; kein Nachweis funktionierender Anmeldung, sicherer Anmeldedatenspeicherung oder aktueller API-Kompatibilität. Kein Login, keine Netzwerkanfrage, keine Software, Abhängigkeit oder Assets übernommen.

[Avalonia-Projekt](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/PhotosSharp.Avalonia.csproj) · [Gemeinsame Zielversion](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/Directory.Build.props) · [DI und DataContext](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/App.axaml.cs) · [Fenster](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/MainWindow.axaml) · [MainViewModel](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/ViewModels/MainViewModel.cs) · [NavigationService](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/Services/NavigationService.cs) · [DataTemplates](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/App.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/LICENSE)

## ProPDF

**Quellenprojekt · Entwicklungsvorschau 0.1.0-alpha.8 · .NET 8 · Avalonia 12.1.3**

Ein gemeinsamer .NET-PDF-Kern mit UI-Adaptern unter anderem für Avalonia. Der Avalonia-Adapter enthält `PdfEditor`: Eine Styled Property für den Editor-Kontext löst den Aufbau eines `PdfWorkspace` aus, der als DataContext der Ansicht verwendet wird. Beim Entfernen aus dem Visual Tree werden Kontextbindungen und Workspace gelöst. Die Projektdatei bindet die gemeinsame Präsentationsschicht ein; die Desktop-Beispielanwendung referenziert den Adapter. `PdfView` bindet seinen Controller über eine Styled Property; beim Attach werden Invalidierungs- und Skalierungsereignisse verbunden, beim Detach gelöst und laufende Interaktion abgebrochen. Die Custom Draw Operation zeichnet die erfasste `PdfScene` mit einer Skia-Lease und gibt die Szene in `Dispose` frei. Interessant für zusammengesetzte Controls, Lebenszyklus und die Trennung von PDF-Verarbeitung und Darstellung. Die Paketversion stammt aus dem Quellmanifest; die GitHub-Release-Liste war leer, die spezifische NuGet-Galerieseite für `ProPDF.Avalonia/0.1.0-alpha.8` lieferte HTTP 404. Eigener Quellcode MIT; der optionale `ProPDF.Engine.PdfPig` deklariert jedoch `MIT AND Apache-2.0` und enthält gepinnte Apache-2.0-Kompatibilitätsquellen. Deshalb kein MIT-only-Nachweis für die Auslieferung und keine Paketübernahme. Kein Nachweis eines veröffentlichten Pakets dieser Version, einer sicheren Schwärzung, Signaturvalidierung, PDF-Konformität oder nativen Laufzeit. Keine Software, Abhängigkeiten oder Assets übernommen.

[Versionsmanifest](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/Directory.Build.props) · [Paketversionen](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/Directory.Packages.props) · [Avalonia-Adapter](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Avalonia/ProPDF.Avalonia.csproj) · [PdfEditor](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Avalonia/PdfEditor.axaml.cs) · [Desktop-Beispielprojekt](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/samples/ProPDF.Avalonia.Sample/ProPDF.Avalonia.Sample.csproj) · [PdfView](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Avalonia/PdfView.cs) · [Optionaler Adapter und Paketlizenz](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Engine.PdfPig/ProPDF.Engine.PdfPig.csproj) · [MIT-Stammlizenz](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/LICENSE)


## RichTextWeb

**Quellenprojekt · 0.5.0 · .NET 8 · Avalonia 11.3.9 / WebView 11.4.0**

Ein Rich-Text-Editor auf JavaScript-Basis mit einem C#-Adapter für `NativeWebView`. Das Desktop-Beispiel erstellt im Fenster einen WebView und startet bei `Opened` einen lokalen Assetserver auf Loopback. `AvaloniaRichTextHost.Connect` verbindet Editor-URL und Dokumentclient; bei `Closed` werden Client und Server entsorgt. Die Transportklasse registriert Nachrichten- und Navigationsereignisse, serialisiert ausgehende Nachrichten als JSON-Strings und entfernt die Handler bei Dispose. Die Navigation prüft Schema/Server und Pfad/Query gegen die konfigurierte Editor-Adresse. Der Nachrichten-Callback enthält jedoch keine eigene Herkunfts-URL; die aktuelle WebView-Adresse ist kein unabhängiger Sendernachweis. Das ist keine Abnahme einer sicheren Sandbox. Die Versionswerte stammen aus dem Manifest; GitHub listet Release v0.5.0. Die MIT-Stammlizenz deckt nicht alle Lieferbestandteile ab: Der NOTICE nennt beispielsweise den mitgelieferten PDF.js-Worker samt Assets unter Apache-2.0. Kein MIT-only-Auslieferungsnachweis, keine native Prüfung. Der NuGet-Index für RichTextWeb.Avalonia war am 25.12.2026 nicht erreichbar; die Paketverfügbarkeit bleibt unbestätigt. Keine Software oder Assets übernommen.

[Paketmanifest](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/package.json) · [Adapter-Versionen](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Directory.Build.props) · [Avalonia-Projekt](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Avalonia/RichTextWeb.Avalonia.csproj) · [Transport und Host](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Avalonia/AvaloniaRichTextHost.cs) · [Desktop-Beispiel](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Samples/AvaloniaSmoke/Program.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/LICENSE) · [Lokaler Assetserver](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Shared/LocalAssetServer.cs) · [Drittanbieter-Lizenzen](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/NOTICE)

## Scratch (Avalonia)

**Archiviertes Quellenprojekt · 0.6.0 · .NET 10 · Avalonia 11.3.12**

Ein Experiment für eine Scratch-kompatible grafische Programmierumgebung. Die konkrete App erzeugt Serializer, Runtime und Community-Dienst in `App`, übergibt sie dem `MainWindowViewModel` und weist dieses dem Fenster als DataContext zu. Das AXAML nutzt typisierte DataTemplates und CompiledBinding für die verschiedenen Editorbereiche. Separate Projekte enthalten beispielsweise Blockmodell, Serialisierung und Rendering. Damit ist das Repository ein anschaulicher Quellverweis für die Trennung von UI und Anwendungslogik, nicht ein Nachweis vollständiger Scratch-Kompatibilität. MIT-Quelllizenz, GitHub-Release-Liste leer. Historischer Stand; weder native Funktion, Fremdformat-Kompatibilität noch Assets oder transitive Lizenzen geprüft oder übernommen.

Der Fenster-Code räumt bei `Closed` die UI-Schleife und die ViewModel-Abonnements auf und bindet bei einem DataContext-Wechsel den neuen Empfänger. Ein Headless-Testprojekt ist vorhanden, aber nicht ausgeführt.

[App-Projekt](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/Scratch.App.csproj) · [Paketversionen](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/Directory.Packages.props) · [DataContext-Aufbau](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/App.axaml.cs) · [Fenster mit DataTemplates](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/MainWindow.axaml) · [Architekturplan](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/docs/scratch-avalonia-implementation-plan.md) · [MIT-Lizenz](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/LICENSE) · [Fenster-Lebenszyklus](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/MainWindow.axaml.cs) · [Headless-Testprojekt](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/tests/Scratch.HeadlessTests/Scratch.HeadlessTests.csproj)

## SimpleCad

**Archiviertes Quellenprojekt · .NET 9 · Avalonia 11.2.5**

CAD-Oberflächenexperiment mit drei Spalten: Dokumentbaum, Zeichenfläche und Ebenenpanel. `App` erstellt das `MainWindowViewModel` und weist es dem Fenster zu; die beiden Seitenpanels binden jeweils einen eigenen Teil des ViewModels. Erkenntnis: Ein gemeinsames Fenster-ViewModel kann mehrere gebundene Teilansichten koordinieren. Im geprüften Tree fehlt eine Stamm-Lizenzdatei; keine Quellcodeübernahme, keine Aussage zur Vollständigkeit des CAD-Editors oder Laufzeit.

[Projekt](https://github.com/wieslawsoltes/SimpleCad/blob/25aed3503a1f22f9ebde48a6cef68eda79651392/SimpleCad/SimpleCad.csproj) · [DataContext](https://github.com/wieslawsoltes/SimpleCad/blob/25aed3503a1f22f9ebde48a6cef68eda79651392/SimpleCad/App.axaml.cs) · [Layout](https://github.com/wieslawsoltes/SimpleCad/blob/25aed3503a1f22f9ebde48a6cef68eda79651392/SimpleCad/Views/MainWindow.axaml)


## SimpleDraw

**Archiviertes Quellenprojekt · Avalonia 11.0.0-preview1 · .NET Standard 2.0**

Zeichenanwendung mit separaten Avalonia- und Skia-Renderern. Der Avalonia-Renderer übersetzt eigene Farb-, Punkt- und Brush-Modelle in Avalonia-Typen und immutable Gradient Stops. Das ist eine Quelle für die Abgrenzung eines Zeichenmodells von der Framework-Darstellung, keine Empfehlung für die alten Preview-Pakete. MIT-Quelllizenz; keine Übernahme oder Ausführung.

[Manifest](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/SimpleDraw/SimpleDraw.csproj) · [AvaloniaRenderer](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/SimpleDraw/Renderer/AvaloniaRenderer.cs) · [SkiaRenderer](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/SimpleDraw/Skia/SkiaRenderer.cs) · [Lizenz](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/LICENSE.TXT)


## Sketchpad

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.3.10**

Historisch inspiriertes Zeichenexperiment mit getrenntem Sketchpad.Core. Das Fenster erzeugt eine Demo-Szene, baut die Display-Datei und übergibt sie dem `SketchpadViewport`. Schalter und Pointer-Ereignisse werden im Code-Behind verbunden, ein `DispatcherTimer` zählt Frames. Die AXAML bezeichnet einen Teil der Bedienelemente ausdrücklich als Stub. Anschauungsquelle für Grafikzustand und UI-Anbindung, keine vollständige CAD- oder MVVM-Referenz. MIT-Quelllizenz; kein Laufzeitnachweis.

[App-Projekt](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/src/Sketchpad.App/Sketchpad.App.csproj) · [Fenster](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/src/Sketchpad.App/MainWindow.axaml) · [Ereignisse](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/src/Sketchpad.App/MainWindow.axaml.cs) · [Lizenz](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/LICENSE)


## Skia3D

**Archiviertes Quellenprojekt · .NET 8 · Avalonia 11.3.11**

3D-orientierter Renderer auf Basis von SkiaSharp mit separater Geometrie, Szene, Rendering und Avalonia-Editor-Demo. `EditorViewportControl` sucht die `SkiaView`, trennt beim Servicewechsel den alten Viewport-Service und bindet den neuen an die Fläche. Interessant für die Trennung von Rendering-Dienst und UI-Control. Das Beispiel referenziert unter anderem Dock.Avalonia und ProDataGrid in einer Preview-Version. MIT-Quelllizenz; keine Aussage zu 3D-Performance, nativer Kompatibilität oder transitiven Auslieferungslizenzen.

[README](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/README.md) · [Beispielprojekt](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/samples/Skia3D.Sample/Skia3D.Sample.csproj) · [Viewport-Control](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/samples/Skia3D.Sample/Controls/EditorViewportControl.axaml.cs) · [Lizenz](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/LICENSE)


## SkiaNative.Avalonia

**Experimenteller Quellenstand · .NET 10 · Avalonia-Versionswert 12.0.999**

Experimentelles Rendering-Backend mit nativer C++-Skia-Anbindung. Das MeshParticles-Beispiel registriert `UseSkiaNative` im AppBuilder und konfiguriert CPU-Fallback und GPU-Ressourcenbudget. Das Paketmanifest aktiviert private Avalonia-APIs und bindet native macOS-Artefakte bedingt ein. Der Stand ist macOS-orientiert; Versionswert im Manifest ist kein Nachweis einer veröffentlichten stabilen Avalonia-Version oder eines nutzbaren Pakets. GitHub-Release-Liste leer. MIT-Quelllizenz; kein Ersatz für Avalonia.Skia empfohlen, keine Native- oder Leistungstests.

Die Projektdatei packt die macOS-arm64/-x64-Dylibs nur, wenn sie im Artefaktverzeichnis vorhanden sind, und pinnt die Avalonia-Abhängigkeiten auf den exakten Versionswert. Das Render-Testprojekt kann optional Avalonia-Quellen und Testassets einbinden. Der öffentliche NuGet-Paketindex für SkiaNative.Avalonia antwortete am 25.12.2026 mit HTTP 404; keine Aussage über frühere oder private Pakete.

[README](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/README.md) · [Versionsmanifest](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/Directory.Build.props) · [Paketprojekt](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/src/SkiaNative.Avalonia/SkiaNative.Avalonia.csproj) · [AppBuilder](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/samples/MeshParticles.SkiaNative.Avalonia/Program.cs) · [Lizenz](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/LICENSE) · [Render-Testprojekt](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/tests/SkiaNative.Avalonia.RenderTests/SkiaNative.Avalonia.RenderTests.csproj)

## SliverWidgets

**Quellenprojekt · .NET 10 · Avalonia 11.3.12**

Frameworkübergreifende Layout-Bibliothek mit frameworkneutralem Core und Avalonia-Adapter. `SliverItemsControl` implementiert `ILogicalScrollable`, reicht Scroll-Offset, Viewport und Navigation an das logische Items-Panel weiter und löst die Verbindung beim Verlassen des Visual Tree. Die Gallery zeigt native Avalonia-Controls und Bindings. Interessant für virtualisierte Listen, Grids und persistente Header. MIT-Quelllizenz; GitHub-Release-Liste leer, veröffentlichte NuGet-Version, Performance und Barrierefreiheit nicht nachgewiesen. Keine Abhängigkeit übernommen.

Das Versionsmanifest nennt 0.1.0 als Präfix. Das `SliverVirtualizingGridPanel` berechnet in `MeasureOverride` die aktuell benötigten Layoutslots, entfernt nicht benötigte Container und erzeugt fehlende über den ItemContainerGenerator. Das unterscheidet virtualisierte Items von einem Panel mit bereits vorhandenen direkten Kindern. Headless-Testprojekt vorhanden, nicht ausgeführt; der öffentliche NuGet-Index für SliverWidgets.Avalonia antwortete am 25.12.2026 mit HTTP 404.

[README](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/README.md) · [Avalonia-Projekt](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/src/SliverWidgets.Avalonia/SliverWidgets.Avalonia.csproj) · [SliverItemsControl](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/src/SliverWidgets.Avalonia/SliverItemsControl.cs) · [Gallery](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/samples/AvaloniaGallery/MainWindow.axaml) · [Lizenz](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/LICENSE) · [Versionsmanifest](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/Directory.Build.props) · [Virtuelles Grid-Panel](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/src/SliverWidgets.Avalonia/SliverVirtualizingGridPanel.cs) · [Grid-Dokumentation](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/docs/controls/sliver-grid.md) · [Headless-Testprojekt](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/tests/SliverWidgets.Avalonia.Tests/SliverWidgets.Avalonia.Tests.csproj)

## SpringAnimator

**Archiviertes Quellenprojekt · .NET 7 · Avalonia 11.0.0**

Visualisierung einer federbasierten Animation: `SpringEasing` leitet von `Easing` ab und delegiert die Fortschrittsberechnung an ein Spring-Objekt. `SpringGraph` verwendet Styled Properties für Masse, Steifigkeit, Dämpfung und Startgeschwindigkeit; Änderungen erzeugen die Graph-Punkte neu. Der geprüfte Tree enthält keine Stamm-Lizenzdatei. Nur ein historischer Quellverweis, keine Codeübernahme oder Aussage zur physikalischen Genauigkeit.

Die AXAML-Ansicht unterscheidet Graph, Style-Animation und Compositor. Der Graph berechnet aus 1000 Partitionen 1001 Punkte. `MainWindow` übernimmt geänderte Parameter in die Easing-Ressource und startet beim Attach des Borders eine Offset-Keyframe-Animation. Im geprüften Code-behind ist kein Stop-/Detach-Handler erkennbar. Das belegt keine vollständige Lebenszyklus- oder native Animationsabnahme; GitHub-Releases leer.

[Projekt](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/SpringDemo.csproj) · [SpringEasing](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/Animation/SpringEasing.cs) · [SpringGraph](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/SpringGraph.cs) · [SpringDemo/MainWindow.axaml](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/MainWindow.axaml) · [SpringDemo/MainWindow.axaml.cs](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/MainWindow.axaml.cs) · [SpringDemo/Animation/SpringSolver.cs](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/Animation/SpringSolver.cs)

## SqlExtensions

**Archivierte Desktop-App · .NET 7 · Avalonia 11.0.0**

Kleine SQLite-Lesezeichenanwendung mit Microsoft.Data.Sqlite 7.0.13. Die Framework-Initialisierung erzeugt das Hauptfenster direkt; dessen Code-behind ruft InitializeComponent auf. Eine historische Referenz für lokale Datenspeicherung, kein Nachweis für Produktionstauglichkeit. MIT-Quelllizenz; nicht ausgeführt.

Die drei Buttons binden statische Commands über `x:Static` und geben feste SQL-Texte als Parameter mit. `GetBookmarkProgram` öffnet SQLite, setzt den übergebenen Text direkt als CommandText und liest die Ergebnisse. Das ist eine historische Strukturbeobachtung, keine Empfehlung zur Übergabe beliebiger SQL-Eingaben oder ein Beleg der im README behaupteten Produktionstauglichkeit. GitHub-Releases leer.

[README.md](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/README.md) · [SqlExtensions.csproj](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/SqlExtensions.csproj) · [App.axaml.cs](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/App.axaml.cs) · [LICENSE](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/LICENSE) · [SqlExtensions/MainWindow.axaml](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/MainWindow.axaml) · [SqlExtensions/MainWindow.axaml.cs](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/MainWindow.axaml.cs) · [SqlExtensions/Sql/GetBookmarkProgram.cs](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/Sql/GetBookmarkProgram.cs)

## SvgML

**Archiviertes Quellenprojekt · Avalonia 11.3.6**

SVG-Elemente als XAML-Controls mit Styles und Keyframe-Animationen. Das Bibliotheksprojekt deklariert 11.3.6-alpha.9, die Demo referenziert dagegen 11.0.0-alpha.9; eine gemeinsame veröffentlichte Paketversion ist damit nicht belegt. README verweist auf Svg.Skia als Nachfolger. MIT-Quelllizenz, historischer Verweis, keine Paketübernahme.

Im gepinnten netstandard2.0-Bibliotheksprojekt trennt `svg.Control.cs` Measure/Arrange, Skia-CustomDraw und die inverse Punkt-/Rechtecktransformation. Der .NET-8-Demo-Paketstand ist getrennt von der Bibliotheksdeklaration zu lesen: der öffentliche NuGet-Index vom 25.12.2026 listet nur 11.0.0-alpha.1 bis alpha.8; die acht GitHub-Prereleases entsprechen diesen Versionen. Weder Alpha.9 ist dort belegt. Keine Render-, HitTest- oder Kompatibilitätsprüfung.

[README.md](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/README.md) · [SvgML.csproj](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/SvgML/SvgML.csproj) · [Demo.csproj](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/Demo/Demo.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/Demo/MainWindow.axaml) · [LICENSE.md](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/LICENSE.md) · [SvgML/Avalonia/Document Structure/svg.Control.cs](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/SvgML/Avalonia/Document%20Structure/svg.Control.cs) · [CodeGenerator/CodeGenerator.csproj](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/CodeGenerator/CodeGenerator.csproj) · [NuGet-Paket 11.0.0-alpha.8](https://www.nuget.org/packages/SvgML/11.0.0-alpha.8)

## Tessera

**Desktop-Quellenprojekt · .NET 10 · Avalonia 12.1.1 · 0.2.0-preview.1**

Terminal-Arbeitsplatz mit Docking, mehreren Fenstern und RoyalTerminal 0.5.2. MainWindow erzeugt ShellController und DockHost, setzt letzteren in DockSurface ein und bindet Kommandos an die Menüs. Quellstand für die UI-Architektur; ohne Stamm-Lizenzdatei im geprüften Tree. Keine Empfehlung zum Betrieb, keine Prüfung der SSH-, SFTP-, Schlüssel- oder Sicherheitsfunktionen.

Das Hauptfenster koordiniert asynchrones Closing und anschließendes Closed-Cleanup (Menübindung, DockHost, Fenster und Shell). Ein Headless-Testprojekt und ein Desktop-Smoke-Projekt existieren im Tree, wurden hier nicht ausgeführt. Der gesonderte MIT-Hinweis für RoyalTerminal-Kompatibilitätsdateien ist keine Stammlizenz des Projekts. GitHub-Releases leer, kein Installations- oder Betriebsnachweis.

[README.md](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/README.md) · [Directory.Build.props](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/Directory.Build.props) · [Tessera.App.csproj](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Tessera.App.csproj) · [MainWindow.axaml.cs](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Views/MainWindow.axaml.cs) · [src/Tessera.App/Services/Compatibility/README.md](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Services/Compatibility/README.md) · [src/Tessera.App/Services/Compatibility/LICENSE-RoyalTerminal](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Services/Compatibility/LICENSE-RoyalTerminal) · [tests/Tessera.App.Tests/Tessera.App.Tests.csproj](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/tests/Tessera.App.Tests/Tessera.App.Tests.csproj) · [tests/Tessera.Desktop.Smoke/Tessera.Desktop.Smoke.csproj](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/tests/Tessera.Desktop.Smoke/Tessera.Desktop.Smoke.csproj)

## TestCustomDrawing

**Archivierter Rendering-Versuch · .NET 6 · Avalonia 0.10.999 CI-Beta**

Überschreibt Control.Render und übergibt eine eigene ICustomDrawOperation an den damaligen DrawingContext. Der Renderpfad prüft auf den Skia-Kontext und zeichnet eine Ebene mit Unschärfefilter; HitTest liefert immer false. Das ist keine interaktive Zeichenfläche. Historische private beziehungsweise versionsabhängige Rendering-APIs; keine Stamm-Lizenzdatei und keine Aussage zur Kompatibilität mit aktuellen Controls.

[TestCustomDrawing.csproj](https://github.com/wieslawsoltes/TestCustomDrawing/blob/cc8e325b52b7999299f87073fd20de13503c9d57/TestCustomDrawing/TestCustomDrawing.csproj) · [CustomControl.cs](https://github.com/wieslawsoltes/TestCustomDrawing/blob/cc8e325b52b7999299f87073fd20de13503c9d57/TestCustomDrawing/Custom/CustomControl.cs) · [CustomDrawOp.cs](https://github.com/wieslawsoltes/TestCustomDrawing/blob/cc8e325b52b7999299f87073fd20de13503c9d57/TestCustomDrawing/Custom/CustomDrawOp.cs)


## TextFlow

**Archiviertes Quellenprojekt · .NET 9 · Avalonia 11.3.6**

FlowDocument-Modell, Renderer und RichTextBox-Editor. Das Beispiel-ViewModel erzeugt ein Dokument über eine Factory und bearbeitet es über ICommand; der Editor verbindet Document per TemplateBinding mit dem RichTextPresenter im ScrollViewer. Das Dokumentprojekt aktiviert unstable private Avalonia APIs; EnableAvaloniaPublicInlineHost steht standardmäßig auf false. IgnoresAccessChecksToGenerator ist als nicht weitergereichte Build-Abhängigkeit gekennzeichnet (PrivateAssets=All). Im geprüften Tree fehlt eine Stamm-Lizenzdatei. Nur historischer Quellverweis, keine Übernahme.

[README.md](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/README.md) · [TextFlow.Document.csproj](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/TextFlow.Document/TextFlow.Document.csproj) · [MainWindowViewModel.cs](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/TextFlow.Document.Sample/ViewModels/MainWindowViewModel.cs) · [Generic.axaml](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/TextFlow.Editor/Themes/Generic.axaml)

## TypedJint

**Archiviertes Quellenprojekt · .NET 10 · Avalonia 12.0.5 im Playground**

Der Playground baut seine Oberfläche direkt in C# auf und zeigt JavaScript-Quelltext, generierten C#-Code, Diagnosen und Resultate in getrennten TextBoxen. Die Bibliothek deklariert MIT im Paketmanifest; eine Stamm-Lizenzdatei wurde nicht gefunden. Der Playground startet nach dem Aufbau ausdrücklich einen Hintergrund-Download externer Bibliotheken und Typdefinitionen. Deshalb kein Offline-, Sicherheits- oder Kompatibilitätsnachweis und keine Ausführung oder Übernahme.

[README.md](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/README.md) · [TypedJint.csproj](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/src/TypedJint/TypedJint.csproj) · [TypedJint.Playground.csproj](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/samples/TypedJint.Playground/TypedJint.Playground.csproj) · [MainWindow.cs](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/samples/TypedJint.Playground/MainWindow.cs)


## VectorPaint

**Archiviertes Zeichenprogramm · .NET 6 · Avalonia 11.0.6**

Zeicheneditor mit ReactiveUI und getrenntem Drawing, DrawingEditor und MainWindowViewModel. App erzeugt den DataContext für Desktop oder SingleView-Lifetime. MainView bindet Drawing, Tools und CurrentTool an VectorCanvas; die Werkzeugleiste bindet Commands an den Editor. Damit ein anschaulicher Quellverweis für ViewModel, DataContext und eigene Zeichencontrols. MIT-Quelllizenz; keine Übernahme oder Laufzeitprüfung.

[VectorPaint.csproj](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/VectorPaint.csproj) · [App.axaml.cs](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/App.axaml.cs) · [MainView.axaml](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/Views/MainView.axaml) · [MainWindowViewModel.cs](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/ViewModels/MainWindowViewModel.cs) · [LICENSE](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/LICENSE)

## VibeGit (Ledger.App)

**Archiviertes Quellenprojekt · .NET 10 · Avalonia 11.3.11**

Die Ledger.App-Projektdatei verbindet eine Avalonia-Desktopanwendung mit separaten Git-, GitHub-, Plugin-, AI- und weiteren Projekten. Das Hauptfenster verwendet typisierte Bindings und eigene Plugin-Hosts. Interessant als historischer Quellverweis für eine erweiterbare Oberfläche, nicht als Nachweis eines sicheren GitHub- oder Modellzugriffs. MIT-Quelllizenz; keine Übernahme oder Ausführung.

[Ledger.App.csproj](https://github.com/wieslawsoltes/VibeGit/blob/5046b68b3f19dcfc4aa8aed400be541ba84b640d/ledger-avalonia/src/Ledger.App/Ledger.App.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/VibeGit/blob/5046b68b3f19dcfc4aa8aed400be541ba84b640d/ledger-avalonia/src/Ledger.App/Views/MainWindow.axaml) · [LICENSE](https://github.com/wieslawsoltes/VibeGit/blob/5046b68b3f19dcfc4aa8aed400be541ba84b640d/LICENSE)

## VibeMemory

**Archiviertes Diagnosewerkzeug · .NET 10 · Avalonia 11.3.11**

Die Bibliothek für Speicherdiagnostik besitzt eine eigene IDE-Oberfläche mit AvaloniaEdit und Dock.Avalonia 11.3.9. Im Hauptfenster sind Build-, Test-, Debugger- und Profiler-Commands gebunden. Das ist ein Quellverweis auf die Verknüpfung eines Werkzeugs mit einer komplexen Oberfläche; Heap-Snapshots, Debugger, Profiler und die behauptete API-Kompatibilität wurden nicht geprüft. MIT-Quelllizenz; keine Übernahme.

[README.md](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/README.md) · [MemoryDiagnostics.Ide.csproj](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/src/MemoryDiagnostics.Ide/MemoryDiagnostics.Ide.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/src/MemoryDiagnostics.Ide/MainWindow.axaml) · [LICENSE](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/LICENSE)

## VirtualAutomation

**Beispielquellprojekt · .NET 8 · Avalonia 11.0.10**

Das Hauptfenster kombiniert benannte Standardcontrols und einen DiagramViewer. Das eigene Control überschreibt OnCreateAutomationPeer; DiagramAutomationPeer stellt feste Diagrammelemente als virtuelle AutomationPeer-Kinder bereit. Ein anschaulicher Einstieg in die Automation-Tree-API, aber kein Nachweis funktionierender Screenreader-Navigation, vollständiger Barrierefreiheit oder Kompatibilität mit Avalonia 12. MIT-Quelllizenz; keine Übernahme.

[VirtualAutomation.csproj](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/VirtualAutomation.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/MainWindow.axaml) · [DiagramViewer.cs](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/Automation/Controls/DiagramViewer.cs) · [DiagramAutomationPeer.cs](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/Automation/Peers/DiagramAutomationPeer.cs) · [LICENSE](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/LICENSE)

## XCommander

**Archivierter Dateimanager · .NET 10 · Avalonia 11.3.11**

Zwei Dateipanels, Tabs, tastaturbasierte Navigation und Docking. Die Projektdatei verlangt .NET 10, obwohl das README .NET 8 oder neuer nennt. Das Hauptfenster verwendet typisierte DataTemplates für Panel-ViewModels, KeyBindings und Session-State-Behaviors. Lediglich ein Quellverweis auf komplexe Desktop-Navigation; Dateioperationen, Netzwerkzugriffe und Sicherheit wurden nicht praktisch geprüft. MIT-Quelllizenz; keine Übernahme oder Ausführung.

[README.md](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/README.md) · [XCommander.csproj](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/src/XCommander/XCommander.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/src/XCommander/Views/MainWindow.axaml) · [LICENSE](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/LICENSE)

## x11-wm-probe

**Linux-Diagnosewerkzeug · .NET 8 · Avalonia 12.2.0**

Das Quellprojekt untersucht das Verhalten eines X11-Window-Managers bei typischen Fensteroperationen einer Avalonia-Anwendung. Es trennt Protokollbeobachtung und eine Avalonia-Testanwendung; die Projektdatei erlaubt eine abweichende Avalonia-Version. Das Werkzeug kann den Window-Manager bewusst belasten und protokolliert auch Prozessinformationen. Nur für eine isolierte Testsession geeignet; keine Fehlerfreiheit eines Desktops, Wayland-Kompatibilität oder Eignung für produktive Sitzungen abgeleitet. Keine Stamm-Lizenzdatei festgestellt, keine Übernahme oder Ausführung.

[Dokumentation](https://github.com/kekekeks/x11-wm-probe/blob/cdfb11e6faf82b514963c8de4793018ed10d30d9/README.md) · [Projektdatei](https://github.com/kekekeks/x11-wm-probe/blob/cdfb11e6faf82b514963c8de4793018ed10d30d9/X11WmProbe.csproj)

## Ribbon (2025)

**Historisches Control-Projekt · .NET 8 · Avalonia 11.3.8**

Dieses eigenständige Menüband-Projekt bündelt Registerkarten, Befehlsgruppen und Themes. Die Gallery referenziert die Control-Bibliothek direkt im selben Projektverbund. `RibbonControl` zeigt den Templatepart-Lebenszyklus: Bei erneutem `OnApplyTemplate` werden Handler von alten Backstage-, Header- und Anpassungselementen entfernt und die neuen Templateparts über den NameScope verbunden. `SelectedContent` und sein Template werden aus dem gewählten RibbonTab bzw. Item bestimmt. Headless-Quelltests prüfen unter anderem KeyTips, Auswahl und AutomationPeers; sie wurden hier nicht ausgeführt. Die zentrale Build-Datei legt Avalonia 11.3.8 und mehrere .NET-8-Ziele fest; mobile Ziele sind optional. Nicht mit [RibbonControl](#ribboncontrol) oder [AvaloniaUIRibbon](#avaloniauiribbon) verwechseln. Das Repository ist archiviert, GitHub-Releases sind nicht vorhanden; der NuGet-Index für Ribbon.Controls meldete am 25.12.2026 HTTP 404. MIT-Quelllizenz; keine Paketübernahme, Laufzeit- oder Barrierefreiheitsabnahme.

[Build-Version](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/Directory.Build.props) · [Control-Projekt](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/src/Ribbon.Controls/Ribbon.Controls.csproj) · [Gallery-Projekt](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/samples/Ribbon.Gallery/Ribbon.Gallery.csproj) · [MIT-Lizenz](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/LICENSE) · [Control-Lebenszyklus](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/src/Ribbon.Controls/RibbonControl.cs) · [ControlTheme](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/src/Ribbon.Controls/Styles/RibbonControl.axaml) · [Headless-Quelltests](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/tests/Ribbon.Headless.Tests/RibbonControlTests.cs)

## SparseStrips (Vello.Avalonia)

**Historisches Rendering-Quellenprojekt · .NET 9 · Avalonia 11.3.8**

Der Avalonia-Adapter bindet den Vello-CPU-Renderer über getrennte .NET- und Rust-Komponenten ein. Das Desktop-Beispiel referenziert das gemeinsame Avalonia-Beispiel; die Adapter-Projektdatei zielt auf .NET 9, obwohl das README .NET 8 nennt. Der geprüfte zentrale Paketstand lautet 0.0.4-alpha.3, mit deklariertem `Apache-2.0 OR MIT`. Eine entsprechende GitHub-Release ist vorhanden; der NuGet-V3-Index für `Vello.Avalonia` antwortete am 23.12.2026 mit HTTP 404. Daher kein aktuell verfügbares NuGet-Paket versprechen. Nicht mit [VelloSharp](#vellosharp) gleichsetzen. Keine Stamm-Lizenzdatei bestätigt und keine nativen Lieferbestandteile geprüft; nur Quellverweis, keine Übernahme oder Ausführung.

[Adapter-Projekt](https://github.com/wieslawsoltes/SparseStrips/blob/922a9abd206ccb8ab680bbb19d5efbc842ab2912/dotnet/src/Vello.Avalonia/Vello.Avalonia.csproj) · [Desktop-Projekt](https://github.com/wieslawsoltes/SparseStrips/blob/922a9abd206ccb8ab680bbb19d5efbc842ab2912/dotnet/samples/Vello.Samples/Avalonia.Desktop/Vello.Samples.Avalonia.Desktop.csproj) · [Paketmetadaten](https://github.com/wieslawsoltes/SparseStrips/blob/922a9abd206ccb8ab680bbb19d5efbc842ab2912/dotnet/Directory.Build.props) · [GitHub-Release 0.0.4-alpha.3](https://github.com/wieslawsoltes/SparseStrips/releases/tag/v0.0.4-alpha.3)

## GummyCat

**.NET-Diagnosewerkzeug (NuGet-Tool) · .NET 8 · Avalonia 11.0.8**

Visualisiert Garbage-Collector-Aktivität einer .NET-Anwendung in einer Avalonia-Oberfläche mit DataGrid. Das Paket `GummyCat` 0.3.0 ist ein DotnetTool, keine Control-Bibliothek. Das Paketmanifest verweist auf den geprüften Commit im Originalrepository; dessen Projektdatei nennt noch 0.2.4, sodass allein diese Datei die veröffentlichte Paketversion nicht beweist. MIT-Lizenz im Quellrepository, kein Lizenzfeld im geprüften Paketmanifest. Nur Quellen- und Paketverweis; kein Prozess untersucht, keine Software installiert, keine Lieferbestandteile oder Assets übernommen.

[NuGet-Tool 0.3.0](https://www.nuget.org/packages/GummyCat/0.3.0) · [Projektdatei am Paketcommit](https://github.com/kevingosse/GummyCat/blob/472265d1c555c621a2b44519187e6b64a5716120/src/GummyCat/GummyCat.csproj) · [MIT-Lizenz](https://github.com/kevingosse/GummyCat/blob/472265d1c555c621a2b44519187e6b64a5716120/LICENSE)

## Wasabi Wallet

**Desktop-Anwendung · Quellverweis auf Avalonia-Architektur**

Die getrennten Projekte Fluent Desktop und Fluent enthalten Desktop-Host, Oberfläche, ReactiveUI-Anbindung, XAML-Behaviors und einen getrennten Generator. Der aktuelle geprüfte Quellstand verwendet zentral .NET 11 und Avalonia 11.3.23; die TreeDataGrid-Abhängigkeit ist separat versioniert. Die letzte gefundene GitHub-Release v2.8.5 liegt vor diesem Commit, deshalb sind die Quellen nicht als Nachweis des exakten Release-Inhalts zu verstehen. Das Originalrepository hat eine MIT-Lizenz; native und weitere Lieferbestandteile sind nicht geprüft. Nur technische Architekturquelle, keine Empfehlung zur Finanznutzung, keine Sicherheitsprüfung, keine Ausführung oder Übernahme.

[Desktop-Host](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/WalletWasabi.Fluent.Desktop/WalletWasabi.Fluent.Desktop.csproj) · [UI-Projekt](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/WalletWasabi.Fluent/WalletWasabi.Fluent.csproj) · [Zentrale Pakete](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/Directory.Packages.props) · [Zielframework](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/Directory.Build.props) · [MIT-Lizenz](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/LICENSE.md) · [Release v2.8.5](https://github.com/WalletWasabi/WalletWasabi/releases/tag/v2.8.5)

## AvalonStudio

**Historische Desktop-IDE · .NET 5 · LGPL-3.0-Quellprojekt**

AvalonStudio trennt Desktop-Host, Editor, Shell, Debugging und Erweiterungen. Das geprüfte Studio-Modul zielt auf .NET Standard 2.0 und verwendet Avalonia, ReactiveUI und Dock; der Desktop-Host verwendet .NET 5. Der Community-Fork zeigt denselben Commit wie das Original vom 21.02.2022. Die LGPL-3.0-Lizenz macht das Projekt zu einer reinen Lesequelle für dieses MIT-Casebook. Nicht mit [AvalonStudio.Shell](#avalonstudio-shell) als eigenständigem Paket verwechseln. Keine Installation oder Kompatibilität mit Avalonia 12 nachgewiesen.

[Desktop-Host](https://github.com/VitalElement/AvalonStudio/blob/2ee2adbf1772c54531f0d5b0bc96a4789d6b826f/AvalonStudio/AvalonStudio/AvalonStudio.csproj) · [Studio-Modul](https://github.com/VitalElement/AvalonStudio/blob/2ee2adbf1772c54531f0d5b0bc96a4789d6b826f/AvalonStudio/AvalonStudio.Studio/AvalonStudio.Studio.csproj) · [Quelllizenz](https://github.com/VitalElement/AvalonStudio/blob/2ee2adbf1772c54531f0d5b0bc96a4789d6b826f/LICENSE.md)

## CefNet.Avalonia

**Historisches NuGet-Paket · Chromium-Integration**

Ein Avalonia-Control für das Chromium Embedded Framework (CEF). Die geprüfte Fork-Projektdatei nutzt Avalonia 0.10.0; das deutlich spätere Paket 105.3.22248.142 vom September 2022 deklariert hingegen Avalonia ab 0.10.17 und CefNet ab derselben Paketversion. Der Fork-Commit ist nicht der nachgewiesene Paketquellstand. Die Chromium-Binärdateien sind ein eigener Lieferbestandteil; das MIT-Paketlabel belegt nicht deren vollständige Lizenz- oder Sicherheitsanforderungen. Nur historischer Verweis, keine Installationsempfehlung oder Aussage zu Avalonia 12 und aktueller Browser-Sicherheit.

[NuGet 105.3.22248.142](https://www.nuget.org/packages/CefNet.Avalonia/105.3.22248.142) · [Historisches Control-Projekt](https://github.com/kekekeks/CefNet/blob/6aec26c6e95ad8d9a97a686e0e74163936650948/CefNet.Avalonia/CefNet.Avalonia.csproj) · [Historische Demo](https://github.com/kekekeks/CefNet/blob/6aec26c6e95ad8d9a97a686e0e74163936650948/AvaloniaApp/AvaloniaApp.csproj)

## MicroCom

**NuGet-Paketfamilie · Native Interop und Build-Werkzeug · 0.11.7**

MicroCom erzeugt C#-Interop und C++-Header aus Schnittstellenbeschreibungen (IDL). Das ist kein visuelles Control. Avalonia 12.2.1 bindet im Native-Projekt eine IDL-Datei und den Roslyn-Generator ein; die zentral festgelegte Version 0.11.7 gilt auch für das Runtime-Paket. Die Generator-Referenz ist im Build-Import mit `PrivateAssets="all"` gekennzeichnet und von der Runtime getrennt. Das erklärt einen Teil der plattformnahen Framework-Architektur, ist aber keine zusätzliche Abhängigkeit für eine gewöhnliche Avalonia-App. Nur Quell- und Paketverweise; keine Installation, native Laufzeit oder Lieferkette geprüft.

[Runtime 0.11.7](https://www.nuget.org/packages/MicroCom.Runtime/0.11.7) · [Roslyn-Generator 0.11.7](https://www.nuget.org/packages/MicroCom.CodeGenerator.Roslyn/0.11.7) · [MicroCom-Quellstand](https://github.com/kekekeks/MicroCom/blob/cd2fa3c89525fbe7b46bd13f9ec8c77bd829e815/README.md) · [Avalonia Native](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Native/Avalonia.Native.csproj) · [Build-Import](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/build/MicroCOM.props) · [Paketversionen](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/Directory.Packages.props)

## ModelFlow.NET

**NuGet-Bibliothek · Version 1.0.2 · Datenvirtualisierung**

Frameworkunabhängige Bibliothek für seitenweises Nachladen von Modellen und ViewModels. Das separate Avalonia-Demo zeigt TreeDataGrid, ListBox und ComboBox mit gebundenen Daten sowie Ladezuständen. Es zielt auf .NET 9 und Avalonia 11.1.5 (TreeDataGrid 11.0.2), während das NuGet-Paket .NET Standard 2.0 und System.Reactive ab 5.0.0 deklariert. Der geprüfte Fork entspricht dem Original-Commit; die Paketveröffentlichung 2024 ist jedoch älter. MIT-Quelllizenz; Paketinhalt und Laufzeitkompatibilität mit Avalonia 12 nicht geprüft.

[NuGet 1.0.2](https://www.nuget.org/packages/ModelFlow.NET/1.0.2) · [Bibliotheksprojekt](https://github.com/ModelFlow-NET/ModelFlow/blob/b58550e859c78204b05e8f836e40726ef4f80ba9/ModelFlow/ModelFlow.csproj) · [Avalonia-Demo](https://github.com/ModelFlow-NET/ModelFlow/blob/b58550e859c78204b05e8f836e40726ef4f80ba9/ModelFlowDemo/ModelFlowDemo.csproj) · [View](https://github.com/ModelFlow-NET/ModelFlow/blob/b58550e859c78204b05e8f836e40726ef4f80ba9/ModelFlowDemo/Views/MainWindow.axaml)

## PaletteGenerator

**Archivierte Desktop-Anwendung · .NET 6 · Avalonia 0.10.18**

Erzeugt Farbpaletten aus Bildern mittels K-Means. Die View verbindet Dateiauswahl, Clusteranzahl per NumericUpDown und Farbresultate in Rechtecken. Das Projekt verwendet Material.Avalonia 2.5.1. MIT-Quelllizenz, historischer Stand; kein Nachweis für Avalonia 12 oder aktuelle Lieferabhängigkeiten. Nur Quellenverweis.

[Projekt](https://github.com/wieslawsoltes/PaletteGenerator/blob/501dd42b7a56a5016f4f77a3e65fe592e131d25a/PaletteGenerator/PaletteGenerator.csproj) · [View](https://github.com/wieslawsoltes/PaletteGenerator/blob/501dd42b7a56a5016f4f77a3e65fe592e131d25a/PaletteGenerator/MainView.axaml)

## PackageReferenceEditor

**Archivierte Anwendung · .NET 6 · Avalonia 11.0.0-preview1**

Werkzeug für MSBuild-PackageReferences in csproj- und props-Dateien. Die alte Avalonia-View verbindet Suchpfad, Ergebnisgruppen, Auswahl und Update-Commands; Basis-, Desktop- und Web-Host sind getrennt. Der Framework-Import ist eine Preview, keine aktuelle Avalonia-Version. MIT-Quelllizenz; keine Paketdateien, Quellprojekte oder Updates ausgeführt.

[Desktop-Projekt](https://github.com/wieslawsoltes/PackageReferenceEditor/blob/32822e8f0a4d0c03df877b21930fc3e5cac20cac/src/PackageReferenceEditor.Desktop/PackageReferenceEditor.Desktop.csproj) · [Avalonia-Version](https://github.com/wieslawsoltes/PackageReferenceEditor/blob/32822e8f0a4d0c03df877b21930fc3e5cac20cac/build/Avalonia.props) · [View](https://github.com/wieslawsoltes/PackageReferenceEditor/blob/32822e8f0a4d0c03df877b21930fc3e5cac20cac/src/PackageReferenceEditor.Base/Views/MainView.axaml)

## SimpleWavSplitter

**Archivierte Anwendung · .NET 6 · Avalonia 11.0.0-preview1**

Teilt Mehrkanal-WAV-Dateien in einzelne Kanäle. Die gemeinsame View zeigt Dateioperation, Fortschrittsanzeige und Abbruch; die Ereignisbehandlung sitzt im Code-behind, nicht in einem vollständigen MVVM-Beispiel. Desktop-, Konsolen- und Web-Einstiege sind getrennt. MIT-Quelllizenz, historische Referenz; keine Medien verarbeitet oder aktuelle Kompatibilität geprüft.

[Avalonia-Version](https://github.com/wieslawsoltes/SimpleWavSplitter/blob/9215ddd2c22fa390871cffb0e5ad9e31b97c5086/build/Avalonia.props) · [View](https://github.com/wieslawsoltes/SimpleWavSplitter/blob/9215ddd2c22fa390871cffb0e5ad9e31b97c5086/src/SimpleWavSplitter.Base/MainView.axaml) · [Code-behind](https://github.com/wieslawsoltes/SimpleWavSplitter/blob/9215ddd2c22fa390871cffb0e5ad9e31b97c5086/src/SimpleWavSplitter.Base/MainView.axaml.cs)

## Svg.Skia SourceGenerators

**Archiviertes Build-Werkzeug · Avalonia 0.10.0-preview5**

Historischer Roslyn-Generator für C#-Code aus SVG. Das .NET-Core-3.1-Avalonia-Demo bindet SVG als AdditionalFiles ein und referenziert den Generator als Analyzer. Die XAML-View nutzt ein statisch erzeugtes SKPicture über ein Bildobjekt. Der damalige NuGet-Demo-Verweis lautet 0.1.0-preview6; keine aktuelle Paketverfügbarkeit oder Asset-Lizenz bestätigt. MIT-Quelllizenz des Repositories, keine Übernahme.

[Avalonia-Demo](https://github.com/wieslawsoltes/SourceGenerators/blob/dc5e4129624da4dafb425ec18b28b9a54c94c2ac/samples/AvaloniaSample/AvaloniaSample.csproj) · [XAML-View](https://github.com/wieslawsoltes/SourceGenerators/blob/dc5e4129624da4dafb425ec18b28b9a54c94c2ac/samples/AvaloniaSample/MainWindow.axaml) · [Generator](https://github.com/wieslawsoltes/SourceGenerators/blob/dc5e4129624da4dafb425ec18b28b9a54c94c2ac/src/Svg.Skia.SourceGenerator/Svg.Skia.SourceGenerator.csproj)

## Artemis RGB

**Externe Anwendung · .NET 10 · Avalonia 11.3.10**

Konfigurierbare RGB-Beleuchtung für unterstützte Peripheriegeräte. Der alte Community-Fork verwendet WPF auf .NET 5; das aktuelle Original trennt plattformspezifische Hosts von gemeinsamem Avalonia-UI und ReactiveUI. Die zentralen Paketversionen sind im Original nachvollziehbar. PolyForm Noncommercial 1.0.0, nicht MIT: ausschließlich ein externer Architekturverweis, keine Code- oder Asset-Übernahme. Hardware, Plugin-Verhalten und Laufzeit nicht geprüft.

[Originalprojekt](https://github.com/Artemis-RGB/Artemis) · [UI-Projekt](https://github.com/Artemis-RGB/Artemis/blob/30eb23f302765cf643c886f7c95de9c15307f164/src/Artemis.UI/Artemis.UI.csproj) · [Paketversionen](https://github.com/Artemis-RGB/Artemis/blob/30eb23f302765cf643c886f7c95de9c15307f164/src/Directory.Packages.props) · [Lizenz](https://github.com/Artemis-RGB/Artemis/blob/30eb23f302765cf643c886f7c95de9c15307f164/LICENSE)

## Calc (PBoleander)

**Historische Beispielanwendung · .NET 6 · Avalonia 0.10.18**

Ein Taschenrechner mit XAML-Tastaturbindungen und Commands zum Eingeben von Zahlen. Das Quellprojekt verwendet auch Material.Avalonia in einer damaligen Nightly-Version. Kein aktuelles Release und keine Lizenzdatei im geprüften Original-Tree; deshalb nur ein externer Quellenverweis ohne Übernahme. Keine Ausführung oder aktuelle Kompatibilität geprüft.

[Projektdatei](https://github.com/PBoleander/Calc/blob/5787104bb53a5da1a356923bba4d7cace84e3341/Calc.csproj) · [View](https://github.com/PBoleander/Calc/blob/5787104bb53a5da1a356923bba4d7cace84e3341/Views/MainWindow.axaml)

## Caly PDF Reader

**Desktop-Anwendung · Alpha · Release 0.5.1.0 · Avalonia 12.2.1 (Quellstand)**

Ein PDF-Reader, dessen aktuelles Original .NET 10, Avalonia 12.2.1, SkiaSharp und CommunityToolkit.Mvvm verbindet. Die 3D-Ansicht liegt in einem gesonderten Avalonia-Control-Projekt. Der ältere 2024er Community-Fork war GPL-3.0-lizenziert und verwendete Avalonia 11.1.0-beta1; die MIT-Lizenz gilt für den hier verlinkten neueren Original-Quellstand. Release und späterer Quellcommit sind getrennt zu verstehen. Keine PDF-Verarbeitung, Rendering-, Plugin- oder Sicherheitsprüfung und keine Übernahme fremder Lieferbestandteile.

[Release 0.5.1.0](https://github.com/CalyPdf/CalyPdf/releases/tag/0.5.1.0) · [Core-Projekt](https://github.com/CalyPdf/CalyPdf/blob/8b33709a84bc737593e376eba34f64c47933a88a/Caly.Core/Caly.Core.csproj) · [3D-Control](https://github.com/CalyPdf/CalyPdf/blob/8b33709a84bc737593e376eba34f64c47933a88a/Caly.3d/Caly.Scene3D.Avalonia/Caly.Scene3D.Avalonia.csproj) · [Lizenz](https://github.com/CalyPdf/CalyPdf/blob/8b33709a84bc737593e376eba34f64c47933a88a/LICENSE)

## dotnet-counters-ui

**Historisches Diagnosewerkzeug · Alpha · .NET 6 · Avalonia 0.10.17**

Grafische Oberfläche zur Beobachtung von .NET-Countern. Das Beispiel verbindet einen OxyPlot-PlotView mit einem gebundenen DataGrid und einem GridSplitter. Die ursprüngliche Alpha-Veröffentlichung stammt von 2022; der zuletzt geprüfte Original-Commit von 2023 nutzt weiterhin die alte Avalonia-Version. MIT-Quelllizenz. Keine Prozessüberwachung, Installation oder Kompatibilität mit Avalonia 12 geprüft.

[Alpha-Release](https://github.com/kkokosa/dotnet-counters-ui/releases/tag/v0.1.0-alpha) · [Projekt](https://github.com/kkokosa/dotnet-counters-ui/blob/16fca237a21c9b7e0fbf00f098350c7d5ed561cd/src/dotnet-counters-ui/dotnet-counters-ui/dotnet-counters-ui.csproj) · [Graph-View](https://github.com/kkokosa/dotnet-counters-ui/blob/16fca237a21c9b7e0fbf00f098350c7d5ed561cd/src/dotnet-counters-ui/dotnet-counters-ui/Views/CounterGraph.axaml)

## dotnet-heapview

**.NET-Tool · NuGet 1.1.111 · Desktop-Heap-Analyse**

Der Desktop-Viewer zeigt verwaltete Heap-Dumps mit einem gemeinsamen Datenmodell. Das veröffentlichte Tool 1.1.111 verweist auf einen .NET-10/Avalonia-12.1.2-Quellstand; der neuere Original-Commit nutzt .NET 11 und Avalonia 12.2.1. Der alte Community-Fork nutzt .NET 7/Avalonia 11.0.2. Desktop, Web-Viewer und ein separat gepackter MCP-Server sind im Original unterschiedliche Einstiegspunkte. MIT-Quelllizenz; kein Tool installiert und keine Speicherabbilder, tatsächliche Datenflüsse oder MCP-Freigaben getestet.

[NuGet 1.1.111](https://www.nuget.org/packages/dotnet-heapview/1.1.111) · [Paket-Quellstand](https://github.com/1hub/dotnet-heapview/blob/06d803c2472e8285a50da4701ca9a6681e59852c/src/OneHub.Tools.HeapView/OneHub.Tools.HeapView.csproj) · [Neuerer Desktop-Quellstand](https://github.com/1hub/dotnet-heapview/blob/c0fd228adb83e0a95d91e48970fc6b6c28fd56fa/src/OneHub.Tools.HeapView/OneHub.Tools.HeapView.csproj) · [Gemeinsame Architektur](https://github.com/1hub/dotnet-heapview/blob/c0fd228adb83e0a95d91e48970fc6b6c28fd56fa/README.md)

## FITS-Rating-Tool

**Historische Desktop-Anwendung · Prerelease 0.1.0 · .NET 6 / Avalonia 0.10.11**

Ein Viewer für astronomische FITS-Dateien mit automatischer Bewertung und Export. Das Original und der ältere Community-Fork nutzen Avalonia, DataGrid und ReactiveUI; der geprüfte Original-Stand führt Windows-Runtimes auf. GPL-3.0: ausschließlich externer Quellenverweis, kein Code oder Asset übernommen. Keine FITS-Verarbeitung oder Kompatibilität mit Avalonia 12 geprüft.

[Original-Release](https://github.com/TheCyberBrick/FITS-Rating-Tool/releases/tag/v0.1.0) · [GUI-Projekt](https://github.com/TheCyberBrick/FITS-Rating-Tool/blob/f456d2a66f648d09de8b2a45e2bb36386331cc50/GuiApp/GuiApp.csproj) · [Lizenz](https://github.com/TheCyberBrick/FITS-Rating-Tool/blob/f456d2a66f648d09de8b2a45e2bb36386331cc50/COPYING)

## GPU Reshape

**Diagnoseanwendung · Release v0.9.0-beta2 · .NET 8 / Avalonia 11.1.1 (Quellstand)**

Das Studio eines GPU-Instrumentierungsprojekts nutzt unter anderem TreeDataGrid, AvaloniaEdit, Dock und GraphControl. Der ältere Fork nutzte .NET 5/Avalonia 0.10.22; der geprüfte Original-Stand nutzt .NET 8/Avalonia 11.1.1. Die Stamm-Lizenzdatei enthält MIT, GitHub klassifiziert das Gesamtprojekt als NOASSERTION; Lieferabhängigkeiten nicht geprüft. Nur Quelle, keine Instrumentierung oder Ausführung.

[Original-Release](https://github.com/GPUOpen-Tools/GPU-Reshape/releases/tag/v0.9.0-beta2) · [Studio-Projekt](https://github.com/GPUOpen-Tools/GPU-Reshape/blob/e1d747a5660d38dfbcad5f987c68fe2da8db2733/Source/UIX/Studio/Studio.csproj) · [Stamm-Lizenz](https://github.com/GPUOpen-Tools/GPU-Reshape/blob/e1d747a5660d38dfbcad5f987c68fe2da8db2733/License.md)

## ILSpy

**Desktop-Entwicklungswerkzeug · Release 11.3 · .NET 10 / Avalonia 12.2.1**

Der plattformübergreifende .NET-Decompiler besitzt eine Avalonia-Oberfläche mit Assembly-Baum, Suchansicht und einem Texteditor. Der Paketstand aus Release 11.3 und die neuere zentrale Paketliste enthalten Avalonia 12.2.1. MIT-Quelllizenz. Nur Quellverweis; kein Decompiler installiert, keine Assemblies analysiert, keine Plugins oder Lieferbestandteile übernommen.

[Release 11.3](https://github.com/icsharpcode/ILSpy/releases/tag/v11.3) · [Paketversionen im Release](https://github.com/icsharpcode/ILSpy/blob/v11.3/Directory.Packages.props) · [Desktop-Projekt](https://github.com/icsharpcode/ILSpy/blob/822183c2b55bc54a191725de212b3435653175ca/ILSpy/ILSpy.csproj) · [MIT-Lizenz](https://github.com/icsharpcode/ILSpy/blob/822183c2b55bc54a191725de212b3435653175ca/LICENSE)

## LightBulb

**Windows-Desktop-Anwendung · Release 2.7.3 · Avalonia 12.1.4**

Passt die Bildschirm-Gammawerte zeitabhängig an. Die Avalonia-Oberfläche umfasst Einstellungen, Hotkeys und ein Dashboard; die Plattformanbindung ist getrennt. Release 2.7.3 zielt auf .NET 10 für Windows/Avalonia 12.1.4, der neuere Original-Quellstand auf .NET 11 für Windows/Avalonia 12.2.1. Der alte Community-Fork nutzt Avalonia 11.0.9. MIT-Quelllizenz. Keine Bildschirmsteuerung, Installation oder Auslieferungsprüfung.

[Release 2.7.3](https://github.com/Tyrrrz/LightBulb/releases/tag/2.7.3) · [Release-Paketliste](https://github.com/Tyrrrz/LightBulb/blob/2.7.3/Directory.Packages.props) · [Neuerer Quellstand](https://github.com/Tyrrrz/LightBulb/blob/b75b866d37103c66e3ac9c59bc47cc7ba964b2ed/Directory.Packages.props) · [MIT-Lizenz](https://github.com/Tyrrrz/LightBulb/blob/b75b866d37103c66e3ac9c59bc47cc7ba964b2ed/License.txt)

## QuestPDF Previewer

**Historisches .NET-Tool · Quellstand 2022.6.0 · .NET 6 / Avalonia 0.10.10**

Das frühere Vorschauwerkzeug zu QuestPDF zeigt eine Avalonia-Desktop-Oberfläche für die PDF-Vorschau. Die Projektdatei definiert ein eigenständiges .NET-Tool (`questpdf-previewer`), kein einbettbares PDF-Control. Der damalige Quellstand deklariert MIT; die neuere PDF-Bibliothek QuestPDF 2026.9.2 verwendet dagegen eigene Community-/Professional-/Enterprise-Lizenzbedingungen. Historischer Quellverweis, keine Empfehlung zur Installation. Keine Paketübernahme, keine Prüfung der Lieferabhängigkeiten oder Laufzeit.

[Historisches Previewer-Projekt](https://github.com/wieslawsoltes/QuestPDF/blob/b87e8d5d4e47325d7843931ef00a394c368e810f/QuestPDF.Previewer/QuestPDF.Previewer.csproj) · [Damals deklarierte MIT-Lizenz](https://github.com/wieslawsoltes/QuestPDF/blob/b87e8d5d4e47325d7843931ef00a394c368e810f/LICENSE) · [Neuere Lizenzbedingungen](https://github.com/QuestPDF/QuestPDF/blob/051e96ce8660c966476e49d04a540dec1218035b/LICENSE.md)

## AvaloniaInside.Shell

**Historisches NuGet-Paket · 1.3.3 · .NET 8/9/10 · Avalonia 11.3.12 (nicht weiterentwickelt)**

Die Bibliothek organisiert Seiten über `ShellView`, `Host`, `Route` und ein URI-basiertes `INavigator`-Interface. Das Beispiel zeigt gruppierte Tabs, modale Routen und ein größenabhängiges Seitenmenü im XAML. Der ältere Community-Fork 1.0.0 nutzte .NET 6/Avalonia 11.0.0. Das veröffentlichte MIT-Paket 1.3.3 nennt Avalonia, Avalonia.Diagnostics und FluentTheme 11.3.12 als Abhängigkeiten; der zugehörige Quellstand nutzt ausdrücklich instabile private Avalonia-APIs. Die Maintainer haben die Weiterentwicklung eingestellt und empfehlen die nativen Navigationscontrols von Avalonia 12, darunter `ContentPage`, `NavigationPage`, `TabbedPage` und `DrawerPage`. Für bestehende Anwendungen ist das ein historischer Migrations- und Architekturverweis, keine Empfehlung zur Neuinstallation. Keine Laufzeit-, Avalonia-12-Kompatibilitäts- oder Lieferlizenzprüfung, keine Übernahme.

[NuGet 1.3.3](https://www.nuget.org/packages/AvaloniaInside.Shell/1.3.3) · [Paket-Quellprojekt](https://github.com/AvaloniaInside/Shell/blob/cbcd48cddb2fc16ff13b00ee2db01296fcc14c33/src/AvaloniaInside.Shell/AvaloniaInside.Shell.csproj) · [Beispiel-View](https://github.com/AvaloniaInside/Shell/blob/e8556b030e981bef47533ecf66b9b3b9cdd7559d/src/Example/ShellExample/ShellExample/Views/MainView.axaml) · [Einstellung und Migration](https://github.com/AvaloniaInside/Shell/blob/e8556b030e981bef47533ecf66b9b3b9cdd7559d/README.md) · [Native Navigation in Avalonia](https://github.com/AvaloniaUI/Avalonia/pull/20794)

## SourceGit

**Eigenständige Desktop-Software · Release 2026.26 · .NET 10 / Avalonia 11.3.22**

Git-Client für Windows, macOS und Linux. Das auf den Release-Commit geprüfte `CommitDetail.axaml` zeigt typisierte Bindings, die Aufteilung von Commitinformationen und Änderungen sowie eine begrenzte Änderungsliste. Der ältere Community-Fork 8.4 verwendet .NET 8 und Avalonia 11.0.10. Das Original weist MIT im Quellrepository aus und bindet im Release zusätzliche Komponenten ein, darunter AvaloniaEdit und Provider-SDKs. Bei der Quellensichtung wurden weder Fremdsoftware gestartet noch Lieferabhängigkeiten, Assets, Netzverkehr oder Avalonia-12-Kompatibilität geprüft. Kein NuGet-Control und keine Übernahme.

[Release 2026.26](https://github.com/sourcegit-org/sourcegit/releases/tag/v2026.26) · [Geprüfte Projektdatei](https://github.com/sourcegit-org/sourcegit/blob/50d7101d461be04c6871f8fbe9a2ed53c7633689/src/SourceGit.csproj) · [Commit-Detailansicht](https://github.com/sourcegit-org/sourcegit/blob/50d7101d461be04c6871f8fbe9a2ed53c7633689/src/Views/CommitDetail.axaml) · [MIT-Lizenz](https://github.com/sourcegit-org/sourcegit/blob/50d7101d461be04c6871f8fbe9a2ed53c7633689/LICENSE)

## Syndiesis

**Eigenständige Desktop-Software · Release 1.2.3 (2025) · .NET 9 / Avalonia 11.3.0**

Visualisiert C#- und Visual-Basic-Syntax sowie semantische Informationen mit Roslyn 4.14.0 und einem AvaloniaEdit-basierten Codeeditor. Die Hauptansicht zeigt die Verbindung aus CodeEditor, GridSplitter und Analysebereich. Der ältere Fork 1.1.0 nutzte .NET 8/Avalonia 11.0.10 und Roslyn 4.9.2. In beiden Quellständen liegt eine MIT-Lizenz vor. Historischer Architektur- und UI-Quellenverweis, kein einbettbares NuGet-Control; kein Nachweis aktueller Wartung, Avalonia-12-Kompatibilität, Laufzeit oder Lieferlizenzprüfung. Keine Übernahme.

[Release 1.2.3](https://github.com/Rekkonnect/Syndiesis/releases/tag/v1.2.3) · [Geprüfte Projektdatei](https://github.com/Rekkonnect/Syndiesis/blob/41236a7bef017a3a464d87a5fa16f060083b87a1/Syndiesis/Syndiesis.csproj) · [Hauptansicht](https://github.com/Rekkonnect/Syndiesis/blob/41236a7bef017a3a464d87a5fa16f060083b87a1/Syndiesis/Views/MainView.axaml) · [MIT-Lizenz](https://github.com/Rekkonnect/Syndiesis/blob/41236a7bef017a3a464d87a5fa16f060083b87a1/LICENSE)

## PrintingTools

**NuGets · 0.1.0-alpha.1 (Vorabversion) · .NET 10 / Avalonia 11.3.6**

Drucken und Vorschau getrennt vom anbieterspezifischen Drucksystem: `PrintingTools` verdrahtet die Plattformadapter, `PrintingTools.UI` bietet Seiteneinrichtung und Vorschaufenster. Im geprüften XAML sind Seitennavigation, Druckerauswahl, PDF-Export und Druckaktion getrennt. Das Release umfasst zusätzliche Plattformpakete für Windows, macOS und Linux; das Quellrepository weist MIT aus. Beide NuGet-IDs sind in der angegebenen Version bestätigt. Kein Druckauftrag, keine native Plattform-, Avalonia-12-Kompatibilitäts- oder Lieferlizenzprüfung; keine Übernahme.

[NuGet PrintingTools](https://www.nuget.org/packages/PrintingTools/0.1.0-alpha.1) · [NuGet UI](https://www.nuget.org/packages/PrintingTools.UI/0.1.0-alpha.1) · [Release](https://github.com/wieslawsoltes/PrintingTools/releases/tag/v0.1.0-alpha.1) · [Vorschaufenster](https://github.com/wieslawsoltes/PrintingTools/blob/c96de6e424974d65a8c0037d71137f31582dbd56/src/PrintingTools.UI/Controls/PrintPreviewWindow.axaml) · [Versionen](https://github.com/wieslawsoltes/PrintingTools/blob/c96de6e424974d65a8c0037d71137f31582dbd56/Directory.Packages.props) · [MIT-Lizenz](https://github.com/wieslawsoltes/PrintingTools/blob/c96de6e424974d65a8c0037d71137f31582dbd56/LICENSE)

## NativeMessageBox

**NuGet-Paket · 12.0.0 · .NET 8 Wrapper / Avalonia 12.0.0 Beispiel (.NET 10)**

Verwalteter .NET-Wrapper für native Meldungsdialoge, keine reine Avalonia-Control-Bibliothek. Im geprüften Beispiel bindet ein Button `ShowNativeDialogCommand`; die native Implementierung und Host-Integration sind gesonderte Schichten. Release-Asset und offizieller NuGet-Versionsindex bestätigen 12.0.0; Quelllizenz MIT. Das Paket enthält bzw. verwendet plattformspezifische native Bibliotheken. Deren Laufzeit, Lieferbestandteile und Plattformunterstützung wurden nicht geprüft; keine Übernahme.

[NuGet 12.0.0](https://www.nuget.org/packages/NativeMessageBox/12.0.0) · [Release](https://github.com/wieslawsoltes/NativeMessageBox/releases/tag/v12.0.0) · [Wrapper-Projekt](https://github.com/wieslawsoltes/NativeMessageBox/blob/9dad4fa659b8a11b39bcc2c5f33fb94f98a790ee/src/dotnet/NativeMessageBox/NativeMessageBox.csproj) · [Beispielansicht](https://github.com/wieslawsoltes/NativeMessageBox/blob/9dad4fa659b8a11b39bcc2c5f33fb94f98a790ee/samples/CrossPlatformSample/NativeMessageBox.CrossPlatformSample/Views/MainView.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/NativeMessageBox/blob/9dad4fa659b8a11b39bcc2c5f33fb94f98a790ee/LICENSE)

## ProEdit

**NuGets · 0.1.0 · .NET 10 / Avalonia 12.0.5**

Modulare Dokumentbearbeitung mit Layout-/Rendering-Schicht und Avalonia-Controls. Das geprüfte Beispiel zeigt `ProEditDocumentViewer` und `ProEditDocumentEditor`, Bindings für Dokumente, Zoom und Read-only-Zustand. `FlowDocumentView` besitzt unter anderem Styled Properties für Dokument und Zoom. Zwei konkrete Avalonia-NuGets sind auf NuGet bestätigt; der Release-Quellstand unterscheidet sich vom späteren Main-Commit. MIT im Quellrepository, externe Teilprojekte und transitive Lieferbestandteile nicht auditiert. Keine Aussage zu Laufzeit, Formatkompatibilität, Kollaboration, Druck oder Sicherheit; keine Übernahme.

[NuGet Viewer/Editor](https://www.nuget.org/packages/ProEdit.Controls.Skia.Avalonia/0.1.0) · [NuGet FlowDocument](https://www.nuget.org/packages/ProEdit.FlowDocument.Avalonia/0.1.0) · [Release](https://github.com/wieslawsoltes/ProEdit/releases/tag/v0.1.0) · [Beispielansicht](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/samples/ProEdit.Controls.Skia.Avalonia.Sample/MainWindow.axaml) · [FlowDocumentView](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/src/ProEdit.FlowDocument.Avalonia/FlowDocumentView.cs) · [Versionen](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/Directory.Packages.props) · [MIT-Lizenz](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/LICENSE)

## LineEditor

**Historische eigenständige Beispielsoftware · archiviert, 2021 · .NET 5 / Avalonia 0.10.0**

Quellenprojekt für einen einfachen Linieneditor mit getrennten WPF- und Avalonia-Hosts und gemeinsamem CanvasViewModel. Das historische XAML bindet die Formenliste und die Eigenschaften der Auswahl, etwa Koordinaten und Strichstärke. MIT im Quellstand; unter dem Projektidentifikator `LineEditor.Avalonia` kein NuGet-Versionsindex gefunden, keine GitHub-Releases. Kein aktuelles Control und keine Empfehlung zur Neuinstallation; keine Laufzeit-/Lieferlizenzprüfung und keine Übernahme.

[Projektdatei](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LineEditor.Avalonia/LineEditor.Avalonia.csproj) · [Ansicht](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LineEditor.Avalonia/MainWindow.xaml) · [CanvasViewModel](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LineEditor/ViewModels/CanvasViewModel.cs) · [MIT-Lizenz](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LICENSE.TXT)

## SomeCharts

**Historisches Bibliotheks-Quellenprojekt · 2022 · .NET 6 / Avalonia 0.10.12**

Älterer Chart-Renderer mit einer Avalonia-Anbindung; `AvaloniaGlChartsCanvas` verbindet den Canvas mit einem OpenGL-Backend und der UI-Steuerung. Quell-README warnt, dass der Deferred Renderer defekt ist. Das Projekt verwendet historische Vorab-Abhängigkeiten; MIT im Quellrepository, keine GitHub-Releases und kein NuGet-Versionsindex unter `SomeChartsUiAvalonia` gefunden. Keine aktuelle Wartungszusage, keine Laufzeit- oder Lieferlizenzprüfung, keine Übernahme.

[Quellprojekt](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/SomeChartsUiAvalonia/SomeChartsUiAvalonia.csproj) · [OpenGL-Canvas](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/SomeChartsUiAvalonia/src/controls/opengl/AvaloniaGlChartsCanvas.cs) · [README](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/README.md) · [MIT-Lizenz](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/LICENSE)


## ColorBlender

**Historisches NuGet-Paket · 0.2.0 · archiviert**

Palette erstellen und Farben kombinieren: Das historische Avalonia-Sample verwendet das eigene `ColorBlender`-Control. Die veröffentlichte Paketversion `Avalonia.Controls.ColorBlender` 0.2.0 deklariert Avalonia 0.7.0; der deutlich spätere archivierte Quellstand verwendet 11.0.0-preview1. MIT-Quelllizenz, kein SPDX-Lizenzausdruck im geprüften Paketmanifest. Paket und Quellstand sind deshalb getrennte Referenzen, keine Aussage zur Kompatibilität mit Avalonia 12. Keine Übernahme oder Laufzeitprüfung.

[NuGet 0.2.0](https://www.nuget.org/packages/Avalonia.Controls.ColorBlender/0.2.0) · [Beispiel-XAML](https://github.com/wieslawsoltes/ColorBlender/blob/b96ca46caa7c4888bcc5be983ccdd45e352eab5e/samples/ColorBlenderAvalonia/MainWindow.axaml) · [Quell-Paketstand](https://github.com/wieslawsoltes/ColorBlender/blob/b96ca46caa7c4888bcc5be983ccdd45e352eab5e/build/Avalonia.props) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/ColorBlender/blob/b96ca46caa7c4888bcc5be983ccdd45e352eab5e/LICENSE.TXT)


## ReactiveGenerator

**NuGet-Entwicklungswerkzeug · 0.12.0 · Avalonia-Beispiel 11.2.2/.NET 9**

Roslyn Source Generator für Property-Change-Benachrichtigungen mit INotifyPropertyChanged beziehungsweise ReactiveUI; kein UI-Control. Das Avalonia-Sample zeigt die erzeugten Properties mit Binding. Release 0.12.0 und Original-Quellstand stimmen überein; das Paket deklariert MIT. C#-Sprachversion und Generator-/IDE-Kompatibilität vor Anwendung prüfen. Keine Installation oder Lieferlizenzprüfung.

[NuGet 0.12.0](https://www.nuget.org/packages/ReactiveGenerator/0.12.0) · [Release](https://github.com/wieslawsoltes/ReactiveGenerator/releases/tag/0.12.0) · [Beispielprojekt](https://github.com/wieslawsoltes/ReactiveGenerator/blob/201aa265166865f94d410f6af2e67029ce57ef2d/ReactiveGeneratorDemo/ReactiveGeneratorDemo.csproj) · [Beispiel-XAML](https://github.com/wieslawsoltes/ReactiveGenerator/blob/201aa265166865f94d410f6af2e67029ce57ef2d/ReactiveGeneratorDemo/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/ReactiveGenerator/blob/201aa265166865f94d410f6af2e67029ce57ef2d/LICENSE.TXT)


## ReactiveHistory

**Historisches NuGet-Paket · 0.10.7 · archiviert**

Reaktiver Undo/Redo-Verlauf für .NET. Das Release 0.10.7 (2021) deklariert System.Reactive 5.0.0, das damalige UI-Beispiel Avalonia 0.10.7. Der neuere archivierte Branch zeigt ein .NET-6-Sample mit Avalonia 11.0.0-preview1. Quell- und Paketlizenz MIT; es handelt sich um eine Zustandsbibliothek, kein Avalonia-Control. Historischer Architekturverweis, nicht als aktuell oder kompatibel garantiert.

[NuGet 0.10.7](https://www.nuget.org/packages/ReactiveHistory/0.10.7) · [Release](https://github.com/wieslawsoltes/ReactiveHistory/releases/tag/0.10.7) · [Release-Avalonia-Version](https://github.com/wieslawsoltes/ReactiveHistory/blob/7414905f13684cca76bbc619e605c2ba6c3b279f/build/Avalonia.props) · [Spätere Beispiel-View](https://github.com/wieslawsoltes/ReactiveHistory/blob/5328d70aff0ca332a88803d37be4efb381082074/samples/ReactiveHistorySample.Base/Views/MainView.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/ReactiveHistory/blob/5328d70aff0ca332a88803d37be4efb381082074/LICENSE.TXT)


## TypefaceUtil

**Schriftwerkzeuge · Release 11.2.0 · .NET 8 / Avalonia 11.2.0**

OpenType-Schriftinformationen und grafische Inspektion über eine Avalonia-Desktop-Oberfläche mit Skia. `TypefaceUtil.OpenType` 11.2.0 ist die separate MIT-Bibliothek; der GitHub-Release enthält daneben eigenständige Desktop-Archive. Späterer Default-Branch und Release sind unterschiedliche Commits, beide UI-Projektstände verwenden Avalonia 11.2.0. Keine Ausführung, Paketübernahme oder Font-/Asset-Lizenzprüfung.

[NuGet OpenType 11.2.0](https://www.nuget.org/packages/TypefaceUtil.OpenType/11.2.0) · [Release und Desktop-Archive](https://github.com/wieslawsoltes/TypefaceUtil/releases/tag/11.2.0) · [Release-UI-Projekt](https://github.com/wieslawsoltes/TypefaceUtil/blob/57afe38aa262dd7e348a7f17113e0fd158fc620b/src/TypefaceUtilAvalonia.Base/TypefaceUtilAvalonia.Base.csproj) · [Spätere Beispiel-View](https://github.com/wieslawsoltes/TypefaceUtil/blob/10b646285e7d26e55e63e6f33d4de1fac870c36d/src/TypefaceUtilAvalonia.Base/Views/MainView.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/TypefaceUtil/blob/10b646285e7d26e55e63e6f33d4de1fac870c36d/LICENSE.TXT)


## dxfinspect

**Archivierte Desktop-Anwendung · Release 0.1.0 · .NET 9 / Avalonia 11.2.3**

DXF-Dateiinspektion mit Baumansicht und eigener Darstellung. Release und späterer archivierter Branch verwenden Avalonia 11.2.3 und TreeDataGrid 11.1.0; Release bietet eigenständige Desktop-Archive, keine Behauptung eines NuGet-Controls. MIT-Quelllizenz. Keine DXF-Ausführung, Lieferprüfung oder Übernahme von Code.

[Release 0.1.0](https://github.com/wieslawsoltes/dxfinspect/releases/tag/0.1.0) · [Release-Paketliste](https://github.com/wieslawsoltes/dxfinspect/blob/0dd36cf2408d36f8e138539527e5553af6b93f13/Directory.Packages.props) · [UI-Quelle](https://github.com/wieslawsoltes/dxfinspect/blob/116ac8b534fe977d38563e8bf4b6be6ab9a0cbe0/src/dxfInspect/Views/DxfMainView.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/dxfinspect/blob/116ac8b534fe977d38563e8bf4b6be6ab9a0cbe0/LICENSE.TXT)


## Trace

**Externe Desktop-Anwendung · GPL-3.0 · Quellstand .NET 8/Avalonia 11.2.0**

Vektorisiert Bitmap-Bilder über `BitmapToVector` und präsentiert Einstellungen sowie Ergebnis in Avalonia. Der geprüfte neuere Quellstand ist nicht der historische Desktop-Release 0.2.0. **GPL-3.0**, daher ausschließlich externer Quellverweis; kein Beispielcode, Asset oder Auslieferungsbestandteil im MIT-Casebook. Keine Installation oder Laufzeitprüfung.

[Historischer Release](https://github.com/wieslawsoltes/Trace/releases/tag/0.2.0) · [UI-Quellprojekt](https://github.com/wieslawsoltes/Trace/blob/95ce581af25349b2b6e434cc51d9eea3cabf3ee3/src/TraceGui.Base/TraceGui.Base.csproj) · [Avalonia-Version](https://github.com/wieslawsoltes/Trace/blob/95ce581af25349b2b6e434cc51d9eea3cabf3ee3/Directory.Build.props) · [GPL-3.0-Lizenz](https://github.com/wieslawsoltes/Trace/blob/95ce581af25349b2b6e434cc51d9eea3cabf3ee3/LICENSE)


## InpcFieldGenerator

**NuGet-Entwicklungswerkzeug · 1.0.0-alpha.2 · Avalonia-Beispiel 11.1.3**

Inkrementeller Source Generator für INotifyPropertyChanged in ReactiveUI-ViewModels. Das .NET-10-Beispiel nutzt C# 14 `field` und Avalonia 11.1.3. Generator und Abstraktionen sind separate MIT-NuGets; der Release-Tag entspricht dem geprüften Quellstand. Alpha-Version, Generator-/Compiler-Versionen separat prüfen. Keine Übernahme, Ausführung oder Lieferlizenzprüfung.

[Generator auf NuGet](https://www.nuget.org/packages/InpcFieldGenerator/1.0.0-alpha.2) · [Abstraktionen auf NuGet](https://www.nuget.org/packages/InpcFieldGenerator.Abstractions/1.0.0-alpha.2) · [Release](https://github.com/wieslawsoltes/InpcFieldGenerator/releases/tag/v1.0.0-alpha.2) · [Avalonia-Beispiel](https://github.com/wieslawsoltes/InpcFieldGenerator/blob/849dece30341223ab549e1feb2fcbbc22def1b0d/samples/ReactiveUiSample/ReactiveUiSample.csproj) · [Beispiel-XAML](https://github.com/wieslawsoltes/InpcFieldGenerator/blob/849dece30341223ab549e1feb2fcbbc22def1b0d/samples/ReactiveUiSample/Views/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/InpcFieldGenerator/blob/849dece30341223ab549e1feb2fcbbc22def1b0d/LICENSE)


## Functional CRM

**Archivierte Beispielanwendung · C# 14 / .NET 10 / Avalonia 11.1.3**

Das Repository Csharp14Demos enthält zusätzlich zu seinen Konsolenbeispielen eine CRM-Oberfläche mit DataGrid, Suchfilter und Commands zum Bearbeiten, Importieren und Rückgängigmachen. Das Sample verbindet die `FunctionalExtensions`-Bibliothek mit Avalonia und ReactiveUI. Das Projektmanifest nennt `FunctionalExtensions.TypeClasses` 0.1.0; ein veröffentlichter NuGet-Stand war im offiziellen Paketindex nicht auffindbar. MIT-Quelllizenz; ausschließlich externer Quellverweis, keine Übernahme oder Ausführung.

[Geprüftes CRM-Projekt](https://github.com/wieslawsoltes/Csharp14Demos/blob/bc173f7eb46b1d800e23f675aee3c80b41c7d018/FunctionalExtensions.CrmSample/FunctionalExtensions.CrmSample.csproj) · [View mit Bindings](https://github.com/wieslawsoltes/Csharp14Demos/blob/bc173f7eb46b1d800e23f675aee3c80b41c7d018/FunctionalExtensions.CrmSample/Views/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/Csharp14Demos/blob/bc173f7eb46b1d800e23f675aee3c80b41c7d018/LICENSE)


## DisposableGenerator

**NuGet-Entwicklungswerkzeug · 1.0.0 · Avalonia 12.1.0 / ReactiveUI 24**

Inkrementeller C#-Source-Generator für explizite Ressourcenverantwortung: selbst besessene und nur geliehene `IDisposable`/`IAsyncDisposable`-Ressourcen werden getrennt gekennzeichnet. Das .NET-10-Beispiel zeigt die Vererbung mehrerer ReactiveUI-ViewModels und die Verantwortung für untergeordnete ViewModels. Das MIT-Paket zielt auf netstandard2.0; die Nuspec des verifizierten Releases deklariert keine Paketabhängigkeiten. Der Generator ist kein Avalonia-Control. Keine Paketübernahme, Ausführung oder Lieferlizenzprüfung.

[NuGet 1.0.0](https://www.nuget.org/packages/DisposableGenerator/1.0.0) · [Release](https://github.com/wieslawsoltes/DisposableGenerator/releases/tag/v1.0.0) · [Avalonia-/ReactiveUI-Beispiel](https://github.com/wieslawsoltes/DisposableGenerator/blob/db8fa2bc01b0d1f31168ca05f4340c7e7a237536/samples/DisposableGenerator.AvaloniaReactiveUI.Sample/README.md) · [MIT-Lizenz](https://github.com/wieslawsoltes/DisposableGenerator/blob/db8fa2bc01b0d1f31168ca05f4340c7e7a237536/LICENSE)


## DxfToCSharp

**Desktop-Werkzeug und NuGet-Pakete · 1.0.0-beta.9 · .NET 9 / Avalonia 11.3.4**

Konvertiert DXF in C# und stellt DXF-/Code-Editoren sowie Konfigurationsmöglichkeiten in einem Avalonia-Desktop-Fenster bereit. Separat veröffentlicht sind Core, Compilation und ein CLI-Tool. Alle drei Beta-9-Pakete deklarieren MIT und dieselbe Release-Revision; der spätere Default-Branch ist davon zu unterscheiden. Die Oberfläche bietet ausdrücklich auch „Compile & Run“; fremden Code nicht ungeprüft ausführen. Kein Control-Paket, keine Ausführung, Paketübernahme oder vollständige Lieferlizenzprüfung.

[Core auf NuGet](https://www.nuget.org/packages/DxfToCSharp.Core/1.0.0-beta.9) · [Compilation auf NuGet](https://www.nuget.org/packages/DxfToCSharp.Compilation/1.0.0-beta.9) · [Tool auf NuGet](https://www.nuget.org/packages/DxfToCSharp.Tool/1.0.0-beta.9) · [Beta-9-Release](https://github.com/wieslawsoltes/DxfToCSharp/releases/tag/v1.0.0-beta.9) · [Release-Paketliste](https://github.com/wieslawsoltes/DxfToCSharp/blob/17b2cd25c599b51c040b1900538a39034dcea17d/Directory.Packages.props) · [Spätere Desktop-View](https://github.com/wieslawsoltes/DxfToCSharp/blob/6322f2c62c45852c6a1fa4b4218aa9a1eef9bf55/src/DxfToCSharp/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/DxfToCSharp/blob/6322f2c62c45852c6a1fa4b4218aa9a1eef9bf55/LICENSE)


## HackerNews

**Externe Beispielanwendung · Quellstand .NET 8 / Avalonia 11.2.0**

Hacker-News-Reader mit gemeinsamen Avalonia-Views und getrennten Einstiegspunkten für Desktop, Browser, Android und iOS. Die Haupt-View verbindet `SplitView`, Navigation und gebundene ViewModels; die Projektdateien deklarieren CommunityToolkit.Mvvm und verschiedene Avalonia-Plattformpakete. Kein GitHub-Release am geprüften Stand. MIT-Quelllizenz; nicht mit dem SwiftUI-Watch-Reader desselben Autors verwechseln. Keine Installation oder Plattform-/Asset-Lizenzprüfung.

[Gemeinsames UI-Projekt](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/HackerNews/HackerNews.csproj) · [Haupt-View](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/HackerNews/Views/MainView.axaml) · [Versionsdatei](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/Directory.Build.props) · [MIT-Lizenz](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/LICENSE.md)


## PackagingTools

**Desktop-Werkzeug und NuGet-Pakete · 12.0.0 · .NET 10 / Avalonia 12.0.0**

Plattformübergreifende Arbeitsumgebung zum Erstellen von Installern mit Einrichtungsassistent, Projektkonfiguration und Dashboard. Die Desktop-Anwendung ist selbst kein NuGet-Paket; Core, Plattformmodule, CLI, SDK und Plugins werden getrennt angeboten. Alle sieben Paketmanifeste nennen MIT und denselben Release-Commit. Das ältere 11.x-Badge in der README entspricht nicht der tatsächlichen App-Abhängigkeit. Signierung und Auslieferung von Installern sind im Casebook nicht geprüft; keine Paketübernahme, Ausführung oder vollständige Prüfung der Lieferlizenzen.

[Release v12.0.0](https://github.com/wieslawsoltes/PackingingTools/releases/tag/v12.0.0) · [Core](https://www.nuget.org/packages/PackagingTools.Core/12.0.0) · [Windows-Modul](https://www.nuget.org/packages/PackagingTools.Core.Windows/12.0.0) · [macOS-Modul](https://www.nuget.org/packages/PackagingTools.Core.Mac/12.0.0) · [Linux-Modul](https://www.nuget.org/packages/PackagingTools.Core.Linux/12.0.0) · [CLI](https://www.nuget.org/packages/PackagingTools.Cli/12.0.0) · [SDK](https://www.nuget.org/packages/PackagingTools.Sdk/12.0.0) · [Plugins](https://www.nuget.org/packages/PackagingTools.Plugins/12.0.0) · [App-Manifest](https://github.com/wieslawsoltes/PackingingTools/blob/a93df191dbabfce7cc97e8c5f037d09e2408eb34/src/PackagingTools.App/PackagingTools.App.csproj) · [MIT-Lizenz](https://github.com/wieslawsoltes/PackingingTools/blob/a93df191dbabfce7cc97e8c5f037d09e2408eb34/LICENSE)


## wrpc

**Archivierte externe Anwendung und Beta-NuGets · .NET 8 / Avalonia 11.0.10**

Grafische Oberfläche für einen bestehenden Wasabi-Wallet-RPC-Endpunkt mit gemeinsamem XAML und kompilierten Bindings sowie getrennten Hosts für Desktop, Browser, Android und iOS. Die beiden NuGets haben den Stand 1.0.0-beta1; ihr Repository-Commit unterscheidet sich sowohl vom Release-Tag als auch vom späteren archivierten Quellstand (Manifest beta2). Der Quellcode steht unter MIT, die geprüften Nuspec-Dateien enthalten jedoch keine Lizenzangabe. Historischer Verweis zur UI-Architektur, keine Wallet-Einrichtungs- oder Transaktionsempfehlung. Keine Installation, kein Netzwerkzugriff und keine Sicherheits- oder Laufzeitprüfung.

[Core auf NuGet](https://www.nuget.org/packages/wrpc.core/1.0.0-beta1) · [UI auf NuGet](https://www.nuget.org/packages/wrpc.ui/1.0.0-beta1) · [Historisches Release](https://github.com/wieslawsoltes/wrpc/releases/tag/1.0.0-beta1) · [Späteres gemeinsames UI-Projekt](https://github.com/wieslawsoltes/wrpc/blob/1d590eab35300c1aefa6ab9bafdab7ddb7ed51f2/wrpc.ui/wrpc.ui.csproj) · [Versionen im Quellstand](https://github.com/wieslawsoltes/wrpc/blob/1d590eab35300c1aefa6ab9bafdab7ddb7ed51f2/Directory.Build.props) · [MIT-Quelllizenz](https://github.com/wieslawsoltes/wrpc/blob/1d590eab35300c1aefa6ab9bafdab7ddb7ed51f2/LICENSE.txt)


## XmlParser Diagnostics

**Archivierte Beispielanwendung · .NET 5 / Avalonia 0.10.0**

Das experimentelle XML-Parser-Repository enthält ein eigenes Diagnosefenster mit gebundener TreeView, GridSplitter und Attributanzeige für den ausgewählten Knoten. Es verwendet ältere Avalonia-APIs; vor einer eigenen Umsetzung die aktuellen Control- und Binding-Referenzen prüfen. Kein GitHub-Release gefunden. Der gleichnamige XMLParser-NuGet-Eintrag ließ sich diesem Repository nicht zuordnen und wird daher nicht als Paket dieser Anwendung ausgewiesen. MIT-Quelllizenz; kein Code und keine Schriftdateien übernommen.

[Diagnoseprojekt](https://github.com/wieslawsoltes/XmlParser/blob/cc27a3cf8857d6fe86ae9179d0971140403bcb1b/XmlParser.Diagnostics/XmlParser.Diagnostics.csproj) · [Fenster-XAML](https://github.com/wieslawsoltes/XmlParser/blob/cc27a3cf8857d6fe86ae9179d0971140403bcb1b/XmlParser.Diagnostics/MainWindow.axaml) · [MIT-Lizenz](https://github.com/wieslawsoltes/XmlParser/blob/cc27a3cf8857d6fe86ae9179d0971140403bcb1b/LICENSE.TXT)

## netcoredbg-mcp

**Externes Entwickler- und Testwerkzeug · 0.23.17 · Python 3.10+ / Windows UI Automation**

Ein MCP-Server, der den .NET-Debugger `netcoredbg`, das Debug Adapter Protocol und Windows UI Automation verbindet. Für Avalonia-Entwickler ist die mitgelieferte C#-Testanwendung besonders interessant: Sie verwendet .NET 8, Avalonia 11.2.7 und eindeutige `AutomationProperties.AutomationId`-Werte, über die UI-Elemente angesprochen werden können. Der geprüfte Release-Stand erschien auf GitHub und PyPI. Der jüngere Repository-Stand enthält weitere Änderungen. Das ist kein Avalonia-Control und keine Zusage für native GUI-Automation unter Linux oder macOS. Debugger und UI-Automation nur in einer ausdrücklich freigegebenen isolierten Testumgebung verwenden, da sie Prozesse beobachten und verändern können. Die Release-Quelllizenz ist MIT; der neuere Quellstand nennt zusätzlich die PSF-Lizenz für CPython-Daten. Keine Installation, keine Laufzeit-, Berechtigungs- oder Auslieferungslizenzprüfung.

[GitHub-Release v0.23.17](https://github.com/thebtf/netcoredbg-mcp/releases/tag/v0.23.17) · [PyPI 0.23.17](https://pypi.org/project/netcoredbg-mcp/0.23.17/) · [Avalonia-Smoke-Fixture](https://github.com/thebtf/netcoredbg-mcp/blob/0532ba3b77daf7b1604d86d54c91b7a05a0d7e50/tests/fixtures/AvaloniaSmokeApp/AvaloniaSmokeApp.csproj) · [Release-Paketmanifest](https://github.com/thebtf/netcoredbg-mcp/blob/0532ba3b77daf7b1604d86d54c91b7a05a0d7e50/pyproject.toml) · [Release-Lizenz](https://github.com/thebtf/netcoredbg-mcp/blob/0532ba3b77daf7b1604d86d54c91b7a05a0d7e50/LICENSE) · [Neuere Lizenzdatei](https://github.com/thebtf/netcoredbg-mcp/blob/1ac94ab49f6ac08d39f6f5ab78813aa76387c733/LICENSE)

## unofficial.mesa.softwarerenderer

**Inoffizielles natives Rendering-Paket · 25.3.6.29 · kein Avalonia-Control**

Software-Rendering mit Mesa für OpenGL/EGL (llvmpipe) und Vulkan (lavapipe). Der NuGet-Metapaketstand verweist auf vier eigenständige native RID-Pakete: Linux x64, Windows x64, macOS x64 und macOS ARM64. Alle fünf Nuspec-Manifeste nennen denselben überprüften Repository-Commit. Das kann bei Untersuchungen von Rendering-Backends und fehlender GPU-Beschleunigung als Quellenverweis helfen; die bloße Installation schaltet Avalonia nicht automatisch auf diesen Renderer um. Die Manifeste enthalten keine Lizenzangabe. Der gepinnte Buildbaum bindet Mesa als Submodul ein; die nativen Binärdateien, ihre tatsächliche Laufzeitkompatibilität und die gesamte Lizenzkette wurden nicht überprüft. Keine Paketübernahme, keine Ausführung, kein MIT-Auslieferungsnachweis.

[Metapaket auf NuGet](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer/25.3.6.29) · [Linux x64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.linux-x64/25.3.6.29) · [Windows x64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.win-x64/25.3.6.29) · [macOS x64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.osx-x64/25.3.6.29) · [macOS ARM64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.osx-arm64/25.3.6.29) · [Paket-Quellstand](https://github.com/kekekeks/mesa-software-only-builds/blob/e0232f2f3ac2e2f82f7ee717b060c6d3b27a43da/README.md) · [Packaging-Skript](https://github.com/kekekeks/mesa-software-only-builds/blob/e0232f2f3ac2e2f82f7ee717b060c6d3b27a43da/build/pack-nuget.sh)

## changelog-generator

**Historisches Entwicklungswerkzeug · .NET 6 · Quellstand 24.03.2023**

Das kleine Konsolenprogramm von grokys ist standardmäßig auf AvaloniaUI/Avalonia eingestellt. Es vergleicht zwei Git-Referenzen über die GitHub-API, erkennt Pull Requests anhand von Merge-Meldungen und gruppiert deren Titel nach Labels, etwa neue APIs, Fehlerkorrekturen und Plattformen. Das kann beim Nachvollziehen älterer Avalonia-Änderungen helfen, ist aber keine vollständige Änderungs- oder Kompatibilitätsprüfung. Der Quellstand verwendet Octokit 5.0.2 und eine alte System.CommandLine-Betaversion; keine Releases gefunden. Die Lizenzdatei enthält MIT-Text mit nicht ausgefülltem Urheber-/Jahresplatzhalter. Nur Quellenverweis; kein NuGet-Nachweis, keine Installation, Ausführung, Code- oder Lieferlizenzübernahme. Keine Zugangsdaten eingesetzt.

[Projekt](https://github.com/grokys/changelog-generator) · [Geprüfter Programmcode](https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/changelog-generator.cs) · [Projektmanifest](https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/changelog-generator.csproj) · [Lizenzdatei](https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/LICENSE.txt)


## HackerNewsReader

**Historische Desktop-Beispielanwendung · .NET 9 · Avalonia 11.2.4**

Die archivierte Anwendung erzeugt eine ListBox mit typisiertem FuncDataTemplate für HNItem direkt im Code-Behind. Ein ScrollViewer stößt weitere API-Abfragen an, die über ObservableCollection und UI-Dispatcher Daten ergänzen; die Detailansicht verwendet die gespeicherte Feed-View bei Rückkehr. Die Batchgröße 20 ist kein globales Parallelitätslimit, weil einzelne Ladeaufgaben ohne vollständiges Await gestartet werden. Interessant als historisches Beispiel dynamischer Controls, nicht als MVVM- oder Resilienz-Vorlage. Anders als das separat katalogisierte HackerNews-Projekt besitzt dieses Repository keine Stamm-Lizenzdatei. Nur Quellenlink; keine HTTP-Abfrage, Installation, Ausführung oder Fremdübernahme.

[HackerNewsReader/HackerNewsReader.csproj](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/HackerNewsReader.csproj) · [HackerNewsReader/MainWindow.axaml](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/MainWindow.axaml) · [HackerNewsReader/MainWindow.axaml.cs](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/MainWindow.axaml.cs) · [HackerNewsReader/HNItem.cs](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/HNItem.cs)


## ImplicitCanvasAnimations

**Historische Kompositionsdemo · .NET 7 · Avalonia 11.0.0**

Eine Canvas-Demo für implizite Kompositionsanimationen. MainView erstellt eine AnimationCollection, in der Offset-Änderungen eine Offset- und Rotationsanimation als Gruppe starten. CanvasItem setzt seine Position über den UI-Dispatcher; die Timer-Subscription wird beim Entfernen vom Visual Tree entsorgt. Ein separater, per Schaltfläche gesteuerter Benchmark-Timer fügt wiederholt Elemente hinzu und wird durch die Stoppfunktion entsorgt. Keine Zusage für Framezeiten oder vollständigen Lifecycle-Schutz. Separate Desktop-, Browser- und Android-Projekte; keine Stamm-Lizenzdatei. Nur Quellenreferenz, keine Übernahme oder Ausführung.

[Directory.Build.props](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/Directory.Build.props) · [ImplicitCanvasAnimations/ImplicitCanvasAnimations.csproj](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations/ImplicitCanvasAnimations.csproj) · [ImplicitCanvasAnimations/Views/MainView.axaml.cs](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations/Views/MainView.axaml.cs) · [ImplicitCanvasAnimations/Views/CanvasItem.axaml.cs](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations/Views/CanvasItem.axaml.cs) · [ImplicitCanvasAnimations.Desktop/ImplicitCanvasAnimations.Desktop.csproj](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations.Desktop/ImplicitCanvasAnimations.Desktop.csproj)
