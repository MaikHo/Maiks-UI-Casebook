# Maik’s UI Casebook

[English README](README.en.md) · [Website ansehen](https://maikho.github.io/Maiks-UI-Casebook/de/) · [Issues](https://github.com/MaikHo/Maiks-UI-Casebook/issues)

Eine unabhängige Avalonia-Referenz für Entwickler, die ein Control verstehen, gezielt einsetzen und sauber erweitern wollen.

## Heute veröffentlicht

[Button: Click oder Command?](https://maikho.github.io/Maiks-UI-Casebook/de/controls/button/) und [Styled und Direct Properties](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/property-system/) sind jeweils auf Deutsch und Englisch verfügbar. Die Codeausschnitte sind anhand des Avalonia-Quellcodes überprüft, aber keine eigenständig gebauten Avalonia-Apps. Eine lokale Site-Vorschau ist kein nativer Avalonia-Test. [ListBox](https://maikho.github.io/Maiks-UI-Casebook/de/controls/listbox/) und [TemplatedControl](https://maikho.github.io/Maiks-UI-Casebook/de/controls/templated-control/) sind ebenfalls verfügbar.

## Lokal bauen und prüfen

Du brauchst Git und Python 3.12. Die Website benötigt kein .NET-SDK, Modell, API-Key oder JavaScript-Buildsystem. Erzeuge für Python eine virtuelle Umgebung und installiere die per Hash fixierten Build-Pakete.

```sh
git clone https://github.com/MaikHo/Maiks-UI-Casebook.git
cd Maiks-UI-Casebook
python3 -m venv .venv
# macOS / Linux
. .venv/bin/activate
python -m pip install --only-binary=:all: --require-hashes -r site/requirements.txt
python -m unittest discover -s tests -v
python site/build.py --output site/dist
python -m http.server 8080 --directory site/dist
```

Windows PowerShell: `.\.venv\Scripts\Activate.ps1`.

Die Vorschau startet auf http://localhost:8080/. Unter `/de/` ist die deutsche Fassung. Verwende für einen zweiten Build einen neuen oder leeren Ausgabeordner. Die GitHub-PR-Prüfung veröffentlicht nichts; ein erfolgreicher Build von `main` liefert das Artefakt für GitHub Pages.

## Einen Eintrag ergänzen

1. Suche ein vorhandenes Issue oder erstelle eines mit Ziel und Abnahmekriterien. Bündele zusammengehörige Änderungen in einem Branch und PR.
2. Lege getrennte DE- und EN-Texte in `site/content/` an. Beide Fassungen verwenden dieselbe ID und denselben Pfad. Nutze feste Abschnitts-IDs, damit Links bei Textkorrekturen gültig bleiben.
3. Lege einen gemeinsamen C#/XAML-Ausschnitt unter `site/content/<id>.txt` ab. Halte Framework-Version, Originalquelle, Herkunft, Lizenz und Prüfniveau fest. Unterscheide Quellprüfung, Build, automatisierten Test und nativen Lauf.
4. Führe den Test und den lokalen Build aus. Prüfe am veröffentlichten Stand zusätzlich beide Sprachwege, Navigation, Inhaltsverzeichnis und direkte Links.

### Relevante Dateien

| Datei | Aufgabe |
| --- | --- |
| `README.md` / `README.en.md` | Diese Projektbeschreibung. Der Pages-Build übernimmt daraus die jeweilige Projektseite. |
| `site/content/de.json` / `en.json` | Texte, ID, Pfad, Quellen und Prüfnachweis je Fachseite. |
| `site/content/<id>.txt` | Gemeinsamer Codeausschnitt. Keine doppelte Pflege pro Sprache. |
| `catalog/entry-v1.schema.json` | Versionierter Entwurf für den separaten Katalog. Der aktuelle Site-Build rendert die Inhaltsdateien; die Katalogsuche ist noch nicht verfügbar. |
| `site/build.py` / `tests/test_site.py` | Statischer Build und Prüfungen für Links, Sprache, Navigation und Reproduzierbarkeit. |

## Vom Repo zur Website und später zum Agenten

![Aktuell: Repo → geprüfter Build → GitHub Pages. Geplant: Katalogsuche → MCP oder RAG.](assets/casebook-flow-de.svg)

Aktuell: Repo → geprüfter Build → GitHub Pages. Geplant: Katalogsuche → MCP oder RAG.

### Suche, MCP und RAG: der geplante Weg

- **Katalog (#6):** Zuerst eine nachvollziehbare Suche nach ID, Typ, API-Begriff, Sprache, Version und Prüfniveau. Einen Treffer mit Quelle, exaktem Repo-Stand und Link ausgeben. Alte Indizes sind abgeleitete Daten, nicht die Quelle.
- **MCP (#11):** Ein optionaler lesender Adapter kann Such- und Abruffunktionen anbieten. Ein Agent könnte nach `Button` und `Command` suchen und den passenden Abschnitt abrufen. Dafür braucht er keine GitHub-Schreibrechte und keine Rechte, fremde URLs aufzurufen.
- **RAG:** Falls Stichwortsuche bei freien Fragen nicht reicht, werden Abschnitte semantisch gesucht und der Antwort mit Herkunft beigegeben. Pro Abschnitt Sprache, Fall-ID, Avalonia-Version, Git-Revision und URL erhalten. Keine Navigation oder HTML-Kopien als Wissensquelle indizieren. Antworten ohne passenden Nachweis als unbelegt behandeln.

Katalogsuche, MCP-Server und RAG-Index sind noch nicht verfügbar. Die Website funktioniert unabhängig davon.

[Issue #6](https://github.com/MaikHo/Maiks-UI-Casebook/issues/6) · [Issue #11](https://github.com/MaikHo/Maiks-UI-Casebook/issues/11) · [MCP-Spezifikation](https://modelcontextprotocol.io/specification/2026-07-28)

## Lizenz und Grenzen

Nur nachgewiesen MIT-lizenzierte Beispiele und ausgelieferte direkte wie transitive Abhängigkeiten und Assets. Originalhinweise und Revision dokumentieren; unklare Inhalte nicht übernehmen. Reine Build- und Testwerkzeuge sind separat verzeichnet. Casebook ist unabhängig und kein Angebot von Avalonia UI.

[MIT](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/LICENSE) · [Quellen und Herkunft](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/provenance.md) · [Build-Werkzeuge](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/build-tools.md) · [Roadmap](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/roadmap.md)
