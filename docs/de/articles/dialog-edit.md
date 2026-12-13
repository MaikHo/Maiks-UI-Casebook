# Dialog-Entwurf: Erst beim Bestätigen übernehmen

Das Hauptfenster zeigt den bestätigten Anzeigenamen. Im Dialog darfst du etwas anderes eingeben, ohne ihn zu ändern. Abbrechen oder das Fenster schließen behält den alten Wert. Eine leere Eingabe bleibt mit Hinweis im Dialog. Erst eine gültige Bestätigung ändert den Anzeigenamen.

## Was gehört wohin? <!-- casebook:type-and-api -->

Das Datenobjekt `DisplayProfile` speichert den bestätigten Namen. `MainWindowModel` besitzt dieses Objekt. `EditNameModel` startet mit einer Textkopie und hält den Entwurf getrennt. Das Hauptfenster erhält sein ViewModel beim Initialisieren; es übergibt dem Dialog einen eigenen `DataContext`. Der Dialog meldet ein Ergebnis zurück, statt das Hauptmodell direkt zu verändern.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/dialog-edit`. Wähle **Edit display name**. Tippe einen neuen Namen, brich ab, und öffne den Dialog erneut. Der alte Name ist noch da. Bestätige eine gültige Änderung und öffne erneut: Jetzt startet der Dialog mit dem bestätigten Namen.

## Dateien in Lesereihenfolge <!-- casebook:example -->

1. `DisplayProfile.cs` enthält Datenobjekt und die zwei kleinen ViewModels.

{{code path="DisplayProfile.cs" region="dialog-model"}}

2. `MainWindow.axaml` zeigt den bestätigten Wert. `MainWindow.axaml.cs` ist die schmale Verbindung zur Fenster-API: Es startet den Dialog mit Owner und wartet auf ein optionales Ergebnis.

{{code path="MainWindow.axaml" region="owner-view"}}

{{code path="MainWindow.axaml.cs" region="dialog-invocation"}}

3. `EditNameWindow.axaml` bindet das Textfeld an den Entwurf. Die Ereignisse in `EditNameWindow.axaml.cs` schließen nur mit gültigem Ergebnis oder ohne Ergebnis. Der akzeptierte Wert gelangt erst nach Rückkehr über `Apply` ins Hauptfenster.

{{code path="EditNameWindow.axaml" region="dialog-view"}}

{{code path="EditNameWindow.axaml.cs" region="dialog-buttons"}}

[Vollständiges Beispielprojekt](../../../examples/dialog-edit/README.de.md) · [Validierung und Entwurf innerhalb einer View](https://maikho.github.io/Maiks-UI-Casebook/de/examples/display-name-validation/)

## Prüfung und Grenzen <!-- casebook:verification -->

Der Headless-Test prüft Binding, Abbrechen, Schließen ohne Ergebnis, leere Eingabe, Bestätigung und einen frisch geöffneten Entwurf. CI-Nachweis im PR. Native Modalität, Fokus, Fenstertasten und Screenreader sind nicht Gegenstand dieses Tests.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: ShowDialog und Rückgabewert](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L1082-L1168).
