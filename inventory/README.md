# Avalonia-Control-Inventar

[Deutsch](https://maikho.github.io/Maiks-UI-Casebook/de/inventory/) ·
[English](https://maikho.github.io/Maiks-UI-Casebook/en/inventory/) ·
[JSON](https://maikho.github.io/Maiks-UI-Casebook/catalog/controls-12.2.1.json)

Der Bestand ist eine ausgewählte Referenzgrenze, **keine vollständige API-Liste**.
Enthalten sind 58 öffentliche Typen aus sechs Bereichen der Assembly
`Avalonia.Controls`, darunter Basistypen, Eingabe, Datendarstellung, Layout und
Menüs. Spalte „Basisklasse“ bedeutet die **direkte** im Quellcode deklarierte
Basisklasse, nicht die gesamte Vererbungskette. Interne Typen, Ereignisargumente
und plattformspezifische Implementierungen gehören nicht zur Auswahl.

## Version und Paket

- [Offizieller Release 12.2.1](https://github.com/AvaloniaUI/Avalonia/releases/tag/12.2.1),
  auf GitHub zum Commit `f82550b9cd828c89a362de308cf57e433b6f147f` aufgelöst.
- Das offizielle [NuGet-Paket Avalonia 12.2.1](https://www.nuget.org/packages/Avalonia/12.2.1)
  enthält `Avalonia.Controls.dll` in den Referenz- und Laufzeitpfaden für
  `net8.0` und `net10.0`. Das wurde durch Lesen des Paketarchivs geprüft;
  keine Assembly geladen und kein Beispiel gegen zusätzliche Pakete gestartet.
- [DataGrid](https://github.com/AvaloniaUI/Avalonia.Controls.DataGrid) hat ein
  eigenes Repository. [TreeDataGrid v12](https://docs.avaloniaui.net/controls/data-display/structured-data/treedatagrid/)
  ist laut Hersteller an eine Avalonia-Edition bzw. Lizenz gebunden. Beides
  ist bewusst nicht als Teil des MIT-Kernpakets aufgeführt. Die Auswahl ist
  keine Lizenzprüfung zusätzlicher Pakete.

## Bestand erneut erzeugen

Aus dem Casebook-Repository, nach einem Checkout des angehefteten Tags
in einem getrennten Verzeichnis:

```sh
git clone --branch 12.2.1 --depth 1 https://github.com/AvaloniaUI/Avalonia.git ../avalonia-12.2.1
python3 inventory/extract.py ../avalonia-12.2.1 > /tmp/controls-12.2.1.json
diff -u inventory/controls-12.2.1.json /tmp/controls-12.2.1.json
```

Der Extraktor prüft den Git-Stand und bekannte, eindeutige öffentliche
Klassendeklarationen mit expliziter Basisklasse. Er ist kein Compiler.
Die [Auswahl](selection-12.2.1.json) wird redaktionell gepflegt. Quellpfad und
Zeile werden daraus erzeugt, nicht aus der Website oder einem Ranking geschätzt.

Der Pages-Build ergänzt die Prüfstufe aus dem bestehenden Artikelbestand:

- **Inventarisiert:** Typ und Quellort belegt; kein eigener Artikel verknüpft.
- **Dokumentiert:** Eine eigene Control-Referenz ist vorhanden.
- **Beispiel geprüft:** Die verknüpfte Referenz weist einen Test für 12.2.1
  aus. Das gilt nur für das dort beschriebene Beispiel, nicht als
  pauschaler Funktions- oder Plattformnachweis für das Control.
