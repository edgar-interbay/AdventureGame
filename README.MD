# Adventure Game

A text-based dungeon adventure written in C# (.NET 10) for COMP2400. The player explores rooms, uses items, avoids the Grue and a Goblin, and wins by taking the Treasure from a locked chest.

## Requirements

- .NET SDK 10.0 or later
- Git

## Clone, build, test, run

```cmd
git clone https://github.com/edgar-interbay/AdventureGame.git
cd AdventureGame
dotnet restore
dotnet build
dotnet test
dotnet run --project src/AdventureGame
```

## Commands

`GO <direction>`, `LOOK`, `TAKE <item>`, `DROP <item>`, `USE <item> [ON <target>]`, `OPEN <object>`, `INTERACT <object>`, `MAP`, `INVENTORY`, `QUIT`. Input is case-insensitive.

`MAP` is the bonus feature. It draws every room currently connected to your position, marks your room with `@`, and shows doors. Like every other command it is fatal in unlit darkness. The Pantry (south of Gallery) is behind an unlocked Wooden Door: `OPEN WOODEN DOOR` opens it without a key.

## Winning route

```text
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
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
TAKE CHEST KEY
OPEN TREASURE CHEST
TAKE TREASURE
```

Going EAST from Workshop before defeating the Goblin wounds you. A second attempt while wounded ends the game, and the Potion heals you. Any recognized command begun in an unlit dark room, other than retreating the way you came or turning on a carried Lamp, is fatal.

## Project layout

- `src/AdventureGame`: game source (`Room`, `Player`, `Item`, `Lamp`, `Potion`, `Weapon`, `Door`, `Lever`, `Goblin`, `TreasureChest`, `ICommand` and its command classes, `IOpenable`, `IInteractable`).
- `tests/AdventureGame.Tests`: xUnit tests, including console-level tests that run the real command loop.
- `RTM.MD`: requirements traceability matrix.

## History

One commit per lesson, `Lesson 01` through `Lesson 10`, each on its own `lesson-NN` branch.
