# Build und Prüfung

Im Repository-Stamm ausführen:

```sh
python3 -m pip install --only-binary=:all: --require-hashes -r site/requirements.txt
python3 -m unittest discover -s tests -v
python3 site/build.py --output site/dist
python3 -m http.server 8080 --directory site/dist
```

Öffne `http://localhost:8080/`. Der Builder erwartet einen neuen oder leeren Ausgabeordner. PRs prüfen, aber veröffentlichen nicht. Main veröffentlicht erst, wenn GitHub Actions als Pages-Quelle eingerichtet ist. Die Browser-Suche ist bereits verfügbar. Der Build erzeugt außerdem `catalog/index-v1.json`; weitere Darstellungsprüfungen gehören zu #12.
Die Seiten `/de/project/` und `/en/project/` entstehen aus den jeweiligen READMEs. Die jeweils einsprachigen Katalogseiten `/de/software/` und `/en/software/` nutzen `docs/de/software.md` und `docs/en/software.md`. Untertitel für Einträge auf beiden Seiten gleich halten, damit die automatisch erzeugten Anker stabil bleiben; offizielle Paket- oder Quell-Links und die Art (Paket, Tool, Anwendung) angeben. HTML aus Markdown wird nicht als HTML übernommen.

## Einen Artikel veröffentlichen

Für einen Entwurf genügt [eine Sprache und normales Markdown](../CONTRIBUTING.md). Erst zur Integration ergänzt die Redaktion die folgenden Angaben.

1. Lege `catalog/articles/<id>.json` an. Bestehende IDs und Pfade nie für eine
   Umbenennung ändern. `path` hat genau zwei Teile: Kategorie und Artikelname.
   `group` ist für Controls ein Schlüssel aus `site/strings.json`, sonst `null`.
   `order` legt die Reihenfolge fest (bei Gleichstand sortiert die ID).
2. Schreibe je eine Datei `docs/de/articles/<id>.md` und
   `docs/en/articles/<id>.md`. Beginne mit Titel und Einleitung. Schreibe
   Abschnittsüberschriften als `## Titel <!-- casebook:dauerhafter-anker -->`. Die sichtbaren
   Titel dürfen sich ändern; Anker und Reihenfolge bleiben zwischen Sprachen
   gleich. Der Anker steht in einem Markdown-Kommentar und erscheint nicht als Überschriftentext. `expected-result`, `example`,
   `verification` und `sources` sind Pflicht.
3. Schreibe im Beispielabschnitt zu jedem Codeblock einen kurzen Absatz und
   darunter den passenden Platzhalter in einem eigenen Absatz. Der zugehörige
   Beispielordner steht einmal in `project`. Die Dateiliste und die Reihenfolge
   entstehen aus dem Artikel; sie müssen in DE und EN gleich sein. Beende den
   Abschnitt mit einem Link zur passenden Projekt-README. Die
   [Anleitung mit Platzhalterliste](../CONTRIBUTING.md#code-aus-einem-beispiel-einbinden)
   zeigt beide Formen und wie man den zugehörigen Quelltext markiert.
4. Führe die Tests und den Website-Build aus. Navigation und Browser-Suche
   entdecken das Sprachpaar automatisch. Fehlen eine Übersetzung, eine
   Beispieldatei oder ein stabiler Anker, bricht der Build ab. Ein vollständiger
   Praxisfall gehört in `examples`, nicht automatisch in dieselbe Kategorie wie
   eine Control-Referenz mit Anwendungsbeispiel.

Die Dateien unter `catalog/articles` und `docs/*/articles` bilden den einzigen
Autorenbestand. Das [öffentliche Katalogschema](../catalog/README.md) beschreibt
die geplante maschinenlesbare Ausgabe, nicht dieses Eingabeformat.
