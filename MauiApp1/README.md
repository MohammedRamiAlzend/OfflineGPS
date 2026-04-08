# MauiApp1

A .NET MAUI Blazor Hybrid application targeting Android, iOS, Mac Catalyst, and Windows.

This project starts from the MAUI Blazor template and includes a custom offline GPS location flow on the `Counter` page using MAUI Essentials APIs.

## Features

- Cross-platform MAUI Blazor Hybrid app
- Blazor UI hosted in `BlazorWebView`
- Offline-capable GPS read (device location sensors)
- Connectivity status tracking (online/offline)

## Tech Stack

- .NET 10 (target frameworks: `net10.0-*`)
- .NET MAUI
- Blazor WebView (`Microsoft.AspNetCore.Components.WebView.Maui`)

## Project Structure

- `MauiProgram.cs`: DI registration and app startup configuration
- `MainPage.xaml`: Hosts the Blazor WebView
- `Components/Pages/Counter.razor`: Offline GPS UI and connectivity status
- `Services/ILocationService.cs`: Location service interface + implementation
- `Platforms/*`: Platform-specific app configuration and manifests

## Prerequisites

Install the following:

- .NET 10 SDK
- MAUI workload
- Platform tooling you plan to run:
  - Android SDK/emulator (or physical Android device)
  - Xcode (for iOS/Mac Catalyst, on macOS)
  - Windows App SDK prerequisites (for Windows target)

Install/verify MAUI workload:

```bash
dotnet workload install maui
dotnet workload list
```

## Build and Run

From the project folder:

```bash
dotnet restore
dotnet build
```

Run on Windows:

```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```

Run on Android:

```bash
dotnet build -t:Run -f net10.0-android
```

You can also run/debug from Visual Studio Code using your configured MAUI launch profile and device target.

## Offline GPS Flow

The custom location flow is implemented in:

- `Services/ILocationService.cs`
- `Components/Pages/Counter.razor`

Behavior:

- Requests `LocationWhenInUse` permission when needed
- Fetches location with `GeolocationAccuracy.High` and 15s timeout
- Shows latitude/longitude/altitude/accuracy
- Displays current connectivity state (online/offline)

## Platform Permissions Notes

### Android

Location permissions are already declared in `Platforms/Android/AndroidManifest.xml`:

- `ACCESS_FINE_LOCATION`
- `ACCESS_COARSE_LOCATION`

### iOS

If you plan to use location on iOS devices/simulator, add location usage description keys to `Platforms/iOS/Info.plist`, for example:

- `NSLocationWhenInUseUsageDescription`

Without these keys, iOS location permission prompts/reads may fail.

## Troubleshooting

- If MAUI workloads are missing, run `dotnet workload install maui`.
- If location returns `null`, check:
  - App permission status
  - Device GPS setting
  - Emulator capability support
- If Android run fails, verify an emulator/device is available.

## License

No license file is currently included in this repository.