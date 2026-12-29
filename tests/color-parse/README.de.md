# Optionale Entwicklerdiagnose: Color.TryParse und SolidColorBrush

Zwei gesperrte .NET-10-Projekte kompilieren dieselbe eigene MIT-Datei Program.cs mit Avalonia.Headless 12.2.1 bzw. 12.2.2. Das Programm liest künstliche Farbangaben ein, setzt den Farbwert in einen SolidColorBrush und prüft dessen ARGB-Wert. Für diese Wertdiagnose ist kein Fenster und kein ViewModel erforderlich.

Im Repository-Stamm:

```sh
dotnet restore tests/color-parse/old --locked-mode
dotnet run --project tests/color-parse/old -c Release --no-restore -- old
dotnet restore tests/color-parse/new --locked-mode
dotnet run --project tests/color-parse/new -c Release --no-restore -- new
```

Zehn geprüfte Fälle je Paket: drei identische gültige Kontrollen, sechs abweichende Werte außerhalb 0..1 bzw. 0..100 % und ein abgelehnter numerischer RGB-Wert. In 12.2.1 hängt die Konvertierung außerhalb des Bytebereichs vom Runtime-Verhalten ab; die angegebenen Werte gelten für den geprüften Linux-x64-Lauf (.NET SDK 10.0.404, Runtime 10.0.15). 12.2.2 klemmt Alpha und Prozentwerte explizit. Das ist keine Prüfung aller CSS-Formate und keine Anwendungseingabevalidierung. Keine Headless-Plattforminitialisierung, Fenster, gerenderte Farbe oder native Ausführung. Lockfiles identisch zur [Track-Diagnose](../track-drag-timing/README.de.md); überprüfte MIT-Paketdeklarationen, keine neue Lieferabhängigkeit oder fremder Code.
