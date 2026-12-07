# Contributing to TN Media Player

Thank you for checking out **TN Media Player**! Contributions, bug reports, translations, and feature suggestions are welcome.

## Prerequisites
- **OS:** Windows 10 or Windows 11 (x64)
- **SDK:** [.NET 10 SDK](https://dotnet.microsoft.com/) (with Windows Desktop / WPF workload)

## Build & Run from Source
```powershell
dotnet restore TNMediaPlayer.csproj
dotnet build TNMediaPlayer.csproj
dotnet run --project TNMediaPlayer.csproj
```

## Publish Standalone `.exe`
```powershell
dotnet publish TNMediaPlayer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish\release
```

## Pull Request Guidelines
- Keep code clean, readable, and consistent with existing C# / WPF conventions.
- Verify `dotnet build TNMediaPlayer.csproj` finishes with 0 warnings and 0 errors.
- Avoid committing generated binaries (`bin/`, `obj/`, `publish/`), personal screenshots, or local `.json` cache files.
- If you add a new NuGet package or third-party asset, verify its license compatibility and update `THIRD-PARTY-NOTICES.txt`.

## License
By contributing, you agree that your contributions will be licensed under the **MIT License** (see [LICENSE](LICENSE)).
