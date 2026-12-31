# Storage paths and actual access

[Deutsch](README.de.md)

Run both independent console profiles from the repository root using the .NET 10 SDK:

```sh
dotnet restore examples/storage-uri/old/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/storage-uri/old/Probe.csproj -- old
dotnet restore examples/storage-uri/new/Probe.csproj --locked-mode
dotnet run --no-restore -c Release --project examples/storage-uri/new/Probe.csproj -- new
```

The same `Program.cs` runs in both profiles. It compares five entirely synthetic path strings, checks two non-file URIs, and verifies a real local file with an artificial payload. The program creates and removes only its own temporary file and directory. No UNC host is contacted. The source of a real UI storage item is the platform storage provider, not reflection; reflection here is solely a diagnostic against the installed framework's internal conversion and a controlled local fixture. No window, native picker, network share, or OS permission test is performed. Both package locks reuse the existing versioned diagnostic package graph. MIT example.
