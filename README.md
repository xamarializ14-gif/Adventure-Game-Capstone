# Adventure Game Capstone

A text-based dungeon exploration game developed in C# with .NET 11. Explore interconnected rooms, collect and use items, solve door and lever interactions, encounter a Goblin and the Grue, and recover the treasure.

## Requirements

- .NET SDK 11.0 or later
- Git

## Clone, build, test, and run

Clone the public repository and enter its directory:

```bash
git clone https://github.com/xamarializ14-gif/Adventure-Game-Capstone.git
cd Adventure-Game-Capstone
```

Restore dependencies, build the solution, run the automated tests, and start the game:

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

Run all commands from the repository root (the directory containing `Project - Adventure Game - Capstone.slnx`).

## Solution structure

```text
.
├── .github/workflows/dotnet.yml
├── .gitignore
├── Project - Adventure Game - Capstone.slnx
├── README.md
├── RTM.md
├── src/AdventureGame/       # Game source and project file
└── tests/AdventureGame.Tests/ # xUnit test project
```

## Player commands

Commands are case-insensitive:

- `GO <direction>` — move through an available exit (`NORTH`, `SOUTH`, `EAST`, `WEST`).
- `LOOK` — inspect the current room.
- `TAKE <object>` / `DROP <object>` — manage items.
- `USE <item> [ON <target>]` — use an item, optionally on a named target.
- `OPEN <object>` — open a door or treasure chest when permitted.
- `INTERACT <object>` — interact with objects such as the lever.
- `INVENTORY` — display carried items.
- `QUIT` — end the game voluntarily.

## Gameplay features

- Interconnected rooms, movement, room descriptions, and invalid-movement feedback.
- Darkness, Lamp illumination (including an active dropped Lamp), and the Grue hazard with safe exceptions.
- Item collection, inventory, dropping, and item-specific use behavior.
- Locked doors and an unlocked-but-closed door; compatible keys and persistent door state.
- Lever interaction and a persistent newly enabled passage.
- Goblin attacks, player health states, Potion healing, and defeating a Goblin with a Weapon.
- Locked Treasure Chest, Chest Key, treasure access, and victory only after obtaining the Treasure.
- Voluntary termination with `QUIT`.

## Automated workflow

GitHub Actions is configured in `.github/workflows/dotnet.yml`. On pushes and pull requests targeting `lesson-10`, it restores, builds, and tests the solution using .NET 11 on Windows.

## Documentation

- `RTM.md` maps the GDD functional requirements, game rules, and non-functional requirements to implementation and verification evidence.
- The authoritative specification is the Adventure Game GDD, revision `2026.11.30.8`.

## Verification record

- Local verification reported by the project author: `dotnet build` succeeded and `dotnet test` passed **85 tests**.
- GitHub Actions: successful workflow run for branch `lesson-10`, commit `c8f245c` (`Complete unlocked door requirement and update documentation`). The workflow performs restore, build, and test.
- Manual playthrough: a complete winning adventure was completed and displayed `You recovered the Treasure. Victory!`.
- The six individual GDD Section 9 demonstration checklists have **not all been separately documented as completed**. See `RTM.md`; do not treat automated tests as a substitute for the remaining manual scenario evidence.
