# Entscheidung 001: Fachartikel getrennt bearbeiten

Status: beschlossen, schrittweise Umsetzung in #37. Die Umsetzung dieser
Entscheidung ist noch kein Nachweis für Katalog, Agentensuche oder RAG.

## Ausgangslage

Die Website hat pro Sprache einen gemeinsamen JSON-Bestand. Ein neuer
Fachartikel berührt oft zusätzlich die Zuordnungen für Gruppierung und
Beispieldateien im Python-Builder. Navigation, Browser-Suche und Codeabschnitte
funktionieren bereits. Für mehr Inhalte sollten Fachautoren sie nicht durch
Änderungen an Python nachpflegen müssen.

## Zielstruktur

- Je Artikel und Sprache eine Markdown-Datei unter `docs/de` bzw. `docs/en`.
  Der Artikeltext enthält die Erklärung, Quellen und Hinweise zum erwarteten
  Ergebnis. Öffentliche Abschnittsanker bleiben beim Umschreiben stabil.
- Je Artikel ein gemeinsamer, versionierter Metadatensatz: unveränderliche ID,
  öffentliche Route, Kategorie/Gruppe, Sprachzuordnung, Beispielprojekt und
  Quelldateien. Dort stehen keine doppelten Artikeltexte. Beispiele bleiben
  ausführbarer Quellcode, aus dem die Website die Codeabschnitte rendert.
- Der Builder entdeckt die Einträge deterministisch und hält unvollständige
  Übersetzungen, doppelte IDs/Routen, ungültige Dateipfade und fehlende
  Beispieldateien vor der Veröffentlichung an. Der Katalog für Werkzeuge (#6)
  ist eine abgeleitete Ausgabe, kein weiterer Autorenbestand.
- Prüfstatus, Bewertung des Upstream-Codes und native Ausführung bleiben
  getrennt. Weder eine Markdown-Datei noch ein vorhandenes Projekt beweist,
  dass es gebaut oder auf einer Plattform ausgeführt wurde.

## Umsetzung und Rückfallgrenze

1. Zuerst eine unabhängige Prüfung der vorhandenen Seiten und Suchziele
   festschreiben, ohne vom aktuellen Umfang abzuhängen.
2. Die vorhandenen Artikel und Zuordnungen in einem kontrollierten Wechsel
   migrieren. Vorher und nachher öffentliche Pfade, Anker, Sprache, Texte
   und Code vergleichen. Erst danach die bisherigen JSON-Texte entfernen;
   es gibt keinen dauerhaft parallel gepflegten zweiten Bestand.
3. Katalogexport und Agentensuche in #6/#11 ableiten. #12 bleibt für die
   Veröffentlichung, Pflege und separat belegte Prüfqualität zuständig.

Keine zusätzliche Datenbank, kein neues Frontend und kein CMS. Der vorhandene
Markdown-Renderer und ein kleines nachvollziehbares Datenformat genügen
für diesen Wechsel. Fachliche Vertiefungen zu Basisklassen, Framework-Abläufen
und Composition bleiben in #7/#8/#9; sie erfordern keine Wiederholung
gemeinsamer Abschnitte in jeder Control-Referenz.
