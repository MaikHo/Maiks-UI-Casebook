# TabControl: Reiterkopf, ausgewähltes Objekt und Seiteninhalt

Die Einstellungen im Beispiel haben zwei Reiter: **General** und **Display**. Der Kopf benennt den Reiter, der Inhalt zeigt seine Details. Beide stammen aus demselben Datenobjekt. Sie sind aber nicht derselbe Text.

## Eigenschaften und Auswahl <!-- casebook:type-and-api -->

`ItemsSource` liefert die Datenobjekte. `ItemTemplate` beschreibt die Reiterköpfe, `ContentTemplate` die Darstellung der aktiven Seite. `SelectedItem` ist bei dieser Bindung das gewählte `SettingsPage`-Objekt, nicht der automatisch erzeugte `TabItem`-Container. Avalonia 12.2.1 setzt für `TabControl` standardmäßig `AlwaysSelected`. Dieses Beispiel wartet nicht auf eine möglicherweise leere Auswahl: Sein ViewModel legt **General** ausdrücklich als Startseite fest.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Beispiel-Reiter **TabControl**. Innen siehst du **General** und den Text **Default workspace: Demo**. Mit **Display** erscheint **Theme: System**. Gehst du zurück zu **General**, ist wieder der erste Inhalt sichtbar. Es wird keine Einstellung gespeichert.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**Datenobjekt und ViewModel:** `SettingsPage` enthält Titel und Detailtext eines Reiters. Das ViewModel hält die Liste und meldet Änderungen an `SelectedPage`. Die Auswahl wird als Objekt gebunden; der XAML-Code braucht keine festen Reiterpositionen. Für diese feste, nicht leere Seitenliste akzeptiert der Setter nur vorhandene Objektinstanzen (nicht lediglich wertgleiche Records).

{{code path="SettingsTabsViewModel.cs" region="page-state"}}

**View und DataContext:** Die View legt das ViewModel für dieses Beispiel an. So weiß das äußere XAML, woher `Pages` und `SelectedPage` kommen.

{{code path="SettingsTabsView.axaml.cs" region="wire-tabs"}}

**XAML:** In beiden Templates ist der jeweilige `SettingsPage`-Eintrag der Datenkontext. Die Templates lesen unterschiedliche Eigenschaften. `Mode=TwoWay` trägt den Klick auf einen Kopf ins ViewModel zurück und übernimmt auch eine Auswahl aus dem ViewModel.

{{code path="SettingsTabsView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## AlwaysSelected: Auswahl erhalten ist nicht Rücksynchronisieren <!-- casebook:always-selected-source -->

`AlwaysSelected` betrifft die Auswahl des Controls, nicht die fachliche Gültigkeit beliebiger Werte im ViewModel. Eine ungeschützte TwoWay-Quelle kann `null` anfordern, während die Auswahl von **General** tatsächlich unverändert bleibt. In der geprüften Konstellation entsteht dadurch keine Rückmeldung mit dem bisherigen Wert an die Quelle. Die Seite bleibt sichtbar, obwohl der Quellwert leer ist.

Die Headless-Probe bindet zur Diagnose ein separates `TextBlock.Tag` als ungeschützte Quelle an `SelectedItem`; beide Seiten verwenden dieselben Seitenobjekte. Das reguläre Beispiel weist ungültige Werte bereits im ViewModel ab.

| Aktion | Quellwert danach | Auswahl und SelectedContent |
| --- | --- | --- |
| Ungeschützte Quelle: Start | General | General, Index 0 |
| Quelle setzt null | null | General, Index 0 |
| Quelle setzt Display | Display | Display, Index 1 |
| Control setzt SelectedIndex = -1 | General | General, Index 0 |
| Beispiel-ViewModel setzt null oder fremden wertgleichen Record | General bleibt | General bleibt |
| Beispiel-ViewModel setzt eigenes Display-Objekt | Display | Display |

Der Unterschied: Wenn sich die tatsächliche Auswahl von Display nach General ändert, kommt der neue Wert bei der TwoWay-Quelle an. Wenn sie gleich bleibt, ist die Zurückweisung nicht automatisch eine erneute Property-Änderungsmeldung. Plane für dynamische oder leere Seitenlisten gesonderte Auswahlregeln; der Schutz des festen Beispiels ist dafür keine allgemeine Lösung.

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Headless geprüft: Startobjekt und sichtbarer Detailtext, Klick auf den zweiten Reiter mit Rückmeldung ans ViewModel und Rückwechsel aus dem ViewModel. Der Detailtext des nicht gewählten Reiters bleibt außerhalb der sichtbaren Ansicht. Die neue Gegenprobe war mit dem ursprünglichen Setter rot und ist mit dem Mitgliedschaftsschutz grün; die ungeschützte Diagnose reproduziert weiterhin die Abweichung. Locked Fluent Headless 12.2.1, unveränderter Liefergraph. Die relevanten Originaldateien TabControl.cs und SelectingItemsControl.cs in 12.2.1 und 12.2.2 sind bytegleich; 12.2.2 wurde nicht ausgeführt. Native Fenster, Tastaturnavigation und Screenreader sind nicht geprüft. [Prüfauftrag #420](https://github.com/MaikHo/Maiks-UI-Casebook/issues/420).

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: TabControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TabControl.cs)
- [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Avalonia 12.2.2: TabControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TabControl.cs)
- [Avalonia 12.2.2: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)

- Historischer Kontext, keine Vorlage zur Übernahme: [TabHeaderExample (Avalonia 0.10.7, 2021)](https://github.com/grokys/TabHeaderExample/blob/5604972ead91962ef05811ae9a9ef3723b4a2dba/MainWindow.axaml.cs) erzeugt explizit ein `TabItem` mit einem Datenobjekt aus Titel und Bild; das [globale DataTemplate](https://github.com/grokys/TabHeaderExample/blob/5604972ead91962ef05811ae9a9ef3723b4a2dba/App.axaml) bestimmt den Reiterkopf. Das unterscheidet sich vom aktuellen `ItemsSource`-Beispiel oben. Keine Stamm-Lizenzdatei oder Rechte am Bild belegt; hier nur Quellenverweis, kein Code oder Asset übernommen.
