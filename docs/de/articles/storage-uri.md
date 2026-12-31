# StorageProvider: Datei-URI ist kein Zugriffsbeleg

Ein Dateiauswahldialog liefert in Avalonia ein `IStorageFile`, keine garantierte lokale Pfadzeichenfolge. Trenne deshalb das Ergebnis der Auswahl, seine URI, einen eventuell verfügbaren lokalen Pfad und den tatsächlichen Zugriff. Das ist besonders wichtig für plattformübergreifende Editoren, Importe und Exportdialoge.

## Vom Dialog zum Stream <!-- casebook:storage-item -->

Ein Fenster oder Control liefert über seinen `TopLevel` den `StorageProvider`. Die Ergebnisliste von `OpenFilePickerAsync` kann leer sein; arbeite erst mit tatsächlich zurückgegebenen Objekten. `IStorageItem.Path` ist ein URI-Objekt; Android kann ein `content:`-Schema liefern, Browser und iOS auch relative URIs. `TryGetLocalPath()` liefert bei einem BCL-Storage-Objekt den Pfad aus dessen Dateisysteminfo, sonst nur für absolute Datei-URIs den lokalen Pfad. Ein Null-Ergebnis bedeutet daher nicht automatisch, dass der Benutzer nichts ausgewählt hat.

Wenn die Anwendung nur den Inhalt braucht, verwende den öffentlichen Stream-Zugriff des gewählten `IStorageFile`. Behandle Abbruch und Fehler getrennt vom erfolgreichen Dateizugriff. Das besitzende UI oder ein Application Service kann die Datei übergeben; ein ViewModel benötigt nicht zwingend einen nativen Picker oder eigene Dateipfadkonvertierung. Gib den StorageItem und seine Streams frei, sobald sie nicht mehr gebraucht werden. Keine automatische Rechteerweiterung oder Überschreibung.

## Pfadzeichenfolgen im Versionsvergleich <!-- casebook:uri-conversion -->

Die String-Erweiterungen `TryGetFileFromPathAsync` und `TryGetFolderFromPathAsync` nehmen beim BCL-Anbieter einen direkten Dateisystemweg. Bei anderen Anbietern wird der Pfad zunächst in eine Datei-URI umgewandelt; die URI wird anschließend dem Anbieter übergeben. Die intern verwendete Konvertierung behandelt in 12.2.1 nur den allgemeinen Windows-Langpfadpräfix. Ab 12.2.2 gibt es einen eigenen UNC-Zweig und bei Verzeichnissen gilt auch ein abschließender Backslash als vorhandener Separator.

| Künstlicher Fall | 12.2.1 | 12.2.2 |
| --- | --- | --- |
| Lang-UNC-Datei | file://unc/server/share/demo.txt | file://server/share/demo.txt |
| Lang-UNC-Ordner mit abschließendem Backslash | file://unc/server/share/folder// | file://server/share/folder/ |
| Laufwerksordner mit abschließendem Backslash | file:///C:/Demo// | file:///C:/Demo/ |
| Unix-Ordner mit Slash | file:///demo/ | file:///demo/ |
| Dateiname mit Prozent und Raute | file:///demo/%2551%23note.txt | file:///demo/%2551%23note.txt |

Das sind beobachtete URI-Zeichenfolgen aus den beiden echten Paketversionen unter Linux, keine erfolgreichen Dateiöffnungen auf einem UNC-Server. Ersetze den Fehler nicht durch eine pauschale eigene Backslash-/Prozent-Normalisierung: URI-Syntax und tatsächliche Dateinamen sind getrennte Verträge; ein syntaktisch dargestellter Pfad ist weder ein Existenz- noch ein Berechtigungsnachweis.

## Ausprobieren <!-- casebook:expected-result -->

Starte die zwei Locked-Projekte im verlinkten Beispiel. Die fünf unterschiedlichen Pfadfälle geben die oben gezeigten URI-Zeichenfolgen aus; zwei Nicht-Datei-URIs liefern keinen lokalen Pfad. Eine ausschließlich für den Test angelegte lokale Datei liefert zunächst Inhalt und Pfad. Nach dem kontrollierten Löschen bleibt der zuvor erhaltene Pfad derselbe, der neue Lesezugriff scheitert. Eine Auswahl oder ein String-Ergebnis ist also keine Garantie für den späteren Zugriff.

## Dateien und Code <!-- casebook:example -->

Die Diagnose in `Program.cs` nutzt Reflection nur für die interne Konvertierung der installierten Avalonia-Versionen. Die Werte stammen aus den fünf vollständig künstlichen Zeichenfolgen; das Programm öffnet keine der darin benannten Dateien.

{{code path="Program.cs" region="uri-cases"}}

Die folgende Methode nutzt ausschließlich die öffentliche Storage-API. Im Beispiel erhält sie die künstlich erzeugte lokale Datei; in einer UI erhält sie das tatsächlich vom Picker gelieferte `IStorageFile`. Die Methode übernimmt den Besitz des Streams, nicht des übergebenen Items. Sie ist für kleine Textdateien gedacht; größere Inhalte schrittweise lesen und Inhaltsgrenzen beachten.

{{code path="Program.cs" region="read-stream"}}

[Vollständiges Beispielprojekt](../../../examples/storage-uri/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

.NET-10-Konsole, Linux x64; die beiden bereits verwendeten Paketgraphen sind unverändert, je Probe mit der zugehörigen Version und gesperrtem Restore. Geprüft: fünf Stringfälle, Nicht-Datei-URIs, echter Stream aus einer eigenen temporären Datei und fehlgeschlagener Stream nach Löschen. 17 Paket-/Versionspaare aus den bestehenden Lockfiles, alle 17 lokalen NuSpec-Lizenzdeklarationen MIT; keine neuen ausgelieferten Fremddateien. Keine native Picker-/UNC-/SMB-/Plattformprüfung, keine allgemeinen Aussagen zur Zugriffsberechtigung, Pfadsicherheit, Exklusivität oder Dauerhaftigkeit. Reflection bleibt auf die Diagnose begrenzt.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: interne Pfadkonvertierung](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Platform/Storage/FileIO/StorageProviderHelpers.cs#L32-L70)
- [Avalonia 12.2.2: UNC-Zweig und Verzeichnistrennzeichen](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/FileIO/StorageProviderHelpers.cs#L32-L76)
- [Öffentliche Storage-Extensions 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/StorageProviderExtensions.cs)
- [IStorageItem 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/IStorageItem.cs)
- [IStorageFile 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/IStorageFile.cs)
- [Originale URI-Regressionstests 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Utilities/UriExtensionsTests.cs)
