# Grenzwert bearbeiten und bewusst übernehmen

Das Eingabefeld darf sich ändern, ohne dass der verwendete Grenzwert sofort mitwandert. Im Reiter Threshold prüft das ViewModel einen Entwurf, bevor der Button ihn übernimmt. Der Prozentwert ist fiktiv: Das Beispiel schreibt keine Datei und steuert kein Gerät.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Der Reiter startet mit 40 %. Gib 65 ein und bestätige die Eingabe mit Enter. Die Zeile Applied bleibt bei 40 %, bis du auf Apply klickst. Bei 95 % bleibt der übernommene Wert bei 65 %, die Erklärung zeigt den erlaubten Bereich und der Button ist deaktiviert. Ein leerer Entwurf wird ebenfalls abgelehnt. Die Anwendungsregel erlaubt 10 bis 90 % einschließlich der Grenzen.

## Wo der Zustand liegt <!-- casebook:state -->

`Draft` ist der bearbeitbare Entwurf. Er kann leer sein, deshalb ist der Typ `decimal?`. `Applied` ist der bestätigte Wert. Das Zahlenfeld erlaubt zunächst 0 bis 100; die engere Anwendungsregel liegt im ViewModel. Der Setter meldet, dass sich Hinweis und Ausführbarkeit geändert haben. Der Command prüft die Regel auch beim Aufruf ohne Button.

## Beispiel: XAML, View und ViewModel verbinden <!-- casebook:example -->

**ViewModel:** Der Entwurf, der bestätigte Wert und der Command gehören zusammen. Erst `Apply` ändert `Applied`.

{{code path="ThresholdViewModel.cs"}}

**View-Code:** Der Konstruktor erstellt das Objekt und setzt `DataContext`. `x:DataType` im XAML beschreibt nur den erwarteten Typ, nicht die Erzeugung des Objekts.

{{code path="ThresholdView.axaml.cs"}}

**XAML:** `Value` und `Draft` sind per TwoWay verbunden. `Hint` und `AppliedText` fließen zur Anzeige. Der Button bindet an `ApplyCommand`; dazu ist kein Click-Handler nötig.

{{code path="ThresholdView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Eingabe und Übernehmen sind zwei Schritte <!-- casebook:state-trace -->

Enter bestätigt im Beispiel den Text im Zahlenfeld. Der daraus entstandene `Value` gelangt per TwoWay-Binding in `Draft`. Erst der Aufruf von `ApplyCommand` ändert `Applied`. Die Tabelle liest sich von oben nach unten:

| Aktion | `Draft` | `Applied` | Übernehmen möglich? |
| --- | ---: | ---: | --- |
| Beispiel öffnen | 40 | 40 | Ja |
| 65 eingeben und Enter drücken | 65 | 40 | Ja |
| Apply klicken | 65 | 65 | Ja |
| 95 als Wert eintragen | 95 | 65 | Nein, außerhalb der Fachgrenzen |
| Entwurf leeren | `null` | 65 | Nein, Wert fehlt |
| 10 als Wert eintragen | 10 | 65 | Ja, untere Grenze erlaubt |
| Apply klicken | 10 | 10 | Ja |

Wenn `Draft` korrekt ankommt, Apply aber nicht freigegeben wird, prüfe zuerst `ApplyCommand.CanExecute` und das Signal `CanExecuteChanged`. Bleibt nur der Anzeigetext stehen, prüfe die Meldung für `AppliedText`. Siehe auch [Button: Wenn der Command nicht läuft](https://maikho.github.io/Maiks-UI-Casebook/de/controls/button/#command-checks).

## Herkunft und Prüfnachweis <!-- casebook:verification -->

Eigenständiger MIT-Beispielcode, keine übernommenen Assets, keine neuen Pakete. Projekt: Avalonia 12.2.1 und .NET 10. Das Headless-Testprogramm prüft einen getippten Wert mit Enter, den Datenfluss über die Value-Eigenschaft und den echten Apply-Button. Es prüft auch den leeren Entwurf und die direkte Command-Ausführung bei ungültigem Wert. Dezimaltrennzeichen und ein natives Fenster wurden nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: NumericUpDown und nullable Value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs)
- [Avalonia 12.2.1: Button kombiniert IsEnabled und CanExecute](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L203-L206). Im Test ist `IsEffectivelyEnabled` maßgeblich; `IsEnabled` allein ist nicht der wirksame Zustand.
- [Avalonia: Enter bestätigt den Eingabetext](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NumericUpDown/NumericUpDown.cs#L494-L503)
