# Avalonia Control Basics

[English](README.md)

Starte aus dem Hauptordner mit .NET 10 SDK und einer Desktop-Sitzung:

```sh
dotnet restore examples/control-basics --locked-mode
dotnet run --project examples/control-basics --no-restore
```

- **Button:** Klicke auf Save. Der Status wechselt zu „Saved 1 time(s)“. Es wird keine Datei gespeichert.
- **Binding:** Tippe einen Namen ein und beobachte den Gruß, ohne das Feld zu verlassen.
- **Layout:** Vergrößere das Fenster und vergleiche die Spalte der Beschriftungen mit der des Textfelds.
- **Property System:** Vergleiche „From style“ und „Local“. Die Direct Property zeigt die Länge der jeweiligen Beschriftung.
- **TemplatedControl:** Klicke auf Activate. Der benannte Button im Template ruft das Verhalten des Controls auf.

`Program.cs` startet das Fenster und verbindet die Beispielansichten als Reiter.
Den Beispielcode stellt das Casebook unter MIT bereit. Die Avalonia-Pakete
(12.2.1) werden per NuGet bezogen, nicht von GitHub Pages als Binärdateien ausgeliefert.

`Work Queue` zeigt Filter, Auswahl und Detail in einem kleinen eigenständigen Fall. Der Bestand ist fiktiv; beim Filterwechsel wird die alte Auswahl bewusst gelöscht. Eine nachträgliche Zuweisung eines nicht sichtbaren Objekts wird ignoriert; die gültige Auswahl bleibt erhalten.

Threshold trennt Entwurf und bestätigten Grenzwert. Ändere 40 auf 65, übernimm mit Apply und prüfe dann den ungültigen Wert 95.

**Output Profile:** Wähle ein Profil in der ComboBox. Im Feld steht der Name; die Details kommen aus dem ausgewählten Objekt.

**ToggleSwitch:** Schalte die Vorschau ein und wieder aus. Der Text beschreibt nur den aktuellen Zustand im Fenster; es wird nichts gespeichert.

Display Name zeigt Fehler beim Tippen. Ein ungültiger Entwurf ändert den zuletzt übernommenen Anzeigenamen nicht.

Slider zeigt den Vorschauwert in Prozent. Fokussiere den Regler und benutze die Pfeiltasten. Es wird nichts gespeichert.

Async Preview zeigt den Unterschied zwischen einem Abbruchsignal und der Entscheidung, welches Ergebnis angezeigt werden darf. Starte A, brich ab und starte anschließend B.

ProgressBar zeigt zuerst eine unbekannte Gesamtmenge, danach 1 von 4 und 4 von 4. Klicke zweimal auf **Next demo step**.

**CheckBox:** Klicke dreimal auf die Entwurfsauswahl: Nein → Ja → Unentschieden → Nein. Die zweite CheckBox bleibt zweistufig und filtert keine echten Daten.

**RadioButton:** Wähle Compact oder Detailed über beide Spalten hinweg. Export preview bleibt unabhängig. Die unbenannten A/B-Paare gelten jeweils nur in ihrer Zeile.

**DatePicker:** Optionales Prüfdatum wählen, bestätigen und löschen. Eine leere Auswahl ist kein heutiges Datum.
**CalendarDatePicker:** Datum als yyyy-MM-dd eingeben und mit Enter bestätigen. Eine ungültige Eingabe lässt das zuvor bestätigte Datum unverändert.

**TimePicker:** Eine optionale Uhrzeit wählen, eine Änderung verwerfen oder die Uhrzeit zurücksetzen.
**MaskedTextBox:** Pflicht- und optionale Ziffern eingeben und eine davon unabhängige Fachregel prüfen.

**TabControl:** Öffne im Beispiel-Reiter zuerst General, dann Display. Reiterkopf und Inhalt stammen aus demselben ausgewählten Datenobjekt, verwenden aber verschiedene Templates.

**TreeView:** Klappe Guides auf und wähle Setup oder Appearance. Die Auswahl ist ein Datenobjekt, nicht die Nummer einer sichtbaren Zeile.

**AutoCompleteBox:** Tippe einen Teil eines Titels, wähle einen Vorschlag und prüfe die ID des ausgewählten Themenobjekts.

**SplitButton:** Starte die PDF-Vorschau mit dem Hauptbutton. Öffne dann das Menü: Erst der Eintrag für Text ändert den Status. Keine Datei wird erzeugt.

