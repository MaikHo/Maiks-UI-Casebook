# Styled und Direct Properties

Soll ein Style oder Theme den Wert eines Controls bestimmen können, ist eine Styled Property der erste Kandidat. Für Zustand, den das Control in einem Feld hält, kommt eine Direct Property infrage.

## Styled Properties lassen sich stylen <!-- casebook:styled-properties -->

Registriere die Property auf dem besitzenden Typ. Der CLR-Wrapper ruft GetValue und SetValue auf. Ein normal gesetzter lokaler Wert kann Vorrang vor einem Style-Setter haben. Hinterlege einen bloßen Standardwert deshalb in den Metadaten der Property.

## Direct Properties legen Control-Zustand offen <!-- casebook:direct-properties -->

Eine Direct Property registriert einen Zugriff auf einen CLR-Wert. SetAndRaise aktualisiert das Backing Field und meldet die Änderung über Avalonia. Am Button sieht man beides: Command nutzt das Styled-Property-System, IsPressed ist direkt und von außen schreibgeschützt.

## So liest du das Beispiel <!-- casebook:using-the-example -->

StatusBadge besitzt seine eigenen Eigenschaften. Seine View setzt die Werte und definiert das Template. Die Dateien unten zeigen die vollständige Verbindung.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Im Reiter Property System steht in der ersten Zeile „From style“, in der zweiten „Local“. Der zweite Wert wurde direkt im XAML gesetzt und hat Vorrang. Daneben zeigt jedes Badge die Länge des aktuellen Texts.

## Beispiel: Styled und Direct Property im selben Control <!-- casebook:example -->

Control: Caption ist ein von außen setzbarer Text mit dem Standardwert Ready. CaptionLength ist eine schreibgeschützte Direct Property und wird bei Änderungen im Control neu berechnet.

{{code path="StatusBadge.cs" region="property-declarations"}}

Code der View: Lädt das XAML. Ein ViewModel würde hier nichts beitragen: Das Badge besitzt seinen Zustand selbst.

{{code path="PropertiesView.axaml.cs"}}

View: Der Style setzt Caption und liefert das Template. Eine Instanz übernimmt den Style, die andere setzt Caption direkt. TemplateBinding liest Eigenschaften des jeweiligen Badge, nicht den DataContext.

{{code path="PropertiesView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Avalonia 12.2.1: .NET-Build und Linux-Headless-Test. Kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [StyledProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledProperty.cs>)
- [DirectProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/DirectProperty.cs>)
- [AvaloniaObject.SetAndRaise](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L749-L774>)
- [Button: Registrierung von IsPressed](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L83-L96>)
