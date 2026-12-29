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

## A closing veto and the dialog result are separate states <!-- casebook:closing-result -->

The sample does not install a `Closing` handler that prevents closure. If you add an unsaved-changes confirmation, for example, checking only the returned value is no longer sufficient: Avalonia 12.2.1 stores the argument to `Close(result)` **before** evaluating the `Closing` events. When a handler sets `e.Cancel = true`, the dialog remains open and the task from `ShowDialog<T>()` stays pending. The stored result is not reset. Parameterless `Close()` does not reset it either.

| Action in the same dialog | Dialog/task | Confirmed profile in the main window |
| --- | --- | --- |
| Start with Blair | open / pending | Blair |
| Confirm “Vetoed result”, first `Closing` vetoed | open / pending | Blair |
| Then Cancel in the sample (`Close()`), closure allowed | closed / completed | **Vetoed result** (the earlier stored result) |
| New dialog, veto again for “Second vetoed result” | open / pending | Vetoed result |
| Then explicit `Close(null)`, closure allowed | closed / completed with null | Vetoed result (unchanged) |

These profile values come from the actual headless diagnostic. They are not a recommendation to apply a rejected draft.

**Practical design rule:** Finish validation, confirmation and domain approval before the final `Close(accepted)`. Do not assign a final result while an application-level confirmation can still be vetoed. A custom Cancel button for a nullable reference result can explicitly call `Close(null)`. This does not guarantee behavior for native title-bar closure, owner closure or additional veto handlers: design and test those paths separately when the application introduces closing vetoes. Domain logic must not treat a mere attempt to close as confirmation.

The [reproducible diagnostic](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/dialog-edit-headless/Program.cs) uses the same views and view models as above; only the test installs an extra handler in each attempt that rejects the first closure. The second attempt starts a new dialog. Run `dotnet restore tests/dialog-edit-headless --locked-mode` and `dotnet run --project tests/dialog-edit-headless --configuration Release --no-restore` to check both counterexamples alongside the normal workflow. No new sample dependency, no native platform/title-bar/screen-reader test.

## Sources <!-- casebook:sources -->

[Avalonia 12.2.1: ShowDialog and the return value](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L1082-L1168).

[Avalonia 12.2.1: Close, Close(result) and cancellation](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Window.cs#L567-L678).
