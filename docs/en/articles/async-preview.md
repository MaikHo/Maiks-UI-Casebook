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

`Cancel()` does not wait for the loader to finish. Registered cancellation callbacks can execute synchronously on the calling thread. Keep them short and non-throwing. The next section extends the example to cover a bounded but important case: a synchronous callback starts a newer preview on the UI thread.

Version evidence: [Avalonia 12.2.1: Dispatcher.InvokeAsync](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Threading/Dispatcher.Invoke.cs), [.NET 10.0.0: TaskAwaiter](https://github.com/dotnet/runtime/blob/60629d14374c56f1cb51819049ad1fa529307f8d/src/libraries/System.Private.CoreLib/src/System/Runtime/CompilerServices/TaskAwaiter.cs), [.NET 10.0.0: CancellationTokenSource](https://github.com/dotnet/runtime/blob/60629d14374c56f1cb51819049ad1fa529307f8d/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationTokenSource.cs).

## A callback starts a newer preview <!-- casebook:callback-reentry -->

A cancellation callback is not merely a later notification. In the tested flow the loader calls `token.Register(...)`; `Cancel()` invokes the registered callback synchronously. If that callback starts C, the earlier `Cancel` or `StartAsync("B")` call is still on the stack. All actions run on the same UI thread, but their logical states overlap. `PropertyChanged` can also start a request synchronously.

| Controlled sequence | Before the correction | After the correction |
| --- | --- | --- |
| Cancel A; cancellation callback starts C | Loaders A, C; display incorrectly says `Canceled` while C waits | Loaders A, C; `Loading C` |
| B replaces A; A's cancellation callback starts C | Loaders A, C, B; display says `Loading B` even though C is current | Loaders A, C; `Loading C`; B's loader is never invoked |
| `PropertyChanged` for `Loading B` starts C | Without the check after `Show`, loader B is invoked too | Only loader C; `Loading C` |
| Complete C; A delivers afterward | The late result must not replace C | `Ready`, `Preview C` remains visible |

When replacing a request, set its reference **before** `previous.Cancel()` and check that reference again afterward. The check after `Show` is also necessary because its event subscribers can reenter synchronously. On explicit cancellation, `Cancel` first sets the reference to null and displays `Canceled`, then signals the old token. A newer C started later in that same call can therefore keep its own display state. This prevents unnecessary work before invoking the loader and complements the identity check that is still required immediately before publishing a result.

The three counterexamples use the same bound view model and actual button clicks in the Linux headless host of Avalonia 12.2.1 / .NET 10. C waits on a TaskCompletionSource, not a sleep. Two cases failed against the original code; a separate negative control without the second identity check also failed. The correction does not make the example generally reentrancy- or thread-safe. It assumes non-throwing callbacks and UI-thread access; exceptions from cancellation callbacks or event subscribers, blocking work, native interaction, and external side effects are not covered. In particular, .NET permits `Cancel()` to propagate an `AggregateException` from callbacks. Production code must handle that failure path explicitly.

Source evidence: [.NET 10.0.15: CancellationTokenSource.Cancel](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationTokenSource.cs#L230-L280), [.NET 10.0.15: ExecuteCallbackHandlers](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationTokenSource.cs#L695-L815), [.NET 10.0.15: CancellationToken.Register](https://github.com/dotnet/runtime/blob/a3788b71495457354b64ca8040b6ded5ff6ca4f9/src/libraries/System.Private.CoreLib/src/System/Threading/CancellationToken.cs#L133-L163). [Reproducible headless test in the repository](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs).

## What the test covers <!-- casebook:verification -->

The headless test clicks the actual buttons. It holds A, cancels, lets B complete first, and only then completes A. The fake loader deliberately ignores cancellation. The test waits for both tasks to finish and checks that B remains visible. A fault and cooperative cancellation do not look like a successful preview. Controlled tasks determine the order, not elapsed time. Native windows and screen readers are not tested. Two actual button clicks also replace A with B directly, without clicking Cancel; a late fault from A must not overwrite B. An immediately completed loader also checks that invocation starts on the UI thread and the successful preview becomes visible.

## Sources <!-- casebook:sources -->

[Avalonia: UI thread](https://docs.avaloniaui.net/docs/app-development/threading), [.NET: cooperative cancellation](https://github.com/dotnet/docs/blob/main/docs/standard/threading/cancellation-in-managed-threads.md).
