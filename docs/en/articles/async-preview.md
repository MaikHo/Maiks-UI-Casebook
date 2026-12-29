# Async preview: discard stale results

A person clicks **Preview A**, then **Cancel preview**, and then **Preview B**. Even if A finishes late, B should stay on screen. Requesting cancellation does not guarantee that outcome: the operation might ignore cancellation or already be too far along.

## Try it <!-- casebook:expected-result -->

From the repository root, run `dotnet run --project examples/control-basics` and open **Async Preview**. The status shows `Loading A` or `Loading B`, followed by `Ready` and the result on success. **Cancel preview** clears the preview and shows `Canceled`. The demo uses a short delay to simulate an operation. It reads no files and calls no service. The headless test reproduces a late result without relying on fast clicks.

## The three files in reading order <!-- casebook:example -->

**View model:** The input is just `A` or `B`. The loader returns preview text, so this example needs no separate model object. The view model holds the display state and a unique reference to the current request. `Cancel` removes that reference before signaling the token. Starting a second request also replaces the active one. When the loader completes, the view model checks request identity on the UI thread immediately before changing the display.

{{code path="AsyncPreviewViewModel.cs"}}

**View and invocation:** The constructor creates the view model and assigns it to the `DataContext`. Both buttons call the same method with different inputs. `LastRequest` lets the headless test observe the actual task started by a click and wait for a late result to finish.

{{code path="AsyncPreviewView.axaml.cs"}}

**XAML:** Click handlers start and stop requests. Bindings read the status and result from the view model. `x:DataType` lets the build verify the bindings; it does not create a view model.

{{code path="AsyncPreviewView.axaml"}}

[Sample project and run command](../../../examples/control-basics/README.md)

## Async does not mean background thread <!-- casebook:async-thread -->

The button starts `StartAsync` on the UI thread. The call to `load(option, request.Token)` begins there too. `ConfigureAwait(false)` does not require the continuation to return to the captured context; it neither moves the loader call nor guarantees a thread switch. If the loader immediately returns an already completed task, the code after the first `await` can continue on the UI thread. `Ready` means the current loader succeeded, not that a frame has already been rendered.

| Situation | What applies to this example |
| --- | --- |
| Asynchronous file or network wait | Await a genuinely asynchronous service; the demo's `Task.Delay` only simulates waiting. |
| Expensive CPU work, such as large image processing | Explicitly run it on a worker, for example with `Task.Run` and cooperative cancellation. Do not change controls or UI-bound state there. |
| A result or fault from an older request | Check whether the request is still active inside the dispatcher callback. A new request may have started between queuing and executing the callback. |

`Cancel()` is not a wait for the loader to finish. Registered cancellation callbacks can execute synchronously on the calling thread. In this demo, keep them short, non-throwing and free of reentrant start/cancel actions. Expensive or faulty cancellation implementations introduce additional production requirements that this teaching example does not cover.

Version evidence: [Avalonia 12.2.1: Dispatcher.InvokeAsync](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs), [.NET 10.0.0: TaskAwaiter](https://github.com/dotnet/runtime/blob/60629d14374c56f1cb51819049ad1fa529307f8d/src/libraries/System.Private.CoreLib/src/System/Runtime/CompilerServices/TaskAwaiter.cs), [.NET 10.0.0: CancellationTokenSource](https://github.com/dotnet/runtime/blob/60629d14374c56f1cb51819049ad1fa529307f8d/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationTokenSource.cs).

## What the test covers <!-- casebook:verification -->

The headless test clicks the actual buttons. It holds A, cancels, lets B complete first, and only then completes A. The fake loader deliberately ignores cancellation. The test waits for both tasks to finish and checks that B remains visible. A fault and cooperative cancellation do not look like a successful preview. Controlled tasks determine the order, not elapsed time. Native windows and screen readers are not tested. Two actual button clicks also replace A with B directly, without clicking Cancel; a late fault from A must not overwrite B. An immediately completed loader also checks that invocation starts on the UI thread and the successful preview becomes visible.

## Sources <!-- casebook:sources -->

[Avalonia: UI thread](https://docs.avaloniaui.net/docs/app-development/threading), [.NET: cooperative cancellation](https://github.com/dotnet/docs/blob/main/docs/standard/threading/cancellation-in-managed-threads.md).
