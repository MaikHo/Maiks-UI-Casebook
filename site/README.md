# Build and verification / Build und Prüfung

Run from the repository root / Im Repository-Stamm ausführen:

```sh
python3 -m unittest discover -s tests -v
python3 site/build.py --output site/dist
python3 -m http.server 8080 --directory site/dist
```

Open `http://localhost:8080/`. The builder expects a new or empty output directory. PRs run verification only; the main workflow uploads and deploys a successfully checked artifact only after Pages is configured for GitHub Actions. / Der Builder erwartet einen neuen oder leeren Ausgabeordner. PRs prüfen, aber veröffentlichen nicht. Main veröffentlicht erst, wenn GitHub Actions als Pages-Quelle eingerichtet ist. Search and CSS/diagram checks beyond this foundation are tracked in #6 and #12.
