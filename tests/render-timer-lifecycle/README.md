# Optional implementation diagnostic: render timer lifetime

This is an isolated developer diagnostic, **not a supported Avalonia
application API or an additional example dependency**. It uses reflection only
to observe the private implementation of the actual Avalonia 12.2.1 and 12.2.2
packages. The direct compile-time attempt with `new SleepLoopRenderTimer(60)`
and `Tick` on 12.2.1 was rejected by the reference assembly (CS1729/CS0122).
Do not use the reflection route as a design pattern in an application.

From the repository root with .NET 10 SDK:

```sh
dotnet restore tests/render-timer-lifecycle/old --locked-mode
dotnet run --project tests/render-timer-lifecycle/old --no-restore -c Release -- old
dotnet restore tests/render-timer-lifecycle/new --locked-mode
dotnet run --project tests/render-timer-lifecycle/new --no-restore -c Release -- new
```

The two projects compile the same original `Program.cs` against separate
locked package graphs. Each process captures the real callback thread,
clears Tick, checks that a 250 ms join does not terminate this background
thread, then resumes and verifies the same thread. Only the new package
implements IDisposable; it exits after Dispose within a five-second join
and rejects a subsequent non-null Tick. The old process exits normally
despite its background thread. The two bounded joins are observations,
not performance measurements. No full Headless session, drawing,
native window or arbitrary concurrent setter/Dispose behavior was tested.

Actual Linux x64 / .NET SDK 10.0.404 / runtime 10.0.15, four initial
versioned executions (two per package) and two per final locked project.
All compiled successful diagnostic runs: zero warnings/errors.
Dependencies are diagnostic-only; the existing delivered examples and
CI remain on their own package graph. Both packages Avalonia and
Avalonia.Remote.Protocol (12.2.1/12.2.2), MicroCom.Runtime 0.11.7, and
build-only Avalonia.BuildServices 12.0.0 declare MIT in their package
nuspec. Exact versions/content hashes are in the two lock files.
No upstream code or assets were copied.
