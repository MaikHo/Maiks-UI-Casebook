# Routed Events: drei Controls im Baum

[English](README.md)

Mit dem .NET-10-SDK aus dem Repository-Hauptverzeichnis beide gesperrten Projektvarianten ausführen:

```sh
dotnet restore examples/routed-events/old/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/routed-events/old/Probe.csproj
dotnet restore examples/routed-events/new/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/routed-events/new/Probe.csproj
```

Dieselbe `Program.cs` erzeugt einen künstlichen Baum StackPanel → Border → Button auf dem Headless-Dispatcher. Das Programm löst eigene Routed Events ausdrücklich am Button aus, zeichnet den tatsächlichen Handler-Sender auf, prüft die Source-Identität und kontrolliert die genaue Reihenfolge. Beide Varianten erwarten sechs Tunnel-/Bubble-Schritte, ein behandeltes Tunnelereignis mit nur noch dem vorgesehenen Bubble-Beobachter, einen regulären Bubble-Aufruf bei Standardregistrierung und einen direkten Aufruf. Keine Zeiger-, Tastatur-, native Fenster- oder Fachaktion wird simuliert. Ein separates ViewModel ist nicht nötig. MIT; beide bestehenden Paketgraphen werden ohne neue Paket-/Versionspaare wiederverwendet.

Vier weitere Fälle prüfen die Änderung von Instanzhandlern während des Tunnels: zwei alte Bubble-Aufrufe bleiben in der laufenden Route, erst die nächste Route enthält den neuen Handler. Der deaktivierte Guard wird in der aktuellen Route noch aufgerufen, führt aber keine simulierte Wirkung aus.
