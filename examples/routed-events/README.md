# Routed events: a three-control tree

[Deutsch](README.de.md)

Using the .NET 10 SDK, run the two locked profiles from the repository root:

```sh
dotnet restore examples/routed-events/old/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/routed-events/old/Probe.csproj
dotnet restore examples/routed-events/new/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/routed-events/new/Probe.csproj
```

The same `Program.cs` builds an artificial StackPanel → Border → Button tree on the Headless dispatcher. It raises custom routed events explicitly on the button, records the actual handler sender, verifies the source identity and checks the exact order. Both profiles expect a six-step tunnel/bubble route, a handled tunnel followed only by the chosen bubble observer, one default bubble callback, and one direct callback. No pointer, keyboard, native window or domain action is simulated. No separate ViewModel is needed. MIT; the two existing package graphs are reused without new package/version pairs.

Four additional cases check instance-handler changes during tunneling: two old bubble invocations remain in the current route, and only the next route uses the new handler. The inactive guard is still invoked on the current route but produces no simulated effect.
