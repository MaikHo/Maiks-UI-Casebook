# HyperlinkButton: automatisch öffnen oder selbst entscheiden?

Ein HyperlinkButton sieht wie ein Link aus, ist aber ein Button. Die Darstellung, der Klick, eine zugelassene Zieladresse und das tatsächliche Öffnen einer anderen Anwendung sind unterschiedliche Dinge.

## Typ und API <!-- casebook:type-and-api -->

`Avalonia.Controls.HyperlinkButton` erbt von `Button`. `NavigateUri` ist eine Styled Property vom Typ `Uri?` (Standardwert null). `IsVisited` ist eine Styled Property vom Typ bool (Standardwert false). Änderungen an IsVisited setzen die Pseudoklasse `:visited`; das ist ein Style-Zustand, kein Browser-Verlauf.

Wenn NavigateUri gesetzt ist, ruft die 12.2.1- und 12.2.2-Implementierung zuerst `base.OnClick()` auf, erfasst danach die aktuelle URI und stellt den Launcher-Aufruf in den UI-Dispatcher ein. Erst ein wahres Ergebnis des Launchers setzt IsVisited mit SetCurrentValue auf true. Ein falsches Ergebnis setzt einen früheren true-Wert nicht automatisch zurück; auch ein Wechsel von NavigateUri löscht ihn nicht automatisch. Das Control versucht nicht festzustellen, ob eine Seite geladen oder gelesen wurde.

## Der Click-Handler ist kein Navigationsveto <!-- casebook:click-vs-launch -->

