# Adventure Game Capstone

A text-based dungeon exploration game developed in C# with .NET 11. The player explores interconnected rooms, collects and uses items, opens doors and a treasure chest, interacts with a lever, encounters a Goblin, and seeks the treasure.

## Requirements

- .NET SDK 11.0 or later
- Git (optional, for cloning the repository)

## Build and run

Open a terminal in the repository root (the folder containing the `.slnx` file), then run:

```bash
dotnet restore
dotnet build
dotnet run --project src/AdventureGame
```

## Run the automated tests

From the repository root:

```bash
dotnet test
```

The test project is `tests/AdventureGame.Tests/AdventureGame.Tests.csproj`. It uses xUnit.

## Solution structure

```text
.
├── .github/
│   └── workflows/
│       └── dotnet.yml
├── src/
│   └── AdventureGame/
│       ├── AdventureGame.csproj
│       └── C# source files for the game
├── tests/
│   └── AdventureGame.Tests/
│       ├── AdventureGame.Tests.csproj
│       └── xUnit test files
└── Project - Adventure Game - Capstone.slnx
```

## Commands

Commands are entered as text and are intended to be case-insensitive:

- `GO <direction>`
- `LOOK`
- `TAKE <object>`
- `DROP <object>`
- `USE <item> [ON <target>]`
- `OPEN <object>`
- `INTERACT <object>`
- `INVENTORY`
- `QUIT`

Supported directions include `NORTH`, `SOUTH`, `EAST`, and `WEST`.

## Gameplay features

- Connected rooms, room descriptions, movement, and invalid-movement feedback.
- Darkness, Lamp illumination, and the Grue hazard with safe exceptions.
- Item collection, inventory, dropping, and item-specific use behavior.
- Locked and unlocked doors, compatible keys, and persistent door state.
- Lever interaction and a persistent newly enabled passage.
- Goblin health consequences, healing with a Potion, and defeating a Goblin with a Weapon.
- Locked Treasure Chest, Chest Key, treasure access, and victory only after taking the Treasure.
- Voluntary termination with `QUIT`.

## Automated workflow

GitHub Actions is configured in `.github/workflows/dotnet.yml` to restore, build, and test the solution on pushes and pull requests targeting `lesson-10`.

## Project documentation

- `RTM.md` maps the GDD requirements to source files and tests.
- The Game Design Document (GDD) defines the authoritative functional, game-rule, non-functional, and demonstration requirements.

## Verification note

This package contains the source and test files. The automated test suite has **not been executed as part of preparing this documentation package**. Run `dotnet build` and `dotnet test` in the course environment and confirm the GitHub Actions run before treating the final build and test status as verified.
