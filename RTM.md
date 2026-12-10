# Requirements Traceability Matrix (RTM)

**Source:** Project: Adventure Game — Game Design Document (GDD), revision 2026.11.30.8  
**Scope:** Functional requirements, game rules, and non-functional requirements in GDD Sections 6–8.

## Status legend

- **Implemented; automated test suite passed (85 tests); manual demonstration pending** — implementation and mapped automated tests are present. The project author reported 85 passing local tests, and GitHub Actions passed for commit `c8f245c`. Manual scenario evidence is tracked separately.
- **Demonstration path documented; manual confirmation pending** — implementation and automated tests exist, but the corresponding GDD Section 9 end-to-end checklist has not yet been separately recorded as complete.
- **Build and automated tests verified** — local build/test results and the successful GitHub Actions run are recorded below.

Automated test success does not by itself complete the six manual demonstration checklists in GDD Section 9.

**Verification record (2026-12-10):** The project author reported that local `dotnet build` succeeded and `dotnet test` passed **85 tests**. The author also confirmed a successful GitHub Actions run on branch `lesson-10`, commit `c8f245c`; the workflow executes `dotnet restore`, `dotnet build --no-restore`, and `dotnet test --no-build`. A complete winning playthrough was also confirmed. The six individual Section 9 scenarios have not all been separately recorded as completed.

## Traceability matrix

