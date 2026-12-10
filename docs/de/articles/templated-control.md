# TemplatedControl: Verhalten vom Aussehen trennen

Ein TemplatedControl ist sinnvoll, wenn das Verhalten eines wiederverwendbaren Controls feststeht, aber ein Theme seinen visuellen Aufbau austauschen soll.

## Typ und API <!-- casebook:type-and-api -->

TemplatedControl erbt von Control. Die Template-Property liefert die Vorlage. Das Control erzeugt daraus die visuellen Elemente und ruft OnApplyTemplate auf. Benötigst du nur eine feste Komposition für eine View, reicht ein UserControl häufig aus.

## Was das Framework übernimmt <!-- casebook:template-contract -->

Template ist eine Styled Property; das Framework entscheidet mit dem versiegelten ApplyTemplate über das Erzeugen und Ersetzen des Templatebaums. Dein Erweiterungspunkt ist OnApplyTemplate: Erst dort liefert das Framework den neuen Namensbereich. Wird Template null, ist das kein allgemeines Signal für einen erneuten OnApplyTemplate-Aufruf. Wenn die sofortige Freigabe alter Ressourcen wichtig ist, berücksichtige auch den Zeitpunkt von Template-Änderung oder Detach.

## Theme, Komposition oder Unterklasse? <!-- casebook:extension -->

TemplatedControl selbst führt in dieser Version keine eigenen Pseudoklassen ein. Der sichtbare Status im Beispiel kommt aus einer Direct Property und TemplateBinding. Verwende ein Theme, wenn nur das Aussehen wechselt. Verwende ein UserControl, wenn der Aufbau fest zur View gehört. Eine Unterklasse von TemplatedControl lohnt sich, wenn mehrere Themes denselben Verhaltensvertrag liefern sollen.

## Template Parts finden <!-- casebook:template-parts -->

Ein benanntes Element im Template suchst du in OnApplyTemplate über e.NameScope. Der Name ist ein Vertrag mit dem Template, keine Garantie: Ein angepasstes Theme kann das Element weglassen.

## Erneutes Anwenden bedenken <!-- casebook:lifecycle -->

Verlasse dich nicht darauf, dass das Template nur einmal angewendet wird. Wenn du dich an Ereignisse eines Parts hängst, entferne den Handler vom alten Part, bevor du den neuen registrierst.

## Erwartetes Ergebnis <!-- casebook:expected-result -->

Im Reiter TemplatedControl steht zuerst „Not activated“. Klicke auf Activate: „Activated 1 time(s)“ erscheint. Das Verhalten gehört zum Control; das XAML legt fest, wie es aussieht.

## Beispiel: Control und austauschbares Template verbinden <!-- casebook:example -->

Control: OnApplyTemplate sucht den Button PART\_Action im Namensbereich des Templates. Beim Wechsel wird der alte Handler entfernt. Ein Template ohne diesen Part ist erlaubt; dann gibt es keinen internen Button zum Auslösen.

{{code path="ActionBadge.cs"}}

Code der View: Lädt das XAML. Für dieses Control ist kein ViewModel nötig, da Zähler und Status im Control liegen.

{{code path="TemplateView.axaml.cs"}}

View und Template: Die View erstellt das ActionBadge. Das Template liefert den Button PART\_Action und bindet seinen Ausgabetext über TemplateBinding an die Status-Property des Control.

{{code path="TemplateView.axaml"}}

[Vollständiges Projekt mit Startbefehl](../../../examples/control-basics/README.de.md)

## Prüfnachweis <!-- casebook:verification -->

Avalonia 12.2.1: .NET-Build und Linux-Headless-Test. Kein nativer Fenstertest.

## Quellen <!-- casebook:sources -->

- [TemplatedControl.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L14-L40>)
- [ApplyTemplate](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L320-L367>)
- [OnApplyTemplate](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L412-L445>)
- [TemplatedControl: Eigenschaften](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/TemplatedControl.cs#L14-L95>)
