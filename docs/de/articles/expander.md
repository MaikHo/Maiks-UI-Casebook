# Expander: Details auf- und zuklappen

Nutze einen Expander für Zusatzinformationen, die nicht ständig Platz belegen sollen. Der Header bleibt sichtbar, auch wenn der Inhalt geschlossen ist.

## Eigenschaften und Zustand <!-- casebook:type-and-api -->

`Header` benennt den Abschnitt. `IsExpanded` öffnet oder schließt ihn und bindet in Avalonia 12.2.1 standardmäßig in beide Richtungen. Das Beispiel schreibt `Mode=TwoWay` ausdrücklich aus. `ExpandDirection` bestimmt die Öffnungsrichtung; `Down` ist der Standard. Styles können den offenen Zustand mit `:expanded` ansprechen.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Tab **Expander**. **Connection details** ist sichtbar, **Mode: offline** zunächst nicht. Klicke den Header zum Öffnen. Fokussiere ihn und nutze die Leertaste zum erneuten Umschalten.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**ViewModel:** Der Bool-Wert `ShowDetails` hält nur den UI-Zustand. `PropertyChanged` meldet Änderungen an das Binding. Ein separates fachliches Model braucht dieses Beispiel nicht.

{{code path="DetailsViewModel.cs" region="expanded-state"}}

**View und DataContext:** Der Konstruktor erstellt das ViewModel; das XAML erhält es als `DataContext`. `x:DataType` liefert nur den Typ für das kompiliert geprüfte Binding.

{{code path="DetailsView.axaml.cs" region="create-viewmodel"}}

**XAML:** Der Text steht als Inhalt im Expander. Ein Klick ändert `IsExpanded`, das Binding schreibt den Wert zurück; eine Änderung am ViewModel erreicht denselben Expander.

{{code path="DetailsView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test prüft Anfangszustand, Header, ViewModel-Rückweg, Leertaste und sichtbaren Inhalt. Native Tastaturbedienung und Screenreader sind nicht durch Headless abgedeckt. Aufklappen speichert nichts; Zuklappen ist keine Zugriffsbeschränkung.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: Expander.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Expander.cs)
- [Avalonia: Expander](https://docs.avaloniaui.net/controls/layout/containers/expander)
