# Build und Prüfung

Im Repository-Stamm ausführen:

```sh
python3 -m pip install --only-binary=:all: --require-hashes -r site/requirements.txt
python3 -m unittest discover -s tests -v
python3 site/build.py --output site/dist
python3 -m http.server 8080 --directory site/dist
```

Öffne `http://localhost:8080/`. Der Builder erwartet einen neuen oder leeren Ausgabeordner. PRs prüfen, aber veröffentlichen nicht. Main veröffentlicht erst, wenn GitHub Actions als Pages-Quelle eingerichtet ist. Die Browser-Suche ist bereits verfügbar. Der maschinenlesbare Katalog und die CLI-Suche gehören zu #6; weitergehende Darstellungsprüfungen zu #12.
Die Seiten `/de/project/` und `/en/project/` entstehen aus den jeweiligen READMEs. HTML aus Markdown wird nicht als HTML übernommen.

Die linke Navigation nutzt dieselben Artikelpfade wie die Suche. Ordne neue
Controls nach Bedarf in `CONTROL_GROUPS` ein und verwende dieselben IDs in
beiden Sprachfassungen. Ein vollständiger Praxisfall gehört in die Kategorie
`examples`; diese erscheint erst, wenn es einen Eintrag gibt. Ein Verweis auf
einen Codeabschnitt macht aus einer Control-Referenz noch keinen Praxisfall.
