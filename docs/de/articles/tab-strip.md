# TabStrip: Reiter auswählen und den Inhalt separat anzeigen

`TabStrip` zeigt die Reiter, aber nicht die Seite darunter. Das ist der Unterschied zum [TabControl](https://maikho.github.io/Maiks-UI-Casebook/de/controls/tab-control/), das beides zusammen darstellt. Setze `TabStrip` ein, wenn du die Reiter und den Inhaltsbereich getrennt platzieren möchtest.

## Eigenschaften und Auswahl <!-- casebook:type-and-api -->

Das Control liegt in `Avalonia.Controls.Primitives`. `ItemsSource` liefert die Liste; `ItemTemplate` zeigt für jedes Datenobjekt nur den Titel. Die Auswahl ist das tatsächliche Datenobjekt, kein `TabStripItem`. In Avalonia 12.2.1 ist der Standard `AlwaysSelected`. Das Beispiel setzt die Startauswahl ausdrücklich und überlässt die Darstellung des Inhalts einem separaten `ContentControl`.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne das Beispiel **TabStrip**. Unter **Overview** steht zunächst **Workspace: Demo**. Mit **Checks** erscheint stattdessen **Pending checks: 2**. Die beiden Reiter bleiben stehen; nur der Text darunter wechselt.

## Wo welcher Ausschnitt hingehört <!-- casebook:example -->

**Datenobjekt und ViewModel:** `StripSection` enthält Titel und Text. Das ViewModel hält die Liste und genau eine gemeinsame Auswahl: `ActiveSection`.

{{code path="SectionStripViewModel.cs" region="section-selection"}}

**View und DataContext:** Die View legt das ViewModel für dieses Beispiel an. So finden die Bindings der Reiterleiste und des Inhaltsbereichs dieselbe Eigenschaft.

{{code path="SectionStripView.axaml.cs" region="strip-context"}}

**XAML:** Der Klick setzt `SelectedItem`; `Mode=TwoWay` trägt die Auswahl als Objekt ins ViewModel. Das `ContentControl` liest dasselbe Objekt und zeigt mit seinem eigenen Template dessen `Summary`. Ohne diese zweite Bindung kann die Reiterwahl funktionieren, während der Inhaltsbereich leer bleibt.

{{code path="SectionStripView.axaml" region="strip-and-content"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

Der Headless-Test prüft die Startauswahl, einen Klick auf **Checks**, den danach sichtbaren Inhalt und den Wechsel zurück aus dem ViewModel. Native Darstellung, Tastaturnavigation und Screenreader sind nicht Gegenstand dieses Tests.

## Quellen <!-- casebook:sources -->

Quellen für Avalonia 12.2.1: [TabStrip](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TabStrip.cs) und [Fluent-Template](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Themes.Fluent/Controls/TabStrip.xaml).
