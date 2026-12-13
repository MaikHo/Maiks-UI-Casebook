# Dialog draft: Apply changes only on confirmation

The main window shows the confirmed display name. Editing the dialog does not change it. Cancel or close the dialog to keep the old name. An empty draft leaves the dialog open with a message. Only a valid confirmation updates the name.

## What belongs where? <!-- casebook:type-and-api -->

`DisplayProfile` is the data object for the confirmed name. `MainWindowModel` owns it. `EditNameModel` starts with a copy and keeps the draft separate. The main window receives its own view model on startup and supplies a separate `DataContext` to the dialog. The dialog returns a result rather than mutating the main model.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/dialog-edit` and choose **Edit display name**. Type another name, cancel, then reopen the dialog. The original name is still there. Confirm a valid change and reopen: the dialog now starts with the newly confirmed name.

## Files in reading order <!-- casebook:example -->

1. `DisplayProfile.cs` contains the data object and two small view models.

{{code path="DisplayProfile.cs" region="dialog-model"}}

2. `MainWindow.axaml` shows the confirmed value. `MainWindow.axaml.cs` is the thin windowing adapter: it opens the dialog with an owner and awaits an optional result.

{{code path="MainWindow.axaml" region="owner-view"}}

{{code path="MainWindow.axaml.cs" region="dialog-invocation"}}

3. `EditNameWindow.axaml` binds the text field to the draft. The handlers in `EditNameWindow.axaml.cs` close with a valid result or without a result. Only after the dialog returns does `Apply` update the main window.

{{code path="EditNameWindow.axaml" region="dialog-view"}}

{{code path="EditNameWindow.axaml.cs" region="dialog-buttons"}}

[Complete example project](../../../examples/dialog-edit/README.md) · [Validation and drafts within a single view](https://maikho.github.io/Maiks-UI-Casebook/en/examples/display-name-validation/)

## Verification and limits <!-- casebook:verification -->

The headless test checks binding, cancel, close without result, blank input, confirmation and opening a fresh draft. See the pull request for CI. Native modality, focus, window buttons and screen readers are outside this test.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ShowDialog and the return value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L1082-L1168).
