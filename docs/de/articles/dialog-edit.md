# Dialog-Entwurf: Erst beim Bestätigen übernehmen

Das Hauptfenster zeigt den bestätigten Anzeigenamen. Im Dialog darfst du etwas anderes eingeben, ohne ihn zu ändern. Abbrechen oder das Fenster schließen behält den alten Wert. Eine leere Eingabe bleibt mit Hinweis im Dialog. Erst eine gültige Bestätigung ändert den Anzeigenamen.

## Was gehört wohin? <!-- casebook:type-and-api -->

Das Datenobjekt `DisplayProfile` speichert den bestätigten Namen. `MainWindowModel` besitzt dieses Objekt. `EditNameModel` startet mit einer Textkopie und hält den Entwurf getrennt. Das Hauptfenster erhält sein ViewModel beim Initialisieren; es übergibt dem Dialog einen eigenen `DataContext`. Der Dialog meldet ein Ergebnis zurück, statt das Hauptmodell direkt zu verändern.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/dialog-edit`. Wähle **Edit display name**. Tippe einen neuen Namen, brich ab, und öffne den Dialog erneut. Der alte Name ist noch da. Bestätige eine gültige Änderung und öffne erneut: Jetzt startet der Dialog mit dem bestätigten Namen.

## Dateien in Lesereihenfolge <!-- casebook:example -->

`DisplayProfile.cs` enthält Datenobjekt und die zwei kleinen ViewModels.

{{code path="DisplayProfile.cs" region="dialog-model"}}

`MainWindow.axaml` zeigt den bestätigten Wert.

{{code path="MainWindow.axaml" region="owner-view"}}

`MainWindow.axaml.cs` öffnet den Dialog mit dem Hauptfenster als Owner. Erst wenn ein Ergebnis zurückkommt, übernimmt `Apply` den bestätigten Wert.

{{code path="MainWindow.axaml.cs" region="dialog-invocation"}}

`EditNameWindow.axaml` bindet das Textfeld an den getrennten Entwurf.

{{code path="EditNameWindow.axaml" region="dialog-view"}}

`EditNameWindow.axaml.cs` schließt mit einem gültigen Ergebnis oder beim Abbrechen ohne Ergebnis. Bei ungültiger Eingabe bleibt der Dialog geöffnet.

{{code path="EditNameWindow.axaml.cs" region="dialog-buttons"}}

[Vollständiges Beispielprojekt](../../../examples/dialog-edit/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

In [Validierung und Entwurf innerhalb einer View](https://maikho.github.io/Maiks-UI-Casebook/de/examples/display-name-validation/) bleibt der Entwurf in derselben Ansicht; hier hat der Dialog einen eigenen `DataContext`.

Der Headless-Test prüft Binding, Abbrechen, Schließen ohne Ergebnis, leere Eingabe, Bestätigung und einen frisch geöffneten Entwurf. CI-Nachweis im PR. Native Modalität, Fokus, Fenstertasten und Screenreader sind nicht Gegenstand dieses Tests.

## Schließveto und DialogResult sind getrennte Zustände <!-- casebook:closing-result -->

Das Beispiel installiert keinen `Closing`-Handler, der das Schließen verhindert. Sobald du etwa eine Rückfrage zu ungespeicherten Änderungen ergänzt, reicht es aber nicht mehr, nur auf den Rückgabewert zu schauen: Avalonia 12.2.1 speichert das Argument von `Close(result)`, **bevor** es die `Closing`-Ereignisse auswertet. Setzt ein Handler `e.Cancel = true`, bleibt der Dialog geöffnet; die Task von `ShowDialog<T>()` bleibt offen. Der bereits gespeicherte Rückgabewert wird dabei nicht zurückgesetzt. Das parameterlose `Close()` setzt ihn ebenfalls nicht zurück.

| Aktion im selben Dialog | Dialog/Task | Bestätigtes Profil im Hauptfenster |
| --- | --- | --- |
| Start mit Blair | offen / nicht abgeschlossen | Blair |
| Confirm mit „Vetoed result“, erstes `Closing` abgewiesen | offen / nicht abgeschlossen | Blair |
| Danach Cancel im Beispiel (`Close()`), Schließen erlaubt | geschlossen / abgeschlossen | **Vetoed result** (übernommener alter Rückgabewert) |
| Neuer Dialog, erneutes Veto bei „Second vetoed result“ | offen / nicht abgeschlossen | Vetoed result |
| Danach explizit `Close(null)`, Schließen erlaubt | geschlossen / abgeschlossen mit null | Vetoed result (unverändert) |

Die angegebenen Profilwerte stammen aus der tatsächlichen Headless-Diagnose und sind keine Empfehlung, einen abgewiesenen Entwurf zu übernehmen.

**Designregel für die Praxis:** Führe Validierung, Rückfrage und fachliche Freigabe vor dem endgültigen `Close(accepted)` durch. Solange eine Bestätigung noch abgewiesen werden kann, soll das Fenster keinen endgültigen Ergebniswert setzen. Ein eigener Abbrechen-Button kann bei einem nullable Referenztyp bewusst `Close(null)` verwenden. Das ist keine Garantie für natives Schließen über die Titelleiste, den Owner oder weitere Handler: diese Pfade müssen in einer Anwendung mit Schließveto separat entworfen und getestet werden. Die Fachlogik darf eine ausstehende Bestätigung nicht allein aus dem bloßen Start eines Schließvorgangs ableiten.

Die [reproduzierbare Diagnose](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/dialog-edit-headless/Program.cs) verwendet dieselben Views und ViewModels wie oben; nur der Test installiert pro Versuch einen zusätzlichen Handler, der den ersten Schließversuch ablehnt. Der zweite Versuch läuft in einem neuen Dialog. `dotnet restore tests/dialog-edit-headless --locked-mode` und `dotnet run --project tests/dialog-edit-headless --configuration Release --no-restore` prüfen beide Gegenfälle zusätzlich zum normalen Ablauf. Keine neue Beispielabhängigkeit, keine native Plattform-/Titelleisten-/Screenreader-Prüfung.

## Quellen <!-- casebook:sources -->

[Avalonia 12.2.1: ShowDialog und Rückgabewert](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L1082-L1168).

[Avalonia 12.2.1: Close, Close(result) und Schließabbruch](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L567-L678).
