# Validate text before applying it

The **Display Name** tab lets you edit a display name. An invalid draft shows an error beside the input while leaving the last applied name unchanged. This sample keeps state in the view model; it does not write to a file or database.

## Expected result <!-- casebook:expected-result -->

Both values start at **Guest**. Type **Al**: the input shows the minimum-length error and **Apply** is disabled. The last applied name is still **Guest**. Replace the draft with **Ada**: the error clears, but the last applied name changes only when you click **Apply**. Clear the input afterward: the required-field error appears and **Ada** remains applied.

## From the input to the view model and back <!-- casebook:example -->

**View model:** `DisplayNameViewModel` holds two values: `DraftName` is the editable text and `AppliedName` is the confirmed name. The rule ignores leading and trailing spaces and requires at least three remaining characters. When the error changes, `ErrorsChanged` tells Avalonia to read the errors for `DraftName` again. `CanExecuteChanged` tells the button to check whether the command can run. Only the command copies a valid name, trimming the surrounding spaces.

{{code path="DisplayNameViewModel.cs"}}

**View code:** The constructor creates the view model and assigns it to the `DataContext`. This small piece of local form state needs no separate model object.

{{code path="DisplayNameView.axaml.cs"}}

**XAML:** The two-way binding writes to `DraftName` as you type. The Fluent theme displays the validation error from the binding at the text box. The button uses `ApplyCommand` rather than a click handler. The lower text block reads only `AppliedName`. `x:DataType` lets the compiler check the bindings; it does not set the `DataContext`.

{{code path="DisplayNameView.axaml"}}


[Run: dotnet run --project examples/control-basics](../../../examples/control-basics/README.md)

## Who reports the error? <!-- casebook:validation-paths -->

Here the view model reports errors through `INotifyDataErrorInfo`, so the example does not need to enable direct `DataAnnotations` validation. The [official comparison sample](https://github.com/AvaloniaUI/Avalonia.Samples/blob/526924674a536570aaee9b4f2787487b28cbdbeb/src/Avalonia.Samples/MVVM/ValidationSample/README.adoc) shows three paths: attributes on the view model, errors reported through `INotifyDataErrorInfo`, and exceptions thrown by a property setter. The sample explicitly enables `WithDataAnnotationsValidation()` in [`Program.cs`](https://github.com/AvaloniaUI/Avalonia.Samples/blob/526924674a536570aaee9b4f2787487b28cbdbeb/src/Avalonia.Samples/MVVM/ValidationSample/Program.cs) so Avalonia validates attributes directly for that variant. Direct attribute validation is disabled by default in Avalonia 12. You do not need to enable it when your view model already reports its own errors.

Try this: enter an invalid name and then a valid one. The error should clear, but the committed name must not change until you choose **Apply**. Showing an error and committing a value are separate responsibilities.

## Origin and test scope <!-- casebook:verification -->

Original MIT example for Avalonia 12.2.1 and .NET 10. No new packages or assets. The headless test types a short name and checks the displayed error and disabled button, corrects the draft, clicks Apply, then checks that invalid text cannot replace the last applied value. Native rendering and screen-reader behavior are outside this test.

## Sources <!-- casebook:sources -->

- [Avalonia: Binding validation](https://docs.avaloniaui.net/docs/data-binding/binding-validation)
- [Avalonia 12.2.1: INotifyDataErrorInfo validation plugin](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Data/Core/Plugins/IndeiValidationPlugin.cs)
- [Avalonia: direct DataAnnotations validation in version 12](https://docs.avaloniaui.net/docs/app-development/data-validation#enable-dataannotationsvalidationplugin)
