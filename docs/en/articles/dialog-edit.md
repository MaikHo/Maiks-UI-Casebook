# Dialog draft: Apply changes only on confirmation

The main window shows the confirmed display name. Editing the dialog does not change it. Cancel or close the dialog to keep the old name. An empty draft leaves the dialog open with a message. Only a valid confirmation updates the name.

## What belongs where? <!-- casebook:type-and-api -->

`DisplayProfile` is the data object for the confirmed name. `MainWindowModel` owns it. `EditNameModel` starts with a copy and keeps the draft separate. The main window receives its own view model on startup and supplies a separate `DataContext` to the dialog. The dialog returns a result rather than mutating the main model.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/dialog-edit` and choose **Edit display name**. Type another name, cancel, then reopen the dialog. The original name is still there. Confirm a valid change and reopen: the dialog now starts with the newly confirmed name.

## Files in reading order <!-- casebook:example -->

`DisplayProfile.cs` contains the data object and two small view models.

{{code path="DisplayProfile.cs" region="dialog-model"}}

`MainWindow.axaml` shows the confirmed value.

{{code path="MainWindow.axaml" region="owner-view"}}

`MainWindow.axaml.cs` opens the dialog with the main window as owner. `Apply` updates the confirmed value only when a result comes back.

{{code path="MainWindow.axaml.cs" region="dialog-invocation"}}

`EditNameWindow.axaml` binds the text field to the separate draft.

{{code path="EditNameWindow.axaml" region="dialog-view"}}

`EditNameWindow.axaml.cs` closes with a valid result, or without one on cancel. An invalid draft leaves the dialog open.

{{code path="EditNameWindow.axaml.cs" region="dialog-buttons"}}

[Complete example project](../../../examples/dialog-edit/README.md)

## Verification and limits <!-- casebook:verification -->

In [Validation and drafts within a single view](https://maikho.github.io/Maiks-UI-Casebook/en/examples/display-name-validation/), the draft stays in the same view. Here the dialog has its own `DataContext`.

The headless test checks binding, cancel, close without result, blank input, confirmation and opening a fresh draft. See the pull request for CI. Native modality, focus, window buttons and screen readers are outside this test.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ShowDialog and the return value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L1082-L1168).
