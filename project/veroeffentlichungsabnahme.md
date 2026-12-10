# Veröffentlichungsabnahme und laufende Pflege

**Geprüfter öffentlicher Stand:** `21ed9c8bc349e26082770e8a84686f6d6d1be0ce` · [PR #46](https://github.com/MaikHo/Maiks-UI-Casebook/pull/46) · [zugestellter Pages-Lauf #54](https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48582158530). Prüftag: 10.12.2026. Abnahmetickets [#12](https://github.com/MaikHo/Maiks-UI-Casebook/issues/12) und [#18](https://github.com/MaikHo/Maiks-UI-Casebook/issues/18).

## Was geprüft wurde

| Bereich | Nachweis |
| --- | --- |
| Öffentliche Ausgabe | Alle 23 HTML-Seiten, beide Kataloge und beide SVGs stimmen bytegenau mit einem eigenen Build des angegebenen Commits überein. Darunter [Start EN](https://maikho.github.io/Maiks-UI-Casebook/), [Start DE](https://maikho.github.io/Maiks-UI-Casebook/de/), [Projekt EN](https://maikho.github.io/Maiks-UI-Casebook/en/project/) und [Projekt DE](https://maikho.github.io/Maiks-UI-Casebook/de/project/). |
| Suche und Sprachen | [Suche DE](https://maikho.github.io/Maiks-UI-Casebook/de/search/) und [Suche EN](https://maikho.github.io/Maiks-UI-Casebook/en/search/): `SaveCommand` liefert Treffer; erfundener Begriff blendet alle aus. Der Sprachwechsel im Beispiel führt zur Gegenfassung desselben Artikels. |
| Navigation und Syntax | Chromium bei 320, 768 und 1440 px in beiden Sprachen: aktive Artikelseite, Inhaltsverzeichnis, direkt erreichbare [Sprungmarke DE](https://maikho.github.io/Maiks-UI-Casebook/de/examples/work-queue/#filter-order) / [EN](https://maikho.github.io/Maiks-UI-Casebook/en/examples/work-queue/#filter-order), Teilen-Bedienelement, hervorgehobene C#-Syntax und keine horizontale Seitenrolle im geprüften Artikel. Bei 320 px das Menü zusätzlich ohne JavaScript auf- und zugeklappt; bei 1440 px sichtbare Seitenleiste. |
| Diagramme und Links | Beide Projekt-SVGs im öffentlichen Chromium mit sichtbarer Grafik, Alternativtext und begleitendem Klartext geladen. Der Site-Test löst interne Links, Assets und Sprachwechsel unter dem Projekt-Unterpfad auf. |
| Suche für Werkzeuge | [Katalog v1](https://maikho.github.io/Maiks-UI-Casebook/catalog/index-v1.json) · [Control-Inventar](https://maikho.github.io/Maiks-UI-Casebook/de/inventory/). Work Queue: genau ein Artikel + drei Originaldateien in beiden Sprachen; falsche Lizenz ergibt keinen Treffer. |
| Lizenz und Provenienz | [Quellen/Provenienz](provenance.md), [One-Shot-Lizenzprüfung](oneshot-quellenpruefung.md) und [separat erfasste Build-Werkzeuge](build-tools.md). Prüfstatus und Quelle stehen am Beispiel; eine inspirierende Quelle ist keine Freigabe zur Übernahme. |
| Prüftiefe | 34 Python- und acht JavaScript-Tests lokal grün; [PR CI #53](https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48581855877) inklusive Avalonia-Headless grün. Kein nativer Desktop-Test, keine Bildschirmleserprüfung, kein Safari-/Firefox-Lauf und kein Test eines MCP-Servers oder RAG-Index. |

## So bleibt die Veröffentlichung aktuell

1. **Anlass erfassen:** Bei neuer Avalonia-Version, geändertem Ursprung, geänderter Lizenz, defektem Link oder fehlender Sprachfassung zuerst geänderten Pin bzw. Fehler im bestehenden passenden Issue belegen. Keine Version stillschweigend austauschen.
2. **Betroffene Einträge ändern:** Quelldatei und Lizenz-/Notice-Kette prüfen, beide Sprachfassungen und den gemeinsamen Katalog gemeinsam pflegen. Stabile IDs, Anker und URLs erhalten; neue Regeln und nicht mehr gültige Nachweise sichtbar machen.
3. **Prüfen und integrieren:** Auf dem bestehenden Arbeitsbranch zusammengehörig testen und den verifizierten PR-Head mergen. Lokalen Build aus Merge-SHA mit öffentlicher Ausgabe vergleichen. Bei Layoutänderungen mindestens eine schmale und eine breite DE-/EN-Seite im Browser prüfen, einschließlich Sprachwechsel, Suche, direkten Links sowie Diagramm plus Textalternative.
4. **Nachweis nachführen:** In PR/Issue tatsächliche Start-/Zielrevision, CI und öffentliche Stichprobe mit URL dokumentieren. Unausgeführte native und Barrierefreiheitsprüfungen ausdrücklich nennen. Fehlerhafte Veröffentlichung nicht aus einem grünen PR ableiten; der letzte nachgewiesene öffentliche Stand bleibt die Referenz.

Der Repo-Batch und seine weiterlaufende Pflege verwenden dieselben Akzeptanzkriterien. Nur verifizierte Ergebnisse als veröffentlicht melden.
