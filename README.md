# Chess Mess PRO (C#)

Cross-platform desktop tournament manager built with Avalonia on .NET 11. Application version: **2.0.0**. Tournament data is stored in a SQLite database. JSON is used only to import older save files.

## Build and run

```powershell
dotnet build ChessMess.sln
dotnet run --project src\ChessMess.csproj
```

The app targets `net11.0` and runs on Windows, macOS, and Linux. `src/global.json` selects the .NET 11 SDK. Tournament rules live in `src/ChessMess.Core`.

## Tests

The MSTest project can be run with:

```powershell
dotnet test src\Tests\ChessMess.Tests.csproj
```

## Save files

Opslaan writes a SQLite database (`.db`) with tables `club`, `participant`, `game`, and `round_result`. The file next to the program, `chessmess.db`, opens automatically at startup. If that file is missing and `chessmess-data.json` or `chessmess-data.txt` is beside the program, it is imported once and saved as `chessmess.db`. Copy that database with the program to hand a tournament on.

Laden still accepts older JSON (`clubs`, `participants`, `results`, `games`, including numeric participant categories) and the original semicolon-delimited text format. Save again to store the imported tournament as SQLite. Category, Solkoff, and Sonneborn-Berger are calculated from age and game scores; they are not columns.
