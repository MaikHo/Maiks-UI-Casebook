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
