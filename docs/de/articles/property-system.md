# Styled und Direct Properties

Soll ein Style oder Theme den Wert eines Controls bestimmen können, ist eine Styled Property der erste Kandidat. Für Zustand, den das Control in einem Feld hält, kommt eine Direct Property infrage.

## Styled Properties lassen sich stylen <!-- casebook:styled-properties -->

Registriere die Property auf dem besitzenden Typ. Der CLR-Wrapper ruft GetValue und SetValue auf. Ein normal gesetzter lokaler Wert kann Vorrang vor einem Style-Setter haben. Hinterlege einen bloßen Standardwert deshalb in den Metadaten der Property.

## Direct Properties legen Control-Zustand offen <!-- casebook:direct-properties -->

Eine Direct Property registriert einen Zugriff auf einen CLR-Wert. SetAndRaise aktualisiert das Backing Field und meldet die Änderung über Avalonia. Am Button sieht man beides: Command nutzt das Styled-Property-System, IsPressed ist direkt und von außen schreibgeschützt.

## Welcher Wert gewinnt? <!-- casebook:value-precedence -->

Bei einer Styled Property kommen mehrere Werte infrage. In Avalonia 12.2.1 steht Animation vor LocalValue, danach folgen StyleTrigger, Template, Style und Inherited. Der Standardwert aus den Metadaten greift, wenn kein wirksamer Wert gefunden wird. Eine lokale Zuweisung ist deshalb kein neutraler Standard: Sie kann einen Setter verdecken. Entfernt ClearValue diesen lokalen Wert, kommt der weiterhin passende Style wieder zum Zug.

## SetCurrentValue behält die Wertquelle <!-- casebook:current-value -->

Wenn ein Control selbst einen sichtbaren Wert ändern muss, ist eine Zuweisung über den CLR-Wrapper nicht immer passend: Sie ruft hier SetValue auf und setzt einen lokalen Wert. `SetCurrentValue(StatusBadge.CaptionProperty, "Temporary")` ändert dagegen den effektiven Wert bei der aktuellen Priorität, ohne die bestehende Wertquelle abzuschalten. Es ist weder ein neuer Standardwert noch ein eigener Prioritätsrang.

Der Headless-Prüffall ergänzt das bestehende StatusBadge-Beispiel, ohne dessen XAML zu verändern. Eine zweite StatusBadge-Instanz liefert über ein OneWay-Binding den Text „Source“ an das angezeigte Badge. SetCurrentValue zeigt „Temporary“ mitsamt Länge 9 an, während der Quelltext „Source“ bleibt. Ändert sich die Quelle anschließend auf „Changed“, erscheinen dieser Text und Länge 7. CaptionLength wird weiterhin von OnPropertyChanged berechnet. Das belegt den Fortbestand dieser Bindung, nicht das Verhalten eines TwoWay-Quellupdates.

Der aktuelle Wert ist keine dauerhafte Sperre gegen weitere Bindungs- oder Style-Änderungen. SetCurrentValue ist auch kein Ersatz für einen fachlichen Speichervorgang im ViewModel. Soll ein lokaler Override bewusst entfernt werden, bleibt ClearValue die passende Operation.

## Attached Properties: Der Wert gehört zum Kind <!-- casebook:attached-properties -->

Eine Attached Property hat einen registrierenden Typ und einen Host-Typ. Grid.Column wird vom Grid definiert, steht aber am Kind, das die Spaltenposition trägt. Am Grid selbst stellst du die Spaltendefinitionen ein. Beim eigenen Control solltest du eine Attached Property nur dann einführen, wenn die Information wirklich auf anderen Objekten stehen soll. Für den internen Zustand des StatusBadge genügt hier die Direct Property.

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

Avalonia 12.2.1: .NET-Build und Linux-Headless-Test, einschließlich des beschriebenen OneWay-Prüffalls mit SetCurrentValue und sichtbaren Template-Werten. Kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [StyledProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/StyledProperty.cs>)
- [DirectProperty.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/DirectProperty.cs>)
- [AvaloniaObject.SetAndRaise](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L749-L774>)
- [Button: Registrierung von IsPressed](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Button.cs#L83-L96>)
- [BindingPriority](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/BindingPriority.cs#L9-L49>)
- [RegisterAttached](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaProperty.cs#L336-L377>)
- [Grid: Column](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L27-L68>)
- [ClearValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L130-L148>)
- [Grid.ColumnProperty](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Grid.cs#L2734-L2746>)
- [ValueStore.GetValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L282-L310>)
- [AvaloniaObject.SetCurrentValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/AvaloniaObject.cs#L377-L422>)
- [ValueStore: SetCurrentValue](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L235-L247>)
- [ValueStore: priority and reevaluation](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/PropertyStore/ValueStore.cs#L1204-L1224>)
