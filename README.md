# KeyFlag

KeyFlag is a lightweight Windows 11 tray application that shows a country flag for the keyboard layout assigned to the foreground application's input thread. Version 0.1.0 supports Greek (Greece) and English (United States); other layouts display a neutral question mark icon and their language ID in the tooltip.

It uses the Windows APIs `GetForegroundWindow`, `GetWindowThreadProcessId`, and `GetKeyboardLayout`. A 500 ms UI dispatcher timer polls the foreground input thread so the icon follows both application changes and keyboard layout changes. No system files are changed, no network requests are made at runtime, and no administrator access is required.

## For Windows users

Download `KeyFlag.exe` from the latest successful run under the repository's **Actions → Windows build → Artifacts**. Extract the downloaded artifact if GitHub provides it as a zip, then double-click `KeyFlag.exe`. It is a self-contained Windows x64 executable; users do not need to install .NET.

KeyFlag starts in the notification area. If the icon is hidden, open the tray overflow menu. Right-click the icon to view About or exit. Settings is a disabled placeholder in this release.

## Build from source

- Windows 11 to run the application
- .NET 10 SDK to build

The project targets `net10.0-windows`, enables WPF and Windows Forms, and enables Windows targeting for cross compilation.

## Build

From a .NET 10 SDK environment:

```bash
dotnet restore
dotnet build -c Release
```

Publish one self-contained Windows x64 executable:

```bash
dotnet publish KeyFlag/KeyFlag.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o artifacts/KeyFlag-win-x64
```

Run `artifacts/KeyFlag-win-x64/KeyFlag.exe` on Windows 11. .NET's single-file deployment bundles application files and extracts bundled native runtime libraries at launch. [Microsoft's single-file deployment documentation](https://learn.microsoft.com/dotnet/core/deploying/single-file/overview) describes this behavior.

## Development and validation

The source is designed to cross compile from Ubuntu with the .NET Windows targeting packs restored by the SDK. Actual tray behavior and layout detection must be validated on Windows 11. The GitHub Actions workflow builds on `windows-latest` and uploads the standalone x64 executable as an artifact.

Manual Windows validation should cover Greek and English switching with Win+Space, switching between foreground applications with different layouts, unsupported layouts, notification area overflow, and repeated startup and clean shutdown.

## Repository publication

The source tree is ready for a Git repository. It has not been published. Before creating a remote repository, confirm the GitHub owner/account and repository visibility; the recommended initial visibility is private.
