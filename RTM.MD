# Requirement Traceability Matrix (RTM)

Source: *COMP2400 Adventure Game - Lesson 00 - Game Design Document (GDD) v1.7.0*, section 10.

All source files are in `src/AdventureGame/`. All test files are in `tests/AdventureGame.Tests/`.

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| AGB-FR-001 | DONE | `Room.Connect` in `Room.cs`; dungeon built in `Program.Main` (`Program.cs`); `RoomConnectionTests.cs`, `RoomTests.cs` | Seven rooms with reciprocal exits. |
| AGB-FR-002 | DONE | `Program.ShowRoom` (`Program.cs`); `LookCommand.cs`; `RoomTests.cs` | Shows description, exits, items, doors, mechanisms, creatures, and the chest. |
| AGB-FR-003 | DONE | `Player.TryMove` (`Player.cs`); `GoCommand.cs`; `DoorTests.TryMove_RejectsClosedDoorWithoutChangingReturnDirection` | Closed doors block movement until opened. |
| AGB-FR-004 | DONE | `Player.TryMove` (`Player.cs`); `PlayerTests.cs`, `DarknessStateTests.Movement_RecordsReturnAndRejectsChangesAfterFailure` | Unknown direction, missing exit, closed door, and Goblin guard all keep the player in place. |
| AGB-FR-005 | DONE | `Room.IsLit` (`Room.cs`); `Program.HasLight`, `Program.ShowRoom` (`Program.cs`); `DarknessStateTests.cs`, `DoorTests.RoomDisplay_ShowsDoorButConcealsUnlitArchive` | The Archive is dark. Lamps in other rooms do not light the current room. |
| AGB-FR-006 | DONE | Grue hazard block in `Program.Main`; `ICommand.DescribeInterruptedAttempt` (`ICommand.cs`); `GrueCommandTests.cs` | Safe exceptions: return through the entry exit, and USE on a carried switched-off Lamp. QUIT and malformed input are safe. |
| AGB-FR-007 | DONE | `Lamp.cs`; `UseCommand.cs`; `LampTests.cs`, `GrueCommandTests.Lamp_ReactivationInArchive_RequiresLookForRoomRedisplay` | Switch state is preserved by TAKE and DROP. A dropped, switched-on Lamp lights its room. |
| AGB-FR-008 | DONE | `Room.PlaceItem`, `Room.Items` (`Room.cs`); `ItemTests.Room_StoresOriginalReferencesAndRejectsDuplicatePlacement` | |
| AGB-FR-009 | DONE | `Player.TryTake` (`Player.cs`); `TakeCommand.cs`; `TakeTests.cs` | |
| AGB-FR-010 | DONE | `Player.Inventory` (`Player.cs`); `InventoryCommand.cs`; `Program.ShowInventory` | |
| AGB-FR-011 | DONE | `Player.TryDrop` (`Player.cs`); `DropCommand.cs`; `TakeTests.cs` | |
| AGB-FR-012 | DONE | `Item.TryUse` (virtual, `Item.cs`); `UseCommand.cs`; `ItemUseTests.VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback` | |
| AGB-FR-013 | DONE | `Lamp.cs`, `Potion.cs`, `Weapon.cs` overrides; `ItemUseTests.cs`, `GrueCommandTests.Items_*` | Lamp toggles; Potion heals only when Wounded; Weapon removes the named Goblin; Lamp and Potion reject targets. |
| AGB-FR-014 | DONE | `Door.cs`; `TreasureChest.cs`; `Program.Main` places the locked Iron Door (Gallery EAST) and the unlocked, closed Wooden Door (Entrance NORTH); `DoorTests.cs`, `TreasureChestTests.cs` | The chest starts locked. |
| AGB-FR-015 | DONE | `Door.TryOpen` (`Door.cs`); `TreasureChest.TryOpen` (`TreasureChest.cs`); `DoorTests.TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt` | Keys are matched by reference and are not consumed. |
| AGB-FR-016 | DONE | `IOpenable.cs`; `OpenCommand.cs`; `Room.FindOpenable` (`Room.cs`); `DoorTests.UnlockedDoor_OpensWithoutAKey` | Opening an already-open object reports "already open". |
| AGB-FR-017 | DONE | `IInteractable.cs`; `Lever.cs`; `InteractCommand.cs`; `LeverTests.cs`, `GrueCommandTests.Lever_PassageAppearsOnlyAfterInteractionAndPersists` | The Lever connects Storage NORTH to Workshop. Repeating reports no change. |
| AGB-FR-018 | DONE | `Room.PlaceGoblin`, `Room.Goblins` (`Room.cs`); `GoblinTests.Placement_*` | |
| AGB-FR-019 | DONE | `Goblin.cs` (guards one exit); Grue logic in `Program.Main`; `GoblinTests.cs`, `GrueCommandTests.cs` | |
| AGB-FR-020 | DONE | `Goblin.TryBlockPassage` (`Goblin.cs`); `Player.ReceiveGoblinAttack` (`Player.cs`); `GoblinTests.GuardedMovement_WoundsThenDefeatsWithoutMoving` | Healthy becomes Wounded; Wounded becomes Defeated. A defeated Goblin is removed. |
| AGB-FR-021 | DONE | `TreasureChest.cs`; placed in Inner Hall by `Program.Main`; `TreasureChestTests.cs` | |
| AGB-FR-022 | DONE | `TreasureChest.TryOpen` places the Treasure in the room; `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory` | `TAKE TREASURE` fails before the chest is opened. |
| AGB-FR-023 | DONE | Victory check `player.Carries(treasure)` in `Program.Main`; `GrueCommandTests.Treasure_LockedThenReleasedAndTakenEndsGameInVictory` | |
| AGB-FR-024 | DONE | `Player.Defeat`, `Player.IsDefeated` (`Player.cs`); `PlayerHealth.cs`; `GoblinTests.Defeat_TransitionsDirectlyToTerminalHealth` | Grue and Goblin share one defeat rule. |
| AGB-FR-025 | DONE | QUIT handling in `Program.Main`; `InputTests.NormalizeInput_NullStillMapsToQuit` | Safe in darkness. |
| AGB-RULE-001 | DONE | `Room.PlaceItem` rejects duplicates (`Room.cs`); `ItemTests.Room_StoresOriginalReferencesAndRejectsDuplicatePlacement` | |
| AGB-RULE-002 | DONE | `Player.TryTake`, `Player.TryDrop` (`Player.cs`); `TakeTests.cs` | |
| AGB-RULE-003 | DONE | State kept in `Door`, `Lever`, `Goblin` removal, `Room` items; `GrueCommandTests.Door_UnlockAndRoundTrip_PreserveKeyAndDoorState`, `GrueCommandTests.Lever_PassageAppearsOnlyAfterInteractionAndPersists` | |
| AGB-RULE-004 | DONE | `IOpenable`, `IInteractable` capability checks in `OpenCommand.cs`, `InteractCommand.cs`; `InteractableTests.Room_RegistersDifferentInteractiveTypesAndDispatchesByCapability` | `TAKE LEVER` is rejected. |
| AGB-RULE-005 | DONE | Polymorphic `Item.TryUse` overrides in `Lamp.cs`, `Potion.cs`, `Weapon.cs`; `Door` and `TreasureChest` implement `IOpenable` differently | |
| AGB-NFR-001 | DONE | Console loop in `Program.Main` | |
| AGB-NFR-002 | DONE | Every command writes a result message; Grue prints a clear defeat message | |
| AGB-NFR-003 | DONE | `ICommand.HasValidArguments` syntax checks; `CommandDispatchTests.cs`, `GrueCommandTests.UnknownVerbInDarkness_IsRejectedAndRetreatStillWorks` | No crashes on unknown or malformed input. |
| AGB-NFR-004 | DONE | Fixed dungeon in `Program.Main`; walkthrough in `README.MD` | Repeatable play paths cover the Baseline Demonstration Scenario. |
| AGB-NFR-005 | DONE | `AdventureGame.sln`, `.csproj` files; build and run steps in `README.MD` | |
| AGB-NFR-006 | DONE | `DescribeInterruptedAttempt` in each command class; `GrueCommandTests.InterruptedCommands_KeepTheirNarrationAndSkipNormalEffects` | |

## Bonus

| Requirement | Status | Evidence (Component, Artifact, Source File) | Notes |
|---|---|---|---|
| Capstone Bonus 1 - Dungeon Map Feature (`MAP`) | DONE | `MapCommand.cs` (implements `ICommand`); `Player.MarkExplored`, `Player.ExploredRooms` (`Player.cs`); `Program.RecordExploration` (`Program.cs`) | Lists only rooms seen with light, so darkness never reveals a room. Unseen neighbors show as "(unexplored)". `MAP` in unlit darkness is a well-formed action and triggers the Grue (AGB-FR-006). |
