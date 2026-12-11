# Requirements Traceability Matrix

Status: IMPLEMENTED means the behavior exists in code. VERIFIED means an automated test (`dotnet test`, 112 passing) covers it. The demo-video checklist items in GDD section 9 are still to be recorded.

| Requirement | Status | Evidence (component, test) | Notes |
|---|---|---|---|
| AGB-FR-001 | VERIFIED | `Room.Connect`; `RoomTests`, `RoomConnectionTests` | Seven rooms, reciprocal links. |
| AGB-FR-002 | VERIFIED | `Program.ShowRoom`; `LampTests`, `GrueCommandTests` | Hidden when unlit. |
| AGB-FR-003 | VERIFIED | `Player.TryMove`, `GoCommand`; `PlayerTests`, `DoorTests` | Closed doors block movement. |
| AGB-FR-004 | VERIFIED | `Player.TryMove`; `PlayerTests` | Location and return direction preserved. |
| AGB-FR-005 | VERIFIED | `Program.HasLight`, `Room.IsLit`; `DarknessStateTests`, `LampTests` | Dropped active Lamp lights its room. |
| AGB-FR-006 | VERIFIED | Grue block in `Program.Main`; `GrueCommandTests` | Hazard runs before the normal effect. |
| AGB-FR-007 | VERIFIED | `Lamp.Toggle`; `LampTests` | USE does not auto-LOOK. |
| AGB-FR-008 | VERIFIED | `Room.Items`; `ItemTests` | |
| AGB-FR-009 | VERIFIED | `Player.TryTake`; `TakeTests` | |
| AGB-FR-010 | VERIFIED | `Player.Inventory`, `InventoryCommand`; `TakeTests` | |
| AGB-FR-011 | VERIFIED | `Player.TryDrop`; `TakeTests` | |
| AGB-FR-012 | VERIFIED | `UseCommand`, `Item.TryUse`; `ItemUseTests` | |
| AGB-FR-013 | VERIFIED | `Lamp`, `Potion`, `Weapon` overrides; `ItemUseTests` | Targets rejected for Lamp and Potion. |
| AGB-FR-014 | VERIFIED | Locked Iron Door, unlocked Wooden Door, `TreasureChest`; `DoorTests`, `TreasureChestTests`, `MapAndPantryTests` | Both door kinds exist in the shipped dungeon. |
| AGB-FR-015 | VERIFIED | `Door.TryOpen`, `TreasureChest.TryOpen`; `DoorTests`, `TreasureChestTests` | Keys not consumed. |
| AGB-FR-016 | VERIFIED | `IOpenable`, `OpenCommand`; `DoorTests` | Already-open feedback. |
| AGB-FR-017 | VERIFIED | `Lever`, `IInteractable`, `InteractCommand`; `LeverTests` | |
| AGB-FR-018 | VERIFIED | `Room.Goblins`; `GoblinTests` | |
| AGB-FR-019 | VERIFIED | `Goblin`; `GoblinTests` | |
| AGB-FR-020 | VERIFIED | `Goblin.TryBlockPassage`, `Player.ReceiveGoblinAttack`; `GoblinTests`, `ItemUseTests` | |
| AGB-FR-021 | VERIFIED | `TreasureChest`; `TreasureChestTests` | |
| AGB-FR-022 | VERIFIED | `TreasureChest.TryOpen`; `TreasureChestTests` | Treasure not takeable before opening. |
| AGB-FR-023 | VERIFIED | Victory check in `Program.Main`; `GrueCommandTests` | Derived from `Player.Carries`. |
| AGB-FR-024 | VERIFIED | `Player.IsDefeated`; `GoblinTests`, `GrueCommandTests` | |
| AGB-FR-025 | VERIFIED | QUIT branch; `GrueCommandTests` | |
| AGB-RULE-001 | VERIFIED | Room/Player collections; `TakeTests`, `TreasureChestTests` | |
| AGB-RULE-002 | VERIFIED | `TryTake`, `TryDrop`; `TakeTests` | |
| AGB-RULE-003 | VERIFIED | Persistent objects; `DoorTests`, `LeverTests` | |
| AGB-RULE-004 | VERIFIED | `Item.TryUse` default; `ItemUseTests` | |
| AGB-RULE-005 | VERIFIED | `IOpenable`, virtual `TryUse`; `ItemUseTests`, `TreasureChestTests` | |
| AGB-NFR-001 | VERIFIED | Console loop | |
| AGB-NFR-002 | VERIFIED | Command messages; `GrueCommandTests` | |
| AGB-NFR-003 | VERIFIED | `HasValidArguments`; `GrueCommandTests` | |
| AGB-NFR-004 | IMPLEMENTED | Winning route in `README.MD` | Demo video not yet recorded. |
| AGB-NFR-005 | VERIFIED | `README.MD`; clean build and test | |
| AGB-NFR-006 | VERIFIED | `DescribeInterruptedAttempt`; `GrueCommandTests` | |

## Additions beyond the ten lessons

- **Unlocked closed door (GDD 9.1):** the Pantry south of Gallery is behind a Wooden Door that needs no key. Evidence: `MapAndPantryTests.Pantry_UnlockedClosedDoorBlocksUntilOpenedWithoutAKey`.
- **MAP bonus command:** `MapCommand` draws every room connected to the current room, marks the player with `@`, and shows door states. It follows the same syntax, Grue and execute path as the other commands. Evidence: `MapAndPantryTests`.

- **Demo support:** a Cellar north of the Archive gives the dark Archive a second exit (GDD 9.2, "exit other than the entry route"). A Spare Lamp in the Gallery makes the "dropped, switched-off Lamp" cases reachable. Evidence: `GrueCommandTests.DarkArchive_ExitOtherThanTheEntryRouteIsFatalBeforeMovement`, `GrueCommandTests.DroppedSwitchedOffLamp_TakeAndUseInUnlitDarknessAreFatal`.
- **MAP fix:** links are drawn only between rooms that are really connected. Evidence: `MapAndPantryTests.Map_DoesNotDrawLinksBetweenRoomsThatAreOnlyAdjacentOnTheGrid`.

## Known gaps

- Several rooms can hold more than one Goblin only when they guard different exits; this is covered by `GoblinTests`, not by the shipped dungeon.
- The demo and code-walkthrough videos are not recorded.