| Requirement ID | Status | Implementation evidence | Verification evidence | Notes |
|---|---|---|---|---|
| AGB-FR-001 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Room.cs; Program.cs` | `RoomTests.cs; RoomConnectionTests.cs` | Multiple connected Room instances are created for the dungeon. |
| AGB-FR-002 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs; Room.cs` | `DarknessStateTests.cs; GrueCommandTests.cs` | Room display is handled through Program.ShowRoom and lighting rules. |
| AGB-FR-003 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Player.cs; GoCommand.cs; Door.cs; Goblin.cs` | `PlayerTests.cs; GrueCommandTests.cs; GoblinTests.cs` | Movement covers exits, closed doors, and guarded exits. |
| AGB-FR-004 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Player.cs; GoCommand.cs` | `PlayerTests.cs; RoomConnectionTests.cs` | Missing and unsupported exits are rejected during normal processing. |
| AGB-FR-005 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs; Room.cs; Lamp.cs` | `DarknessStateTests.cs; LampTests.cs; GrueCommandTests.cs` | Active Lamp illuminates its own room, whether carried or dropped. |
| AGB-FR-006 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs; GoCommand.cs; UseCommand.cs; OpenCommand.cs; InteractCommand.cs` | `GrueCommandTests.cs` | Central hazard handling and safe exceptions are covered by focused tests. |
| AGB-FR-007 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Lamp.cs; UseCommand.cs; Program.cs` | `LampTests.cs; ItemUseTests.cs; GrueCommandTests.cs` | Lamp toggling, dropped-light behavior, and carried-use restriction. |
| AGB-FR-008 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Room.cs; Item.cs; Program.cs` | `ItemTests.cs; RoomTests.cs` | Rooms hold collectible item references. |
| AGB-FR-009 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Player.cs; TakeCommand.cs` | `TakeTests.cs; ItemTests.cs` | Taking transfers the item from the room to inventory. |
| AGB-FR-010 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Player.cs; InventoryCommand.cs` | `TakeTests.cs; GrueCommandTests.cs` | Inventory supports multiple items and display. |
| AGB-FR-011 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Player.cs; DropCommand.cs` | `TakeTests.cs` | Dropping transfers the item to the current room. |
| AGB-FR-012 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Item.cs; UseCommand.cs; ICommand.cs` | `ItemUseTests.cs; LampTests.cs` | Use dispatches through item behavior. |
| AGB-FR-013 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Lamp.cs; Potion.cs; Weapon.cs; Goblin.cs; UseCommand.cs` | `ItemUseTests.cs; GrueCommandTests.cs` | Lamp, Potion, and Weapon have distinct use effects and target rules. |
| AGB-FR-014 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Door.cs; TreasureChest.cs; Program.cs` | `GrueCommandTests.cs; TreasureChestTests.cs` | Dungeon setup includes a locked door, an unlocked closed door, and a locked chest. |
| AGB-FR-015 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Door.cs; TreasureChest.cs; OpenCommand.cs` | `GrueCommandTests.cs; TreasureChestTests.cs` | Opening checks the compatible key; key objects remain in inventory. |
| AGB-FR-016 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `IOpenable.cs; Door.cs; TreasureChest.cs; OpenCommand.cs` | `GrueCommandTests.cs; TreasureChestTests.cs` | Openable objects share a capability; already-open behavior is tested. |
| AGB-FR-017 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `IInteractable.cs; Lever.cs; InteractCommand.cs; Room.cs` | `InteractableTests.cs; GrueCommandTests.cs` | Lever enables a passage and repeated interaction is covered. |
| AGB-FR-018 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Goblin.cs; Room.cs; Program.cs` | `GoblinTests.cs` | Room contains and displays registered creatures as applicable. |
| AGB-FR-019 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Goblin.cs; Program.cs` | `GoblinTests.cs; GrueCommandTests.cs` | Goblin guards a designated exit; Grue behavior is governed by darkness. |
| AGB-FR-020 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Goblin.cs; PlayerHealth.cs; Player.cs; Weapon.cs` | `GoblinTests.cs; ItemUseTests.cs` | Goblin wounds or defeats the player on guarded movement; Weapon removes it. |
| AGB-FR-021 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `TreasureChest.cs; Program.cs; Room.cs` | `TreasureChestTests.cs` | Chest begins locked and contains the designated Treasure. |
| AGB-FR-022 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `TreasureChest.cs; OpenCommand.cs; Room.cs; TakeCommand.cs` | `TreasureChestTests.cs; GrueCommandTests.cs` | Opening releases the Treasure as a collectible room item. |
| AGB-FR-023 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs; Player.cs` | `TreasureChestTests.cs; GrueCommandTests.cs` | Victory is tied to carrying the designated Treasure reference. |
| AGB-FR-024 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `PlayerHealth.cs; Program.cs; Goblin.cs` | `GoblinTests.cs; GrueCommandTests.cs` | Defeated health ends the session for Grue and Goblin outcomes. |
| AGB-FR-025 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs` | `GrueCommandTests.cs` | QUIT is a game-control command and remains safe in darkness. |
| AGB-RULE-001 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Room.cs; Player.cs; TreasureChest.cs; Program.cs` | `ItemTests.cs; TreasureChestTests.cs` | Initial placement and transfer logic preserve object identity. |
| AGB-RULE-002 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Player.cs; TakeCommand.cs; DropCommand.cs` | `TakeTests.cs; ItemTests.cs` | Take/drop transfer the same object reference between locations. |
| AGB-RULE-003 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Door.cs; Goblin.cs; Lever.cs; Room.cs` | `GrueCommandTests.cs; GoblinTests.cs; ItemUseTests.cs` | Door, Goblin, lever passage, and item state persist after changes. |
| AGB-RULE-004 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `ICommand.cs; IOpenable.cs; IInteractable.cs; Item.cs; UseCommand.cs; OpenCommand.cs; InteractCommand.cs` | `CommandDispatchTests.cs; ItemUseTests.cs; TreasureChestTests.cs; InteractableTests.cs` | Commands validate object capabilities and reject unsupported operations. |
| AGB-RULE-005 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Lamp.cs; Potion.cs; Weapon.cs; Door.cs; TreasureChest.cs; Lever.cs; Goblin.cs` | `LampTests.cs; ItemUseTests.cs; TreasureChestTests.cs; InteractableTests.cs` | Different object types implement distinct behavior. |
| AGB-NFR-001 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs` | `InputTests.cs; command tests` | Game is operated through a console text interface. |
| AGB-NFR-002 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs; command classes` | `GrueCommandTests.cs; command tests` | Commands provide result and failure feedback. |
| AGB-NFR-003 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs; command classes` | `InputTests.cs; GrueCommandTests.cs; CommandDispatchTests.cs` | Unknown and malformed input are handled separately from well-formed gameplay attempts. |
| AGB-NFR-004 | Demonstration path documented; manual confirmation pending | `Program.cs; RTM.md` | `GrueCommandTests.cs; GoblinTests.cs; TreasureChestTests.cs` | Use the GDD Section 9 scenarios to record repeatable end-to-end playthroughs. |
| AGB-NFR-005 | Build and automated tests verified | `Solution and project files; README.md; .github/workflows/dotnet.yml` | Successful GitHub Actions run for commit `c8f245c`; author-reported local `dotnet build` and 85 passing tests | Local build and tests passed; GitHub Actions passed on `lesson-10` commit `c8f245c`. README includes clone, restore, build, test, and run commands. |
| AGB-NFR-006 | Implemented; automated test suite passed (85 tests); manual demonstration pending | `Program.cs` | `GrueCommandTests.cs` | Tests cover context-sensitive interrupted-action narration; verify representative output in the demo. |

## Baseline demonstration evidence still to record

Use the six checklists in Section 9 of the GDD. Record the date, branch/commit, commands entered, expected result, and observed result for each completed scenario.

1. **9.1 Successful Adventure** — complete a full winning run and confirm victory occurs only after `TAKE TREASURE`.
2. **9.2 Darkness and Grue Defeat** — demonstrate safe exceptions, malformed-command handling, and fatal well-formed attempts in unlit darkness.
3. **9.3 Goblin Defeat** — in a separate run, take the second guarded-exit attack while Wounded and confirm terminal defeat.
4. **9.4 Command and Object Interaction** — verify case-insensitive parsing, malformed syntax, unsupported actions, incompatible keys, and repeated interactions.
5. **9.5 World-State Persistence** — revisit rooms and confirm item, door, Goblin, and lever-passage state persists.
6. **9.6 Voluntary Termination** — run `QUIT` in both a lit room and unlit darkness.

## Course deliverables (GDD Section 11)

- [ ] GitHub repository URL.
- [ ] 5-minute YouTube demo video showing build, run, and required gameplay features.
- [ ] 10-minute YouTube code walkthrough explaining implementation and major OOP concepts.
