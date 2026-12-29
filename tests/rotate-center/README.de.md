# Optionale Entwicklerdiagnose: Änderung des Drehpunkts

Zwei isolierte .NET-10-Projekte kompilieren dieselbe eigene MIT-Program.cs gegen Avalonia.Headless 12.2.1 bzw. 12.2.2. Kein ViewModel nötig: RotateTransform ist das beobachtete Objekt. Ein öffentlicher Changed-Handler aktualisiert eine zuvor gespeicherte Matrix. Die Diagnose transformiert denselben Punkt (10,0) mit der frisch gelesenen und der gespeicherten Matrix. Sie vergleicht dabei sowohl mathematische Werte als auch Anzahl der Ereignisse.

Vom Repository-Stamm:

```sh
dotnet restore tests/rotate-center/old --locked-mode
dotnet run --project tests/rotate-center/old --no-restore -c Release -- old
dotnet restore tests/rotate-center/new --locked-mode
dotnet run --project tests/rotate-center/new --no-restore -c Release -- new
```

Erwartet: Nach CenterX=10 und CenterY=5 bei Winkel 90° ergibt die direkt gelesene Matrix (15,5). In 12.2.1 bleibt die ereignisgebundene Matrix bei (0,10), in 12.2.2 folgt sie der neuen Matrix. Erneutes Setzen von CenterY=5 löst kein weiteres Changed aus. Angle=180 aktualisiert beide; die separate MatrixTransform-Kontrolle meldet die erste Translation einmal. Abweichungen lösen eine Ausnahme aus.

Linux x64, SDK 10.0.404, Runtime 10.0.15; ausschließlich öffentliche Objekt-API in einer Headless-Umgebung, kein visuelles Control, kein Frame- oder nativer Fenstertest. Identische Lock-Dateien wie bei der vorhandenen [Track-Diagnose](../track-drag-timing/README.de.md); dort stehen die geprüften Paket-MIT-Deklarationen und ihre Grenzen. Keine neue Lieferabhängigkeit, keine Fremdcode- oder Assetübernahme, keine Binärveröffentlichung.
