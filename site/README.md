# Build und Prüfung

Im Repository-Stamm ausführen:

```sh
python3 -m unittest discover -s tests -v
python3 site/build.py --output site/dist
python3 -m http.server 8080 --directory site/dist
```

Öffne `http://localhost:8080/`. Der Builder erwartet einen neuen oder leeren Ausgabeordner. PRs prüfen, aber veröffentlichen nicht. Main veröffentlicht erst, wenn GitHub Actions als Pages-Quelle eingerichtet ist. Suche und weitergehende Darstellungsprüfungen folgen in #6 und #12.
