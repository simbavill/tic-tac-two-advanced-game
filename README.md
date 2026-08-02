# Tic-Tac-Two Advanced Game

"Tic-Tac-Two" is a C#/.NET 9 board game project built around an expanded tic-tac-toe ruleset. It supports custom board sizes, configurable win conditions, human-vs-human and human-vs-AI play, and saving/loading games.

## What You Need

- .NET 9 SDK
- A terminal or command prompt

The project uses SQLite for local game storage.

## How To Play

The main playable experience is the console app.

From the `tic-tac-toe` folder:

```bash
dotnet run --project ConsoleApp
```

When the app starts, enter a username. You do not need a password.

From there you can:

- Start a new game
- Load a saved game
- Create or delete configurations
- Play against another human or against the AI

## Web Version

There is also a web app version of the game.

From the `tic-tac-toe` folder:

```bash
dotnet run --project WebApp
```

The browser version opens locally and uses the same game data store.

## Game Rules And Options

The game is more flexible than classic tic-tac-toe. A configuration can define:

- Board size
- Number of pieces needed in a row to win
- Optional special win grid
- When moving pieces becomes allowed
- When moving the grid becomes allowed

That means some matches play like a larger tic-tac-toe board with extra late-game movement rules.

## Save Data

Games and configurations are stored locally, so you can close the app and continue later from the load menu.

## Project Folder

The main solution lives in `tic-tac-toe/` and contains:

- `ConsoleApp` - terminal version of the game
- `WebApp` - browser version of the game
- `GameBrain` - core game logic
- `DAL` - data access and persistence
- `Domain` - game models
- `Helpers`, `MenuSystem`, `ConsoleUI` - shared support libraries

## Build The Solution

```bash
cd tic-tac-toe
dotnet build tic-tac-toe.sln
```

If you want to reset local state, delete the generated database and any saved JSON data, then run the app again.