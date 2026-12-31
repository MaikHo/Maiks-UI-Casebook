# Richtungs- und Offset-Probe

Vom Repository-Stamm mit .NET 10 SDK ausführen:

```sh
dotnet restore tests/shadow-direction/old/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project tests/shadow-direction/old/Probe.csproj -- old
dotnet restore tests/shadow-direction/new/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project tests/shadow-direction/new/Probe.csproj -- new
```

Vier Winkel bei Tiefe 8, expliziter X/Y-Schnappschuss als Kontrollfall und direkt erzeugter unveränderlicher 45°-Effekt. Beide Profile prüfen die Werte mit Toleranz 0,000001 und geben sie gerundet aus. Das alte Verhalten wird für die alte Version bewusst geprüft, nicht empfohlen. Die beiden unveränderten Paketgraphen stammen aus vorhandenen Diagnoseprofilen. Keine Plattforminitialisierung, Pixel-, Rendering- oder Native-Prüfung und kein neues ausgeliefertes Paket.
