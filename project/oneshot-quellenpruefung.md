# One-Shots: Quellenprüfung und eigenes Beispiel

Prüfstand 10.12.2026. **Nicht übernommen** wurden Dateien, Bilder, Schriftarten,
Icons, fertige Programme und Paketabhängigkeiten aus den One-Shot-Beispielen.
Die Galerie eignet sich als Ideenquelle. Ein MIT-Hinweis im Stamm ersetzt
keinen Nachweis für einzelne eingebettete Assets oder Laufzeitpakete.

| Quelle | Geprüft | Entscheidung |
| --- | --- | --- |
| [Avalonia One-Shots, Stamm-Lizenz](https://github.com/AvaloniaUI/avalonia.oneshots/blob/3145e6fb6ddc148ce7ac2f0e690b5f3a179a403f/LICENSE) und [RelayDesk](https://github.com/AvaloniaUI/avalonia.oneshots/blob/3145e6fb6ddc148ce7ac2f0e690b5f3a179a403f/samples/api-client-webhook-inspector/RelayDesk/RelayDesk.csproj) | Quellstand `3145e6f`; das Projekt bindet Charts, TreeDataGrid, zusätzliche Themes, Schriftpakete und eigene Assets ein. [Charts sind laut Avalonia für Pro](https://docs.avaloniaui.net/controls/data-display/charts). Die [eingebettete IBM-Plex-Schrift](https://github.com/AvaloniaUI/avalonia.oneshots/blob/3145e6fb6ddc148ce7ac2f0e690b5f3a179a403f/samples/api-client-webhook-inspector/RelayDesk/Assets/Fonts/OFL.txt) trägt ausdrücklich OFL, nicht MIT. | Projekt nicht als MIT-only-Beispiel übernehmen. Nur den Gedanken Liste plus Detailansicht als Ausgangspunkt für ein unabhängiges Lehrbeispiel verwenden. |
| [Avalonia.Samples, Stamm-Lizenz](https://github.com/AvaloniaUI/Avalonia.Samples/blob/105a2fed7d0b136c9f8ab37da58e38ba32b0f4aa/LICENSE) und [Beispielübersicht](https://github.com/AvaloniaUI/Avalonia.Samples/blob/105a2fed7d0b136c9f8ab37da58e38ba32b0f4aa/README.adoc) | MIT-Hinweis am geprüften Commit. Die Übersicht bezeichnet die Einzelprojekte als Lehrbeispiele zu einzelnen Themen. | Lesereferenz für weitere Kandidaten. Keine Dateiübernahme und keine pauschale Freigabe sämtlicher Projekte oder ihrer transitiven Pakete. |
| [One-Shot-Galerie](https://avaloniaui.net/ai/one-shots) | Anbieterbeschreibung und öffentliche Beispiele, kein eigener Nachvollzug der Generierung. | Nicht als Nachweis für reproduzierbare Generierung, vollständige Tests oder native Produktreife verwenden. |

## Eigene Arbeitsliste im Casebook

- Stabile ID `work-queue`, Herkunft `original`; alle drei neuen C#-/XAML-Dateien
  sind eigener Casebook-Quellcode. Die [Quellmetadaten](../catalog/articles/work-queue.json)
  vermerken die Ideenquelle, nicht eine Codeübernahme.
- Das Beispiel erweitert das vorhandene [Control-Basics-Projekt](../examples/control-basics/README.de.md)
  mit Avalonia 12.2.1 / .NET 10. Die Projektdateien und Lockfiles bleiben gleich.
  Kein neues Paket, keine neue Schrift, kein externer Dienst.
- GitHub Pages liefert Markdown-Inhalte, JavaScript/CSS und gerenderte Codeblöcke,
  **keine** .NET-Pakete, nativen Bibliotheken oder Anwendungs-Binärdateien aus.
  Wer das Beispiel lokal startet, stellt die bestehenden gesperrten Projektabhängigkeiten
  wieder her. Eine Zulassung ihrer vollständigen Binärdistribution ist nicht Gegenstand
  dieser Veröffentlichung. Dafür wäre die Datei- und Lizenzprüfung des konkreten
  Publish-Artefakts eine separate Freigabebedingung.
- Die neue Headless-Prüfung prüft Auswahl, Filter und Detailtext. Sie ist keine
  native Vorschau und ersetzt keine Abnahme unter Windows, macOS oder Linux-Desktop.
