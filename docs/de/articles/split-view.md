# SplitView: Werkzeuge neben einer Vorschau öffnen

Ein aufklappbarer Werkzeugbereich und die Vorschau gehören zu zwei verschiedenen Teilen des Fensters. `SplitView` hält beides zusammen, ohne den Hauptinhalt beim Öffnen auszutauschen.

## Eigenschaften und Zustand <!-- casebook:type-and-api -->

`Pane` enthält den Seitenbereich; der normale Inhalt ist hier die Vorschau. `PanePlacement` legt die Seite fest, `OpenPaneLength` die Größe des geöffneten Bereichs. In `Inline` braucht die geöffnete Leiste Platz neben dem Inhalt. In `Overlay` liegt sie darüber. Das Beispiel prüft nur `Inline`. Die Anleitung nennt `IsPaneOpen=true` als Standard; der geprüfte Quellcode von Avalonia 12.2.1 registriert dagegen `false`. Das Beispiel setzt den Startzustand ausdrücklich über das ViewModel.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **SplitView**. **Preview abc-017** ist sofort sichtbar. **Tools** schaltet die Leiste **Preview tools** ein und aus. Die Vorschau behält ihren Text.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**ViewModel:** `ToolsOpen` speichert nur den sichtbaren UI-Zustand und meldet jede Änderung. Ein fachliches Model braucht das Beispiel nicht.

{{code path="ToolPaneViewModel.cs" region="pane-state"}}

**View und DataContext:** Der Konstruktor setzt die tatsächliche Instanz. `x:DataType` im XAML liefert den Typ für die Binding-Prüfung, legt aber kein ViewModel an.

{{code path="ToolPaneView.axaml.cs" region="create-viewmodel"}}

**XAML:** Der Schalter sitzt außerhalb der Leiste und bleibt auch bei geschlossener Leiste erreichbar. `IsChecked` und `IsPaneOpen` binden ausdrücklich in beide Richtungen an dieselbe Eigenschaft. Die Vorschau steht außerhalb von `SplitView.Pane`.

{{code path="ToolPaneView.axaml" region="split-view"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Linux Headless prüft den geschlossenen Startzustand, Öffnen per Schalter, fortbestehenden Vorschautext und den Rückweg einer Änderung von `IsPaneOpen` zum ViewModel und Schalter. Native Bedienung, Touch, Screenreader und der Overlay-Modus sind nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia-Anleitung: SplitView](https://docs.avaloniaui.net/controls/layout/containers/splitview)
- [Avalonia 12.2.1: SplitView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/SplitView/SplitView.cs)
