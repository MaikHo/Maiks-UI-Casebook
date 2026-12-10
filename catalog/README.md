# Katalog und lokale Suche

Der [öffentliche v1-Katalog](https://maikho.github.io/Maiks-UI-Casebook/catalog/index-v1.json)
ist eine JSON-Liste mit genau einem Eintrag pro Artikel. Jeder Treffer enthält
beide Sprachpfade. Die Seite unter `publicPath` und die Markdown-Datei unter
`path` sind unterschiedliche Ziele. `sourceUrl` verweist bei einem Build auf
GitHub Actions auf den veröffentlichten Commit; lokale Builds ohne
`--revision` liefern stattdessen den überprüfbaren SHA-256 des Quelltexts
(`sourceSha256`). Das [Schema](entry-v1.schema.json) erlaubt auch bestehende
einteilige IDs wie `button`; keine Artikel-URL wurde umbenannt.

Im Repository-Stamm, nachdem der [Site-Build](../site/README.md) gelaufen ist:

```sh
python3 catalog/search.py SaveCommand --lang de
python3 catalog/search.py --kind control-reference --base ContentControl --avalonia 12.2.1 --format json
```

Die Suche liest nur eine lokale JSON-Datei. Mit `--catalog <Datei>` kann sie
auch eine heruntergeladene Kopie lesen, ohne den Site-Build auszuführen.
`--help` listet Filter für Typ, Basisklasse, Namespace, Versionen, Lizenz und
Prüfstatus. Alle Filter gelten gemeinsam. `--lang` wählt die Sprache der
Titel in der Stichwortsuche und in der Textausgabe. JSON enthält immer beide
Sprachpfade. `test-verified` mit Headless-Nachweis bedeutet keinen nativen Test.

[Artikelmetadaten](articles/) sind der gemeinsame Eingabebestand. Die Dateiliste wird aus den Einbindungen im Markdown abgeleitet. Die Eingabemetadaten sind nicht der
öffentliche Export und keine weitere Quelle für Artikeltexte. Die Browser-Suche
auf Pages bleibt separat benutzbar. Ein MCP-Server und ein RAG-Index sind noch
nicht enthalten.

**Anwendungsfall:** [Deutsche Suchanleitung](../docs/de/suchanleitung.md) · [English search skill](../skills/casebook-search/SKILL.md).
