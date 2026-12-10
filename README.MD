# Adventure Game

A text-based dungeon adventure written in C# (.NET 8) for COMP2400. The player explores rooms, uses a Lamp to survive darkness and the Grue, unlocks doors, pulls a Lever, defeats a Goblin, and opens the Treasure Chest to win.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git

Check the SDK with:

```powershell
dotnet --version
```

## Clone, Build, Test, and Run

```powershell
git clone https://github.com/KelvinRivera/Adventure-games.git
cd Adventure-games
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

## Repository Layout

| Path | Contents |
|---|---|
| `AdventureGame.sln` | Solution file |
| `src/AdventureGame/` | Game source code |
| `tests/AdventureGame.Tests/` | xUnit test project |
| `RTM.MD` | GDD Requirement Traceability Matrix |

## Commands

Commands are case-insensitive.

| Command | Effect |
|---|---|
| `GO <direction>` | Move `NORTH`, `SOUTH`, `EAST`, or `WEST` |
| `LOOK` | Show the current room (if it is lit) |
| `TAKE <item>` | Pick up an item |
| `DROP <item>` | Drop a carried item |
| `USE <item> [ON <target>]` | Use an item, for example `USE LAMP` or `USE WEAPON ON GOBLIN` |
| `OPEN <object>` | Open a door or the treasure chest |
| `INTERACT <object>` | Interact with an object such as the Lever |
| `INVENTORY` | List carried items |
| `MAP` | Bonus: show the rooms you have seen with light, their exits, and door states (`*` marks your room) |
| `QUIT` | End the game |

## Dungeon Map

| Room | Exits | Contents |
|---|---|---|
| Entrance (start, lit) | NORTH to Guard Room (Wooden Door, closed, unlocked), EAST to Gallery | |
| Guard Room | SOUTH to Entrance | |
| Gallery | WEST to Entrance, NORTH to Archive, EAST to Storage (Iron Door, locked) | Lamp, Old Coin, Copper Ring |
| Archive (dark) | SOUTH to Gallery | Iron Key, Brass Token |
| Storage | WEST to Gallery, NORTH to Workshop (only after `INTERACT LEVER`) | Lever, Weapon |
| Workshop | SOUTH to Storage, EAST to Inner Hall (guarded by the Goblin) | Potion, Goblin |
| Inner Hall | WEST to Workshop | Treasure Chest (locked), Chest Key |

## Walkthrough to Victory

```
GO EAST
TAKE LAMP
USE LAMP
GO NORTH
TAKE IRON KEY
GO SOUTH
OPEN IRON DOOR
GO EAST
TAKE WEAPON
INTERACT LEVER
GO NORTH
TAKE POTION
USE WEAPON ON GOBLIN
GO EAST
TAKE CHEST KEY
OPEN TREASURE CHEST
TAKE TREASURE
```
