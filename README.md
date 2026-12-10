# Maik’s UI Casebook

[Artikelentwurf einreichen](https://github.com/MaikHo/Maiks-UI-Casebook/issues/new?template=article.md) · [So funktioniert die Mitarbeit](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/CONTRIBUTING.md) · [Control-Inventar für Avalonia 12.2.1](https://maikho.github.io/Maiks-UI-Casebook/de/inventory/)

[English README](README.en.md) · [Website ansehen](https://maikho.github.io/Maiks-UI-Casebook/de/) · [Issues](https://github.com/MaikHo/Maiks-UI-Casebook/issues)

Eine unabhängige Avalonia-Referenz für Entwickler, die ein Control verstehen, gezielt einsetzen und sauber erweitern wollen.

## Heute veröffentlicht

Die [Browser-Suche](https://maikho.github.io/Maiks-UI-Casebook/de/search/) findet Fachartikel, Controls und Code. Die Artikel erklären die zusammengehörigen Dateien; die Beispiele verlinken auf [ausführbare Avalonia-Projekte](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/examples). Ein erfolgreicher Site-Build ist kein nativer Avalonia-Test. Welche Prüfungen das jeweilige Beispiel bestanden hat, steht im Artikel.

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
2. Reiche den Entwurf auf Deutsch oder Englisch ein. Für die Veröffentlichung liegen die Sprachfassungen getrennt in `docs/de/articles/` und `docs/en/articles/`; ID und Sprungmarken bleiben stabil.
3. Lass C# und XAML im vollständigen Beispiel unter `examples/`. Halte Version, Quelle, Lizenz und Prüfnachweis fest.
4. Führe den Test und den lokalen Build aus. Prüfe am veröffentlichten Stand zusätzlich beide Sprachwege, Navigation, Inhaltsverzeichnis und direkte Links.

**Du möchtest selbst einen Artikel schreiben?** [Deutsch oder Englisch genügt für den Entwurf](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/CONTRIBUTING.md).

### Relevante Dateien

| Datei | Aufgabe |
| --- | --- |
| `README.md` / `README.en.md` | Diese Projektbeschreibung. Der Pages-Build übernimmt daraus die jeweilige Projektseite. |
| `docs/de/articles/` und `docs/en/articles/` | Fachartikel in getrennten Sprachdateien. |
| `catalog/articles/` und `examples/` | Gemeinsame Metadaten und Originalcode. |
| `catalog/entry-v1.schema.json` | Schema des öffentlichen JSON-Katalogs. |
| `site/build.py` / `tests/test_site.py` | Statischer Build und Prüfungen für Links, Sprache, Navigation und Reproduzierbarkeit. |

## Vom Repo zur Website und später zum Agenten

![Aktuell: Repo → geprüfter Build → GitHub Pages. Katalogsuche verfügbar; MCP und RAG geplant.](assets/casebook-flow-de.svg)

Aktuell: Repo → geprüfter Build → GitHub Pages. Katalogsuche verfügbar; MCP und RAG geplant.

### Suche, MCP und RAG: der geplante Weg

- **Katalog und CLI:** [JSON-Katalog](https://maikho.github.io/Maiks-UI-Casebook/catalog/index-v1.json) · [Lokale Suche und Filter](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/catalog).
- **Lesender Suchskill:** [Suchanleitung mit reproduzierbarem Beispiel](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/docs/de/suchanleitung.md). Filtert Sprache, Version, Lizenz und Prüfnachweis und zeigt, welche vier Dateien für den Fall genügen.
- **Optional MCP:** Ein optionaler lesender Adapter kann Such- und Abruffunktionen anbieten. Ein Agent könnte nach `Button` und `Command` suchen und den passenden Abschnitt abrufen. Dafür braucht er keine GitHub-Schreibrechte und keine Rechte, fremde URLs aufzurufen.
- **RAG:** Falls Stichwortsuche bei freien Fragen nicht reicht, werden Abschnitte semantisch gesucht und der Antwort mit Herkunft beigegeben. Pro Abschnitt Sprache, Fall-ID, Avalonia-Version, Git-Revision und URL erhalten. Keine Navigation oder HTML-Kopien als Wissensquelle indizieren. Antworten ohne passenden Nachweis als unbelegt behandeln.

Browser-Suche und Katalog sind verfügbar. MCP und RAG sind noch nicht enthalten.

[Issue #6](https://github.com/MaikHo/Maiks-UI-Casebook/issues/6) · [Issue #11](https://github.com/MaikHo/Maiks-UI-Casebook/issues/11) · [MCP-Spezifikation](https://modelcontextprotocol.io/specification/2026-07-28)

## Lizenz und Grenzen

Nur nachgewiesen MIT-lizenzierte Beispiele und ausgelieferte direkte wie transitive Abhängigkeiten und Assets. Originalhinweise und Revision dokumentieren; unklare Inhalte nicht übernehmen. Reine Build- und Testwerkzeuge sind separat verzeichnet. Casebook ist unabhängig und kein Angebot von Avalonia UI.

[MIT](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/LICENSE) · [Quellen und Herkunft](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/provenance.md) · [Build-Werkzeuge](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/build-tools.md) · [Roadmap](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/roadmap.md)
