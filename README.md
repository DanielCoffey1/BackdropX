# BackdropX

A minimal Windows 11 app that lets you browse popular wallpapers from Wallhaven and set them as your desktop background with one click.

## Features

- 🎨 Browse popular wallpapers from Wallhaven API
- 🖼️ Clean, compact UI with sidebar navigation (Zen Browser style)
- ⚡ One-click wallpaper setting
- 🌓 Automatic light/dark theme support
- 🔄 Refresh to load new wallpapers

## Requirements

- Windows 11 (x64)
- .NET 8.0 Desktop Runtime (for running the app)
- Windows App SDK 1.5 Runtime (required to run WinUI 3 apps)

### Installing Required Runtimes

**To run the app, you need both:**

1. **.NET 8.0 Desktop Runtime**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Choose "Run desktop apps" → ".NET Desktop Runtime 8.0.x" → x64 installer

2. **Windows App SDK 1.5 Runtime**
   - Download from: https://aka.ms/windowsappsdk/1.5/stable/msix-installer
   - Or search for "Windows App SDK 1.5 Runtime" on Microsoft's website
   - Install the x64 version: `Microsoft.WindowsAppRuntime.1.5_1.5.240627000_x64.msix`

**For Development:**
- .NET 8.0 SDK
- Visual Studio 2022 (17.8 or later) with:
  - .NET desktop development workload
  - Windows App SDK extension

## Building

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd BackdropX
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Build the project:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

Or open `BackdropX.csproj` in Visual Studio and press F5 to build and run.

## Project Structure

```
BackdropX/
├── App.xaml/cs              # Application entry point
├── MainWindow.xaml/cs        # Main window with sidebar
├── Models/
│   └── WallpaperItem.cs     # Data models
├── Services/
│   ├── WallhavenClient.cs   # API client
│   └── WallpaperSetter.cs   # Windows wallpaper API wrapper
├── ViewModels/
│   └── WallpapersViewModel.cs # MVVM view model
└── Views/
    └── WallpapersPage.xaml/cs # Wallpapers grid view
```

## Usage

1. Launch the app
2. Wait for wallpapers to load (fetches ~30 popular wallpapers)
3. Hover over any wallpaper to see the "Set as Background" button
4. Click to set it as your desktop wallpaper

## Technical Details

- **Framework**: WinUI 3 (Windows App SDK)
- **Language**: C#
- **API**: Wallhaven.cc (public API, no authentication required)
- **Wallpaper Setting**: Uses `SystemParametersInfo` Windows API via P/Invoke
- **Image Cache**: Stored in `%TEMP%\BackdropX\`

## Notes

- The app requires internet connection to fetch wallpapers
- Wallpapers are downloaded temporarily and set via Windows API
- No authentication, telemetry, or settings pages (MVP only)
