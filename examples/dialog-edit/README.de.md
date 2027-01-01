# Anzeigenamen im Dialog bearbeiten

Mit .NET 10: `dotnet run --project examples/dialog-edit`. Kein Speichern in Dateien, keine Abhängigkeiten über den bestehenden Avalonia-Stack hinaus.

Der Abbrechen-Button übergibt ausdrücklich `Close(null)`, damit ein zuvor abgewiesenes Schließen keinen alten Rückgabewert übernimmt. Der Test injiziert ein Schließveto; die normale Beispiel-App tut dies nicht.
