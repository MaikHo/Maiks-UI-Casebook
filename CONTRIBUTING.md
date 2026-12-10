# Einen Artikel beitragen

Du brauchst weder eine Übersetzung noch JSON, um einen Artikel vorzuschlagen.
Schreibe in normalem Markdown auf Deutsch **oder** Englisch. Benutze die
[Entwurfsvorlage](templates/entwurf.md) oder fang mit dem Beispiel an, das du
anderen erklären willst.

1. **Schreib auf, was der Leser danach kann.** Zeige das erwartete Ergebnis und
   erkläre bei einem Codebeispiel, was in die View, das ViewModel oder das Model
   gehört und wie die Teile verbunden sind.
2. **Hänge dein Beispiel an oder verlinke seine Dateien.** Nenne die Avalonia- und
   .NET-Version, soweit bekannt. Genügen dir schon zwei Dateien? Dann schick nur
   diese, statt extra eine zusätzliche Klasse zu erfinden.
3. **Reiche den Entwurf ein.** Kopiere ihn in ein [Artikel-Issue](https://github.com/MaikHo/Maiks-UI-Casebook/issues/new?template=article.md).
   Kommst du lieber per Pull Request? Verlinke ihn aus dem Issue. Keine
   vertraulichen Daten, Schlüssel oder ungeklärten Fremdcode veröffentlichen.

Für die Veröffentlichung ergänzt die Redaktion die zweite Sprache, Metadaten,
stabile Sprungmarken und Testnachweise. Kopierbare Abschnitte kommen aus den
Originaldateien des Beispiels, nicht aus dupliziertem Code im Artikel. Wer die
Veröffentlichungsstruktur selbst bearbeiten möchte, findet die Details in der
[Build-Anleitung](site/README.md). Bereits verlinkte Artikel-IDs bleiben
erhalten. Für Beispielcode gelten die [Herkunftsregeln](project/provenance.md).

Wenn du als Autor genannt werden möchtest, gib im Entwurf den Namen oder
GitHub-Namen an, der öffentlich erscheinen darf.

## Platzhalter im Entwurf und im Beispiel

Im Entwurf sind Angaben wie `[Screenshot folgt]`, `[Version noch prüfen]`
oder `[Quelle fehlt]` in Ordnung. Eine wesentliche Lücke bleibt offen, bis
sie geklärt ist. Sie wird nicht durch eine Vermutung ersetzt. Im fertigen
Beispiel darf ein bewusst austauschbarer Wert bleiben, wenn daneben steht,
wofür er steht und womit Leser ihn ersetzen. Ein als direkt lauffähig
bezeichnetes Beispiel muss ohne echte Zugangsdaten starten, etwa mit Demo-Daten.

## Code aus einem Beispiel einbinden

Im **Entwurf** genügen eine Datei oder ein Link mit dem Hinweis, welchen Teil
du zeigen willst. Du kannst die Platzhalter schon benutzen, musst es aber
nicht. Bei einem PR steht der gemeinsame Projektordner einmal in den
[Metadaten](catalog/articles/). Alle Pfade sind relativ zu diesem Ordner.
Im Beispielabschnitt des Artikels kommt zuerst ein erklärender Absatz, dann
der Platzhalter auf einer eigenen Zeile, jeweils mit einer Leerzeile dazwischen:

| Was soll erscheinen? | Platzhalter |
| --- | --- |
| Vollständige C#- oder XAML-Datei | `{{code path="PropertiesView.axaml"}}` |
| Benannter Abschnitt einer Datei | `{{code path="StatusBadge.cs" region="property-declarations"}}` |

Für einen Ausschnitt markierst du Anfang und Ende direkt im Originalcode:
in C# mit `// casebook:begin property-declarations` und
`// casebook:end property-declarations`, in XAML mit
`<!-- casebook:begin property-declarations -->` und
`<!-- casebook:end property-declarations -->`. Jede Markierung steht in einer
eigenen Zeile. Verwende pro Datei eindeutige Namen. Die Markierungen sind nicht
Teil eines kopierten Ausschnitts. Bei der vollständigen Datei bleibt der
Originaltext unverändert. Absolute Pfade, Links, Zeilennummern und Dateien
außerhalb des Beispielprojekts sind nicht zulässig. Tippfehler, fehlende
Dateien und fehlende Ausschnitte stoppen den Build.

### Ein fertiges Beispiel nachvollziehen

Der Platzhalter im Markdown nennt nur `StatusBadge.cs` und `property-declarations`. Der Builder liest `"project": "control-basics"` aus den [Artikelmetadaten](catalog/articles/property-system.json). Damit sucht er unter `examples/control-basics/`, nicht neben der Markdown-Datei. In `StatusBadge.cs` nimmt er den Code zwischen den beiden Marken für `property-declarations`. Genau diesen Text bekommst du über **Kopieren** auf der veröffentlichten Seite.

Im Artikel [Styled und Direct Properties](docs/de/articles/property-system.md)
bindet der erste Platzhalter den Abschnitt mit den Property-Deklarationen ein.
Die beiden folgenden Platzhalter zeigen die Dateien der View vollständig.
Öffne dazu [StatusBadge.cs](examples/control-basics/StatusBadge.cs) mit den
Markierungen und [die veröffentlichte Beispielseite](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/property-system/#example).
Der Abschnitt verlinkt auch das vollständige Projekt. Für eine lokale Vorschau:
[Build- und Prüfanleitung](site/README.md).

### Wenn der Build einen Fehler meldet

| Meldung (Auszug) | Was du prüfst |
| --- | --- |
| `Invalid code include` | Schreibe den Platzhalter ohne Backticks in einen eigenen Absatz. Verwende gerade doppelte Anführungszeichen. Für `path` sind relative `.cs`- und `.axaml`-Dateien erlaubt, zum Beispiel `Controls/StatusBadge.cs`. |
| `missing file or path outside owned example files` | Prüfe zuerst `project` in den Metadaten und dann den Pfad ab diesem Beispielordner. Gib Ordner und Dateiname genau wie im Repo an. |
| `unknown region` | Vergleiche `region` im Artikel mit beiden Markierungen im Quellcode. Verwende denselben Namen in Kleinbuchstaben, etwa `property-declarations`, und lasse zwischen den Marken mindestens eine Codezeile. |
| `language versions must include the same code in the same order` | Vergleiche für jeden Block `path` und, falls vorhanden, `region` in beiden Fassungen. Die Erklärung darf sich unterscheiden, Reihenfolge und Ausschnitte nicht. |

Diese Regeln gelten für Artikel im Repository. Für einen ersten Entwurf in einem Issue reichen weiterhin eine Sprache, ein Dateilink und der Hinweis, welchen Teil du zeigen möchtest.
