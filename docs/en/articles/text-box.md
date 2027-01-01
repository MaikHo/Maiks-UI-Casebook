# TextBox: Separate line breaks, wrapping, and read-only input

Use **Title** for one line, **Notes** for multiple lines, and **Reference** for text people can read but cannot edit.

## Which property does what? <!-- casebook:type-and-api -->

Pressing Enter changes the stored text only when `AcceptsReturn` permits a line break. `TextWrapping` controls how long text is displayed; it does not insert line breaks into `Text`. `IsReadOnly` prevents editing in this control. It does not validate the data or authorize a write elsewhere.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **TextBox**. Type A, press Enter, then type B in both editable fields. Title contains AB; Notes contains A and B on different lines. Trying to type in Reference leaves its value unchanged.

## Where each snippet belongs <!-- casebook:example -->

The three fields and their labels are in `TextEntryView.axaml`. Text stays in each control for this small comparison. The view constructor loads the XAML, so no ViewModel or DataContext is needed. Use a binding when the value must live outside this view.

{{code path="TextEntryView.axaml" region="text-entry-fields"}}

The constructor in `TextEntryView.axaml.cs` loads those fields from XAML. The existing Control Basics launcher creates the view when it builds its tabs.

{{code path="TextEntryView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The headless check sends keyboard input and validates the stored newline and unchanged read-only value. It does not measure rendered wrapping, native IME behaviour, touch or screen readers.

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

## When Undo disappears after a delayed binding <!-- casebook:delayed-binding-undo -->

With a `TwoWay` binding using `Delay`, the TextBox may already display the edit while the ViewModel property is updated later. When that property echoes the same text back, this is not a new edit. In Avalonia 12.2.1, however, this delayed echo could be treated as an external replacement and clear the undo/redo history.

Avalonia 12.2.2 now distinguishes identical text using an exact comparison: an identical echo does not clear the history, while a genuinely different external replacement retains its prior behaviour. The [regression test](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/TextBoxTests.cs#L1475-L1512) binds the text to a property with a 300 ms delay, performs edits, fires the timer, and checks that Undo still returns to the previous editing state.

When investigating, first distinguish an echoed value from an actual change (for example, normalization in a property setter). This fix covers identical echoes only; it does not promise to preserve history across arbitrary external replacements. The Casebook example remains on 12.2.1 and does not demonstrate this binding. This is a versioned source finding backed by an upstream test, not a test independently executed here.

## Password fields: masking and the accessibility role are different <!-- casebook:password-accessibility -->

A password field is still a `TextBox`. `PasswordChar` sets the mask character; `RevealPassword` disables the visible mask. The actual value remains in `Text`. Never put real passwords in diagnostic logs or example files.

In 12.2.1 the [TextBoxAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/Peers/TextBoxAutomationPeer.cs) returns a masked value with one character per UTF-16 code unit. That is not a separate password-field classification. From 12.2.2 the [peer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/TextBoxAutomationPeer.cs) also returns `IsPassword()` and raises its property change only when the masking state actually changes.

For the synthetic test string A1B2:

| PasswordChar | RevealPassword | Peer value (both versions) | IsPassword() from 12.2.2 |
| --- | --- | --- | --- |
| unset | false | A1B2 | false |
| `*` | false | `****` | true |
| `*` | true | A1B2 | false |

The combination of a non-default mask character and disabled reveal determines the role, not the content or control name. The peer value is not identical to the platform accessibility output:

| Platform | Change from 12.2.2 |
| --- | --- |
| Windows (Win32 UIA) | [IsPassword property](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs); the [value getter](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.Value.cs) returns an empty string while masked, rather than the mask characters returned in [12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Windows/Avalonia.Win32.Automation/AutomationNode.Value.cs). |
| macOS | [Secure Text Field subrole](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/native/Avalonia.Native/src/OSX/automation.mm); this does not universally remove access to the peer value. |
| Linux (AT-SPI) | [PasswordText instead of Entry](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.RoleMapping.cs) for a masked edit control. |
| Android | [password flag](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Android/Avalonia.Android/AvaloniaAccessHelper.cs) and [empty node text with label as hint](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Android/Avalonia.Android/Automation/ValueNodeInfoProvider.cs) while masked. |

For a custom password entry, first verify that the correct TextBox peer exists and the role changes when revealing or hiding the text. Then inspect the actual platform accessibility tree and screen reader with a synthetic string only. Do not log real credentials or secrets. A masked peer value can still disclose length; this classification is neither encryption nor a guarantee against all access to `Text`.

The upstream tests for [peer and state changes](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/TextBoxAutomationPeerTests.cs), [AT-SPI roles](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/AtSpiAccessibleHandlerTests.cs) and [Win32 property and value](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.IntegrationTests.Win32/Automation/AutomationNodeTests.cs) support this versioned source finding ([PR #23190](https://github.com/AvaloniaUI/Avalonia/pull/23190)). The table describes the source contract, not an independent native measurement. The unchanged Control Basics example uses 12.2.1 and does not contain a password field; the upstream tests were not run here.

## MaxLength restricts input, not the business text value <!-- casebook:max-length-input -->

A TextBox with MaxLength = 3 accepts only ABC when you type ABCDE. But assigning Text = "ABCDE" is still possible. MaxLength does not prevent a ViewModel, loaded record or other code from supplying a longer value. Lowering MaxLength afterwards also leaves the existing text unchanged in the tested version.

The [headless probe #438](https://github.com/MaikHo/Maiks-UI-Casebook/issues/438) creates a standalone TextBox in a window, focuses it and sends synthetic text input events. The selection replacement explicitly selects BC. The limit uses UTF-16 code units in the existing text, the selected units and the inserted units.

| Action | MaxLength | Actual text |
| --- | --- | --- |
| Enter ABCDE into an empty field | 3 | ABC |
| Assign Text = ABCDE directly | 3 | ABCDE |
| Reduce the limit with ABCDE present | 2 | ABCDE |
| Select BC in ABC, enter XYZ | 3 | AXY |
| Enter emoji U+1F600 into an empty field | 1 | high surrogate U+D83D only |
| Enter e + U+0301 into an empty field | 1 | e |
| Enter ABCDE with the limit disabled | 0 | ABCDE |

The emoji consists of two UTF-16 code units; this input path may truncate it in the middle of the surrogate pair. An isolated high surrogate is **not** a valid Unicode scalar. A base letter plus combining accent can also be separated. Use MaxLength as an input convenience, but validate the business value separately. If counting user-perceived characters, define the contract explicitly, for example with .NET StringInfo text elements; separately reject invalid Unicode sequences before persistence or encoding. See the [display name validation example](https://maikho.github.io/Maiks-UI-Casebook/en/examples/display-name-validation/).

The test observes actual Text values after headless KeyTextInput, not pixels or native IME, clipboard or screen-reader behavior. 12.2.2 changes the external text replacement/Undo handling discussed above; the MaxLength calculation and truncation path remains unchanged. No 12.2.2 runtime test or new delivered dependency. The full developer probe is in [Program.cs](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs).

## Sources <!-- casebook:sources -->

Avalonia 12.2.1: [TextBox](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs).

Avalonia 12.2.2: [TextBox validator](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs#L678-L689) · [PR #22518](https://github.com/AvaloniaUI/Avalonia/pull/22518).

- [Avalonia 12.2.1: TextBox MaxLength](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs#L600-L608)
- [Avalonia 12.2.1: TextBox input truncation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TextBox.cs#L1217-L1225)
- [Avalonia 12.2.2: TextBox input truncation](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TextBox.cs#L1223-L1231)
