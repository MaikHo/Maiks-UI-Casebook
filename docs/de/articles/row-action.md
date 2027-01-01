# Zeilenaktion: Den geklickten Datensatz an den Command übergeben

Beide Einträge heißen `Review`. Auswahl und Aktion sind trotzdem verschieden: Die Auswahl markiert eine Zeile, der Button soll immer den Datensatz **seiner** Zeile weitergeben.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **Row Action**. Wähle die erste Zeile, klicke dann auf **Preview** in der zweiten. Unter der Liste erscheint `B-02`, nicht `A-01`. Die Aktion zeigt nur eine ID an; sie speichert und löscht nichts.

## Dateien in Lesereihenfolge <!-- casebook:example -->

**Model:** `ReviewRow` trägt eine eigene ID und einen Titel. Der Titel darf doppelt vorkommen.

{{code path="ReviewRow.cs"}}

**ViewModel:** Es hält die Liste und einen Command für alle Zeilen. Der Command erwartet eine tatsächlich in dieser festen Liste enthaltene `ReviewRow`-Instanz und schreibt deren ID in die Vorschau. Die gleiche Mitgliedschaftsregel gilt sowohl für `CanExecute` als auch für `Execute`. Ein fremdes Objekt vom richtigen Typ ist nicht ausreichend.

{{code path="RowActionViewModel.cs"}}

**View-Code:** Der Konstruktor setzt das ViewModel als `DataContext` der View.

{{code path="RowActionView.axaml.cs"}}

**XAML:** Im `DataTemplate` ist der lokale `DataContext` ein `ReviewRow`. Die Bindung für `Command` geht zum `ListBox`-Vorfahren und liest aus dessen ViewModel. `CommandParameter="{Binding .}"` reicht dagegen das aktuelle Zeilenobjekt weiter, nicht `SelectedItem`. `x:DataType` beschreibt den für die Bindungsprüfung erwarteten Typ.

{{code path="RowActionView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Ein typgerechter Parameter ist nicht automatisch ein Listeneintrag <!-- casebook:command-member -->

Ein Command kann auch direkt aus C# aufgerufen werden. Deshalb ist ein deaktivierter Button allein keine fachliche Prüfung. Im Beispiel soll nur ein von der eigenen Liste gehaltenes Objekt für eine Vorschau verwendet werden. Die Mitgliedschaft wird mit `ReferenceEquals` geprüft; die Wertgleichheit zweier C#-Records reicht dafür nicht.

Ein weiterer wichtiger Unterschied: Wenn ein Button einen wertgleichen, aber anderen Record als Parameter bekommt, kann sich seine effektive Property ändern, ohne dass eine gewöhnliche Wertänderungsmeldung ausgelöst wird. `EffectiveValue<T>` vergleicht laut gepinntem Code die Werte mit `EqualityComparer<T>.Default.Equals`, speichert den neuen Wert aber trotzdem. Der Button aktualisiert seinen zwischengespeicherten Command-Zustand bei einer Parameteränderungsmeldung bzw. bei `CanExecuteChanged`. Beim Klick prüft er den aktuellen Parameter nochmals.

| Geprüfter Parameter | CanExecute | Sichtbarer Button / fachliches Ergebnis |
| --- | --- | --- |
| null oder falscher Typ | false | deaktiviert; keine Vorschau |
| fremde ID | false | deaktiviert; keine Vorschau |
| fremder, wertgleicher Record nach anderem ungültigem Wert | false | deaktiviert; keine Vorschau |
| Wechsel von wertgleichem ungültigem zu eigenem Record | true | Button blieb zuvor deaktiviert |
| Erst null, dann eigener Record | true | Button erneut aktiv; Vorschau B-02 |
| Wechsel vom eigenen zum wertgleichen fremden Record | false | Button blieb zuvor aktiv; Klick und direkter Execute lehnen ab |

Die letzten beiden wertgleichen Wechsel sind eine gezielte Headless-Diagnose mit `SetCurrentValue`, keine Anweisung, reguläre ItemTemplates auf diese Weise zu ändern. Im normalen Beispiel bleiben die Listenobjekte stabil. Bei dynamischen Listen muss der Command-Zustand bei Änderungen der Mitgliedschaft ausdrücklich aktualisiert werden (z. B. `CanExecuteChanged`); für dauerhaft gespeicherte Fachobjekte kann ein geprüftes ID-/Revisionsmodell statt Referenzzugehörigkeit die richtige Lösung sein. Keine Zugriffs- oder Autorisierungsprüfung über die Oberfläche ersetzen.

## Prüfnachweis und Grenzen <!-- casebook:verification -->

Headless: Erste Zeile auswählen, Command und Parameter des zweiten Buttons prüfen, dann tatsächlich auf den Button klicken. Die Gegenprobe mit einem an die Auswahl gebundenen Parameter muss schon vor dem Klick scheitern, auch wenn ein Klick die Auswahl ändern würde. Die neue Gegenprobe war mit dem ursprünglichen Command sowohl bei CanExecute als auch beim direkten Execute rot. Mit dem Mitgliedschaftsschutz wurden vier ungültige Parametertypen/-instanzen, die beiden wertgleichen Wechsel, erneute Aktivierung und gültige Klicks bzw. direkte Aufrufe in Locked Fluent Headless 12.2.1 geprüft. Vier gepinnte Originaldateien (Button, EffectiveValue und ValueStore) 12.2.1/12.2.2 sind bytegleich; keine 12.2.2-Laufzeit, native Bedienung, Touch- oder Screenreader-Prüfung. Keine neue Lieferabhängigkeit. [Prüfauftrag #422](https://github.com/MaikHo/Maiks-UI-Casebook/issues/422).

[Listenauswahl nach ID](https://maikho.github.io/Maiks-UI-Casebook/de/examples/stable-selection/) · [Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

[Avalonia: Befehle in ListBox-Zeilen](https://docs.avaloniaui.net/docs/how-to/listbox-how-to#commands-on-listbox-items) · [Avalonia 12.2.1: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs)

- [Avalonia 12.2.1: EffectiveValue.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue.cs)
- [Avalonia 12.2.1: EffectiveValue`1.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.1: ValueStore.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs)
- [Avalonia 12.2.2: Button.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Button.cs)
- [Avalonia 12.2.2: EffectiveValue.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue.cs)
- [Avalonia 12.2.2: EffectiveValue`1.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/EffectiveValue%601.cs)
- [Avalonia 12.2.2: ValueStore.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/PropertyStore/ValueStore.cs)
