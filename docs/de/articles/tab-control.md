# TabControl: Reiterkopf, ausgewähltes Objekt und Seiteninhalt

Die Einstellungen im Beispiel haben zwei Reiter: **General** und **Display**. Der Kopf benennt den Reiter, der Inhalt zeigt seine Details. Beide stammen aus demselben Datenobjekt. Sie sind aber nicht derselbe Text.

## Eigenschaften und Auswahl <!-- casebook:type-and-api -->

`ItemsSource` liefert die Datenobjekte. `ItemTemplate` beschreibt die Reiterköpfe, `ContentTemplate` die Darstellung der aktiven Seite. `SelectedItem` ist bei dieser Bindung das gewählte `SettingsPage`-Objekt, nicht der automatisch erzeugte `TabItem`-Container. Avalonia 12.2.1 setzt für `TabControl` standardmäßig `AlwaysSelected`. Dieses Beispiel wartet nicht auf eine möglicherweise leere Auswahl: Sein ViewModel legt **General** ausdrücklich als Startseite fest.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne den Beispiel-Reiter **TabControl**. Innen siehst du **General** und den Text **Default workspace: Demo**. Mit **Display** erscheint **Theme: System**. Gehst du zurück zu **General**, ist wieder der erste Inhalt sichtbar. Es wird keine Einstellung gespeichert.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**Datenobjekt und ViewModel:** `SettingsPage` enthält Titel und Detailtext eines Reiters. Das ViewModel hält die Liste und meldet Änderungen an `SelectedPage`. Die Auswahl wird als Objekt gebunden; der XAML-Code braucht keine festen Reiterpositionen.

{{code path="SettingsTabsViewModel.cs" region="page-state"}}

**View und DataContext:** Die View legt das ViewModel für dieses Beispiel an. So weiß das äußere XAML, woher `Pages` und `SelectedPage` kommen.

{{code path="SettingsTabsView.axaml.cs" region="wire-tabs"}}

**XAML:** In beiden Templates ist der jeweilige `SettingsPage`-Eintrag der Datenkontext. Die Templates lesen unterschiedliche Eigenschaften. `Mode=TwoWay` trägt den Klick auf einen Kopf ins ViewModel zurück und übernimmt auch eine Auswahl aus dem ViewModel.

{{code path="SettingsTabsView.axaml"}}

[Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Headless geprüft: Startobjekt und sichtbarer Detailtext, Klick auf den zweiten Reiter mit Rückmeldung ans ViewModel und Rückwechsel aus dem ViewModel. Der Detailtext des nicht gewählten Reiters bleibt außerhalb der sichtbaren Ansicht. Native Fenster, Tastaturnavigation und Screenreader sind nicht geprüft.

## Quellen <!-- casebook:sources -->

- [Avalonia 12.2.1: TabControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TabControl.cs)

- Historischer Kontext, keine Vorlage zur Übernahme: [TabHeaderExample (Avalonia 0.10.7, 2021)](https://github.com/grokys/TabHeaderExample/blob/5604972ead91962ef05811ae9a9ef3723b4a2dba/MainWindow.axaml.cs) erzeugt explizit ein `TabItem` mit einem Datenobjekt aus Titel und Bild; das [globale DataTemplate](https://github.com/grokys/TabHeaderExample/blob/5604972ead91962ef05811ae9a9ef3723b4a2dba/App.axaml) bestimmt den Reiterkopf. Das unterscheidet sich vom aktuellen `ItemsSource`-Beispiel oben. Keine Stamm-Lizenzdatei oder Rechte am Bild belegt; hier nur Quellenverweis, kein Code oder Asset übernommen.
