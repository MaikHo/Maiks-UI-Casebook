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

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

The headless check covers the initial empty value, a rejected letter in the first digit position, partial input, required positions with the optional digit empty, a full mask, and rejection of a formally complete code with a reserved prefix. Clipboard paste, IME, native desktop windows and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: MaskedTextBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MaskedTextBox.cs)
- [Avalonia documentation: MaskedTextBox](https://docs.avaloniaui.net/controls/input/text-input/maskedtextbox)
