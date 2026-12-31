# Direction and offset probe

Run from the repository root with .NET 10 SDK:

```sh
dotnet restore tests/shadow-direction/old/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project tests/shadow-direction/old/Probe.csproj -- old
dotnet restore tests/shadow-direction/new/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project tests/shadow-direction/new/Probe.csproj -- new
```

Four angles at depth 8, explicit X/Y snapshot control and directly constructed immutable 45° effect. Each profile asserts numeric values to a tolerance of 0.000001, then prints rounded values. The previous behavior is deliberately asserted on the old version, not recommended. The two unchanged package graphs are reused from the existing diagnostic profiles. No platform initialization, screenshot, rendering or native test, and no new delivered package.