Beim normalen Button unterdrückt ein behandeltes Click-Ereignis den zugehörigen Command (siehe [Button](https://maikho.github.io/Maiks-UI-Casebook/de/controls/button/#event-order)). HyperlinkButton führt nach der Basismethode aber seine eigene URI-Logik aus. `e.Handled = true` allein ist deshalb kein verlässliches Veto gegen den automatischen Launcher-Aufruf. Auch Click und Command zusätzlich zur gesetzten NavigateUri können mehrere Aktionen verursachen.

Lass NavigateUri **unbesetzt**, wenn die Anwendung das Ziel prüfen, den Benutzer vorher fragen oder innerhalb der eigenen Oberfläche navigieren soll. Verwende dann einen Click-Handler für View-nahe Navigation oder einen Command für eine fachliche Aktion. Setze IsVisited in diesem Pfad bewusst, passend zu deiner Bedeutungsdefinition.

## Was 12.2.2 am Launcher ändert <!-- casebook:launcher-validation -->

In 12.2.1 implementiert der Desktop-BCL-Launcher ILauncher direkt: null löst eine Ausnahme aus, relative URI liefern false, absolute URI werden an die Plattform weitergegeben. In 12.2.2 validiert der neue gemeinsame DefaultLauncher zunächst den Eingang. Die Original-Implementierungen BCL, Android, Browser und iOS erben nun von dieser Basisklasse. Das Noop-Backend liefert weiterhin false.

| Eingang | Gemeinsamer DefaultLauncher ab 12.2.2 |
| --- | --- |
| null / relative URI | ArgumentNullException / false, keine Übergabe. |
| javascript, vbscript oder data als Scheme | false, unabhängig von Groß-/Kleinschreibung. |
| Andere absolute URI, z. B. HTTPS oder anwendungsspezifisches Scheme | Übergabe an LaunchUriCoreAsync; keine anwendungsspezifische Freigabe. |
| Datei-URI für sichtbare existierende Datei oder Ordner | Übergabe als IStorageFile bzw. IStorageFolder an LaunchFileCoreAsync. |
| Datei-URI für fehlenden oder nicht sichtbaren Pfad | Weiter im URI-Pfad; kein allgemeines Existenzveto. |
| Explizites LaunchFileAsync mit IStorageItem | Übergabe an LaunchFileCoreAsync nach null-Prüfung; keine allgemeine Dateipolitik. |

DefaultLauncher ist mit PrivateApi gekennzeichnet. Die eigene direkte Ableitung gegen die 12.2.2-Referenzassembly wurde durch den Compiler abgewiesen. Verwende ihn nicht als Erweiterungspunkt für Produktcode. Verwende die öffentliche ILauncher-Schnittstelle über TopLevel und definiere die fachliche Zulässigkeit **vor** der Übergabe. Die Originaltests zeichnen delegierte Aufrufe auf, öffnen aber keine echte Anwendung.

Die eingebaute Sperrliste ist keine HTTPS-Allowlist oder Sandbox: Andere Schemes und Datei-URI können an das Betriebssystem weitergegeben werden, auch wenn sie auf Programme zeigen. Ein true-Ergebnis des Desktop-BCL-Pfads belegt lediglich, dass der Startversuch nicht als Fehler erkannt wurde; der Prozess-basierte Launcher wertet nicht jeden späteren Fehler des Zielprogramms aus.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Öffne den Reiter **HyperlinkButton** im Control-Basics-Projekt. Beim Start wird keine Adresse geöffnet. Gib eine relative Adresse oder eine andere Domain ein und klicke den Link: „Address not allowed“. Die Beispielregel erlaubt nur HTTPS zum konkreten Host docs.avaloniaui.net, Standardport und keine URI-Benutzerinfo. Mit der vorgegebenen Adresse kann ein bewusster Klick den Systembrowser starten. „Launcher accepted request“ bedeutet nicht, dass die Seite geladen wurde. Wechselst du den Text, wird der vorherige Visited-Zustand gelöscht.

## Beispiel: XAML, View und expliziter Launcher-Aufruf <!-- casebook:example -->

Die Daten entstehen direkt im TextBox-Text. Die Ansicht braucht kein künstliches Model oder ViewModel. Das Startfenster in Program.cs erzeugt HelpLinkView als Reiter. XAML benennt die Felder; NavigateUri bleibt absichtlich null.

{{code path="HelpLinkView.axaml"}}

Der Konstruktor lädt die XAML, verbindet den Click-Handler und bekommt optional einen Ersatz-Aufruf. Im normalen Reiter nutzt er den Launcher des TopLevel. Der Test setzt hier einen Recorder ein.

{{code path="HelpLinkView.axaml.cs" region="help-link-constructor"}}

Die Regel ist eine anwendungsspezifische Allowlist, nicht die Sperrliste des Frameworks. Der normalisierte Host wird exakt verglichen; eine fremde Domain mit ähnlich aussehendem Präfix wird nicht akzeptiert. Auch ein anderer Port oder Zugangsdaten in der URI werden abgewiesen.

{{code path="HelpLinkView.axaml.cs" region="help-link-policy"}}

Erst ein ausdrücklich erlaubter Klick ruft die Operation auf. Während des await werden die Eingabe und der Link gegen gewöhnliche weitere Bedienung gesperrt; nach Abschluss prüft der Handler den erfassten Text erneut. Der Code behandelt Ablehnung und Fehler, ohne den Link als besucht anzusehen.

{{code path="HelpLinkView.axaml.cs" region="help-link-action"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Fehlersuche und Grenzen <!-- casebook:diagnosis -->

| Beobachtung | Prüfe zuerst |
| --- | --- |
| Ein eigener Click-Handler läuft, trotzdem öffnet sich die URI. | Ist NavigateUri noch gesetzt? Setze genau einen Navigationspfad ein. |
| Der Link ist besucht, aber kein Browser ist sichtbar. | Prüfe deine IsVisited-Definition und das Ergebnis des Plattform-Launchers getrennt. |
| Ein Link aus einem Dokument soll zugelassen werden. | Prüfe Scheme, Ziel und fachliche Benutzerentscheidung, bevor du navigierst; nutze keine automatische Bindung an ungeprüften Dokumenttext. |
| Die erlaubte URL leitet später um. | Der Beispielcode kontrolliert nur die initiale URI, nicht Weiterleitungen, DNS, Inhalte oder Aktionen des Zielprogramms. |

## Prüfnachweis <!-- casebook:verification -->

Das Beispiel nutzt unveränderlich Avalonia 12.2.1 und .NET 10. Der Headless-Test klickt einen echten HyperlinkButton und prüft acht abgewiesene Adressen, zwei kontrollierte erlaubte Aufrufe (false/true), Visited-Pseudoklasse, die Rücksetzung bei geänderter Adresse und den fehlenden automatischen Start. Der Recorder startet weder Browser noch Dateien. Der Versionsbefund zu 12.2.2 basiert auf gepinnten Originalquellen und Originaltests; der eigene direkte Kompilierversuch für PrivateApi DefaultLauncher scheiterte erwartungsgemäß an den Referenzassembly-Grenzen. Kein 12.2.2-Laufzeit-, Netzwerk- oder nativer Browser-/Datei-Starttest.

[Eigener Headless-Nachweis und Abgrenzung](https://github.com/MaikHo/Maiks-UI-Casebook/issues/360#issuecomment-8184147416).

## Quellen <!-- casebook:sources -->

- [HyperlinkButton 12.2.1: Typ, Properties, Click und Visited](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/HyperlinkButton.cs#L12-L94)
- [HyperlinkButton 12.2.2: unveränderte Ablaufstruktur und URI-Hinweis](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/HyperlinkButton.cs#L49-L96)
- [Button OnClick und behandeltes Ereignis](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Button.cs#L352-L379)
- [Desktop-BCL-Launcher 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Platform/Storage/FileIO/BclLauncher.cs)
- [DefaultLauncher 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/DefaultLauncher.cs)
- [BCL-Launcher 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/FileIO/BclLauncher.cs)
- [ILauncher 12.2.2: öffentliche Schnittstelle und Sicherheitsgrenzen](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/ILauncher.cs#L12-L40)
- [TopLevel.Launcher](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TopLevel.cs#L587)
- [Android](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Android/Avalonia.Android/Platform/AndroidLauncher.cs), [Browser](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Browser/Avalonia.Browser/Storage/BrowserLauncher.cs), [iOS](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/iOS/Avalonia.iOS/IOSLauncher.cs)
- [Originaltests zu DefaultLauncher (#23194)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Platform/DefaultLauncherTests.cs)
