# EventEase

EventEase is a Blazor WebAssembly event-registration demo built with .NET 10.

## Features

- Browse events and view event details.
- Register with name and email validation.
- Track the current browser session and event check-ins.
- Edit event-card details with validation.

## Run locally

Install the .NET 10 SDK, then run:

```powershell
dotnet restore
dotnet run
```

## Build for release

```powershell
dotnet publish EventEase.csproj --configuration Release
```

## GitHub

The workflow in `.github/workflows/build.yml` runs a Release build for pushes and pull requests targeting `main`. It validates the project but does not publish to GitHub Pages.

## State and deployment notes

Session and attendance data are held in memory in the browser app. They are shared across routes in the current app instance, but reset on reload and are not shared across users or devices. This demo has no authentication, backend, or durable registration storage; do not use its attendance totals as authoritative event records.
