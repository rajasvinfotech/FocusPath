# FocusPath

FocusPath is an offline-first personal execution system built with .NET 10 MAUI Blazor Hybrid. It converts direction into goals, milestones, chunks, actionable tasks, a Daily Top 3, commitment reminders, focus sessions, and reviews.

## Privacy
No account, cloud backend, analytics, advertising, remote logging, or AI API is used. Domain data is stored as JSON in `FileSystem.Current.AppDataDirectory`.

## Prerequisites
- .NET 10 SDK
- MAUI workload: `dotnet workload install maui`
- Android SDK/emulator; Visual Studio 2026 or current .NET 10-compatible tooling

## Build
```bash
dotnet restore FocusPath.sln
dotnet build src/FocusPath.App/FocusPath.App.csproj -f net10.0-android
dotnet test tests/FocusPath.Tests/FocusPath.Tests.csproj
```

Windows:
```powershell
dotnet build src/FocusPath.App/FocusPath.App.csproj -f net10.0-windows10.0.19041.0
```

See `docs/PHASES.md`, `docs/ARCHITECTURE.md`, and `docs/ANDROID-RELEASE.md`.