**ToggleSplitButton:** Schalte Preview mit dem Hauptteil ein/aus und wähle Detail mode separat im Flyout. Der Hauptcommand beobachtet den neuen Zustand; Öffnen und alternative Wahl toggeln nicht.

**ScrollViewer:** Springe zum letzten Prüfschritt und zurück. Erhöhe die Fensterhöhe und beobachte, wann kein Scrollen mehr nötig ist.

**MenuItem:** Öffne die Vorschau über das Menü oder mit Ctrl+P. Schalte die Freigabe aus und vergleiche beide Wege. Derselbe Reiter zeigt Haupt- und Untermenü; das Öffnen von File löst noch keine Vorschau aus.

**GridSplitter:** Ziehe den Teiler zwischen Quellen und Vorschau. Bewege ihn auch mit den Pfeiltasten und probiere die Mindestbreite aus.

**Calendar:** Wähle im Juni 2027 den 14. und 16. für einen zusammenhängenden Bereich. Ein Klick auf den gesperrten 18. ändert die Auswahl nicht.

**RepeatButton:** Halte die Taste, bis die Vorschau weiterschaltet. Lassen sich die Schritte nach dem Loslassen noch ändern? Bei 8 ist Schluss.

**TextBlock:** Vergleiche Umbruch und einzeilige Ellipse bei 140 Layouteinheiten; derselbe vollständige Text liegt beiden zugrunde.

**SelectableTextBlock:** Markiere `abc-017` im Diagnosetext. Prüfe die zweite Zeile und kopiere die Auswahl mit dem Kürzel deiner Plattform.

**SplitView:** Schalte **Tools** ein und aus. Die Vorschau bleibt sichtbar.

**TabStrip:** Reiterwahl als Objekt und separat gebundener Inhaltsbereich.

**Viewbox:** Dasselbe Kind einpassen, zuschneiden, verzerren oder nicht vergrößern.

**ItemsControl:** Zwei Statuskarten nutzen dieselbe Vorlage, ohne Auswahl; Approve review ersetzt den unveränderlichen Review-Record und aktualisiert seine Karte.

**Label:** Alt+T oder ein Klick auf Group setzt den Fokus ins jeweilige Feld.

**TextBox:** Enter fügt in Notes, aber nicht in Title einen Zeilenwechsel ein. Reference lässt sich nicht bearbeiten.

## ToggleButton: Zwei- und Dreizustand

Öffne den Reiter **ToggleButton** und klicke beide Schaltflächen. Die erste wechselt zwischen ein und aus, die zweite durchläuft auch den unbestimmten Zustand. XAML und View-Konstruktor stehen in der [Control-Referenz](../../docs/de/articles/toggle-button.md).

## Border: Rahmen und Innenabstand

Öffne **Border** und vergleiche Rahmenstärke, Innenabstand und Außenabstand. Die Beispielausschnitte stehen in der [Control-Referenz](../../docs/de/articles/border.md).

## DockPanel: Kopfzeile, Werkzeuge und Inhalt

Öffne **DockPanel**. Zuerst wird oben eine Zeile abgeteilt, dann links die Werkzeugleiste. Der letzte Bereich füllt den Rest. Siehe [Control-Referenz](../../docs/de/articles/dock-panel.md).

## UniformGrid: Gleich große Kacheln

Öffne **UniformGrid**. A steht rechts oben, B und C darunter. Die ausgeblendete Kachel verbraucht keinen Platz. Siehe [Control-Referenz](../../docs/de/articles/uniform-grid.md).

Im Reiter **Image** werden dieselbe lokale Zeichnung und zwei Stretch-Varianten verglichen. [Image-Referenz](../../docs/de/articles/image.md)

Im Reiter **PathIcon** erscheint dieselbe Vektorform in zwei Farben neben sichtbaren Schaltflächenbeschriftungen. [PathIcon-Referenz](../../docs/de/articles/path-icon.md)

**HyperlinkButton:** Adresse eingeben und bewusst auf Open help address klicken. Nur HTTPS zum Dokumentationshost mit Standardport und ohne Benutzerinfo ist erlaubt; ein erlaubter Klick kann den Systembrowser starten. Headless prüft ausschließlich den kontrollierten Ersatz-Aufruf. [Control-Referenz](../../docs/de/articles/hyperlink-button.md).
