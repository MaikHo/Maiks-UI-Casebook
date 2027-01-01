# MaskedTextBox: separate input shape from business validation

An inspection code has two digits, a hyphen, and at least two more digits. A fifth digit is optional. The code must not start with `00-`. That is a rule of this example, not a feature of the mask.

## Properties and state <!-- casebook:type-and-api -->

In Avalonia 12.2.1, `Mask="00-009"` uses `0` for a required digit and `9` for an optional position. The hyphen is a literal. `MaskCompleted` checks the required positions; `MaskFull` also checks the optional position. After typing `1234` in the headless check, both the displayed text and the bound value were `12-34_` (`_` is the default prompt character). The required positions were filled but the mask was not full.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **MaskedTextBox**. Type `1234` and click **Apply code**. The accepted value is `12-34`. Add the last digit to get `12-345`. Then replace the first pair with `00`: the mask is still full, but the accepted value stays unchanged. This example does not write anything to disk.

## Where the snippets go <!-- casebook:example -->

**ViewModel:** `Draft` holds the editable text. `Apply` removes only unfilled positions at the end, checks the complete shape and rejects the reserved prefix. Only then does `AcceptedCode` change. This form state does not need a separate model.

{{code path="InspectionCodeViewModel.cs" region="code-state"}}

**View and DataContext:** The view creates the ViewModel. The button calls its `Apply` method rather than validating inside the event handler.

{{code path="InspectionCodeView.axaml.cs" region="wire-code"}}

**XAML:** TwoWay binding connects the input draft to `Draft`. The output below the button displays the separately accepted value.

{{code path="InspectionCodeView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## A complete mask is not an ASCII identifier <!-- casebook:ascii-identifier -->

In .NET 10.0.15 the `MaskedTextProvider` tests the `0` and `9` mask positions with `char.IsDigit`; `9` additionally accepts a space. The digit branches do not check `AsciiOnly`. Avalonia 12.2.1 passes that setting to the provider; the control source is byte-identical in 12.2.2. Our domain identifier deliberately uses `[0-9]`. The ViewModel does not accept the display or `MaskCompleted` as proof: its `Apply` method checks the domain grammar and reserved prefix.

| Action in the actual bound headless sample | Text / Draft | MaskCompleted / MaskFull | AcceptedCode |
| --- | --- | --- | --- |
| Previously accepted ASCII value | `12-345` | true / true | `12-345` |
| Arabic-Indic digits, AsciiOnly=false, Apply | `١٢-٣٤٥` | true / true | `12-345` |
| Same input, AsciiOnly=true, Apply | `١٢-٣٤٥` | true / true | `12-345` |
| Fullwidth digits, AsciiOnly=true, optional empty, Apply | `１２-３４_` | true / false | `12-345` |
| Valid ASCII again, Apply | `23-456` | true / true | `23-456` |

A user can therefore see a complete mask without entering an acceptable domain identifier. Supporting international digits would be a different domain decision: storage, comparison and any explicitly specified normalization would need to agree. This sample does not normalize digits.

[Runnable counterexample](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs): actual text input and Apply clicks in the Fluent Headless 12.2.1 sample; no native, IME, clipboard, general Unicode or 12.2.2 runtime claim.

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless check covers the initial empty value, a rejected letter in the first digit position, partial input, required positions with the optional digit empty, a full mask, and rejection of a formally complete code with a reserved prefix. Clipboard paste, IME, native desktop windows and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: MaskedTextBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MaskedTextBox.cs)
- [Avalonia documentation: MaskedTextBox](https://docs.avaloniaui.net/controls/input/text-input/maskedtextbox)

- [.NET 10.0.15: MaskedTextProvider.cs](https://github.com/dotnet/runtime/blob/v10.0.15/src/libraries/System.ComponentModel.TypeConverter/src/System/ComponentModel/MaskedTextProvider.cs)
- [Avalonia 12.2.2: MaskedTextBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/12.2.2/src/Avalonia.Controls/MaskedTextBox.cs)
