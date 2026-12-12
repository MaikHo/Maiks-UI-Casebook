# ContentControl: Ein Datenobjekt oder ein fertiges Control anzeigen

Ein `ContentControl` zeigt einen Inhalt über das Template des Controls an. In diesem Beispiel wechselt oben eine Notiz zwischen **Draft note** und **Reviewed note**. Unten bleibt der Rahmen **Local example** unverändert. Oben entscheidet ein `DataTemplate`, wie ein Objekt dargestellt wird. Unten ist der Inhalt bereits ein sichtbares Control.

## Welche Eigenschaft wofür? <!-- casebook:type-and-api -->

`Content` enthält das Objekt oder das Control. `ContentTemplate` beschreibt die Darstellung für das gebundene Datenobjekt. Der `DataContext` im Notiztemplate ist die gerade gewählte `ContentNote`, nicht das ViewModel der gesamten View. Beim direkt eingerückten `Border` wird im Beispiel kein `ContentTemplate` gesetzt. Da muss keine Klasse nur für die Anzeige erfunden werden.

## Ausprobieren <!-- casebook:expected-result -->

Starte `dotnet run --project examples/control-basics` und öffne **ContentControl**. Drücke **Next note** zweimal. Die obere Zeile wechselt und kehrt zum Entwurf zurück. Der untere Rahmen bleibt dabei unverändert.

## Welche Datei übernimmt was? <!-- casebook:example -->

`ContentChoiceViewModel.cs` enthält zwei Datenobjekte. Nach dem Wechsel meldet das ViewModel, dass sich `Current` geändert hat.

{{code path="ContentChoiceViewModel.cs" region="content-model"}}

`ContentChoiceView.axaml.cs` erstellt das ViewModel, setzt den `DataContext` und leitet den Klick weiter. Die View erstellt die Notizdarstellung nicht per Code.

{{code path="ContentChoiceView.axaml.cs" region="view-connection"}}

`ContentChoiceView.axaml` bindet `Current` an `Content`. Im Template liest der `TextBlock` die Eigenschaft `Message` der Notiz.

{{code path="ContentChoiceView.axaml" region="bound-content"}}

Der zweite Ausschnitt steckt den fertigen `Border` direkt als Inhalt in das Control.

{{code path="ContentChoiceView.axaml" region="direct-content"}}

[Vollständiges Beispielprojekt](../../../examples/control-basics/README.de.md)

## Prüfung und Grenzen <!-- casebook:verification -->

Die Headless-Prüfung liest den sichtbaren Text vor und nach dem Klick und prüft beim direkten Inhalt die Identität des eingebetteten Controls. Die Gegenprobe friert die Bindung testweise mit `OneTime` ein: Das ViewModel ändert sich, die Anzeige muss aber am erwarteten Vergleich scheitern. Keine Prüfung nativer Darstellung oder eines Screenreaders.

[Binding-Grundlagen](https://maikho.github.io/Maiks-UI-Casebook/de/foundations/binding/)

## Quellen <!-- casebook:sources -->

Avalonia 12.2.1: [ContentControl](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ContentControl.cs) und [ContentPresenter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Presenters/ContentPresenter.cs).
