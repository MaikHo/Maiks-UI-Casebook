# Optionale Entwicklerdiagnose: Scroll-Provider der ListBox

Zwei versionierte Projekte kompilieren dieselbe eigene MIT-Datei `Program.cs` gegen Avalonia.Headless 12.2.1 beziehungsweise 12.2.2. 16 künstliche, gleich hohe ListBoxItems, ein nicht virtualisiertes StackPanel und ein ausdrücklich registrierter `PART_ScrollViewer` bilden eine überschaubare Testansicht. Der Peer wird vor dem Layout abgefragt. Sein `IScrollProvider` soll auf 50 % scrollen; ein direkt gesetzter ScrollViewer-Offset von 70 ist die Positivkontrolle. Anschließend wird das Template ausgetauscht und über denselben Provider 100 % angefordert. Die Assertions vergleichen tatsächlich gemessene Ausdehnung und sichtbaren Ausschnitt, Offsets, gemeldete Prozentwerte und die alten und neuen Template-Teile. Das ist keine Empfehlung, produktive ListBox-Templates durch dieses Diagnose-Template zu ersetzen.

Im Repository-Hauptverzeichnis:

```sh
dotnet restore tests/listbox-scroll-provider/old --locked-mode
dotnet run --project tests/listbox-scroll-provider/old --no-restore -c Release
dotnet restore tests/listbox-scroll-provider/new --locked-mode
dotnet run --project tests/listbox-scroll-provider/new --no-restore -c Release
```

Beide messen Extent 400 und Viewport 120. In 12.2.1 meldet der Provider false und −1, der Offset bleibt bei 0, obwohl ein direkt am ScrollViewer gesetzter Offset von 70 funktioniert. Der Provider meldet weiterhin −1. In 12.2.2 meldet er true und 0, setzt Offset 140 bei 50 %, meldet nach dem direkt gesetzten Offset 70 genau 25 % und setzt den neuen Viewer bei 100 % auf 280; der alte Viewer behält seinen vorherigen Offset. Abweichungen lösen eine Exception aus. Linux x64, SDK 10.0.404 / Runtime 10.0.15; ausschließlich Headless, kein nativer Eingabe-, UIA-/AT-SPI-Adapter- oder Screenreader-Test.

## Abhängigkeiten und Herkunft

Beide Paketgraphen sind identisch mit den jeweiligen gesperrten Graphen der bestehenden ScrollBar-Diagnose. Tatsächlich geprüfte nuspec-Lizenzdeklarationen: MIT für Avalonia, Avalonia.Headless, Avalonia.Fonts.Inter, Avalonia.HarfBuzz, Avalonia.Remote.Protocol (12.2.1 bzw. 12.2.2), HarfBuzzSharp 8.3.1.3, dessen vier NativeAssets-Pakete, MicroCom.Runtime 0.11.7 und Buildwerkzeug Avalonia.BuildServices 12.0.0. Dies belegt nicht die Lizenz aller enthaltenen Fonts oder nativen Assets. Es werden keine fremden Quelldateien, Bilder, Fonts, nativen Binärdateien oder Diagnose-Buildartefakte übernommen oder ausgeliefert. Reguläre Beispiele und Lieferabhängigkeiten bleiben unverändert.
