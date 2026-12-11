# Adventure Game Requirement Traceability Matrix

This maps the requirement IDs from the Game Bible revision 2026.10.14
available in the local project materials. Confirm the IDs against GDD v1.7.0
before submission. Tests listed here are in AdventureGame.Tests/GameTests.cs.

| Requirement | Status | Implementation | Evidence |
|---|---|---|---|
| AGB-FR-001 | Implemented | Dungeon.cs / Room.cs | MovementIsCaseInsensitiveAndRejectsInvalidDirections |
| AGB-FR-002 | Implemented | Game.Describe | DarkRoomConcealsContentsAndAllowsReturning; demo |
| AGB-FR-003 | Implemented | Game.PlanGo / Fixture.cs | DoorSharedByBothExitsRemainsOpenAndDoesNotConsumeKey |
| AGB-FR-004 | Implemented | Game.PlanGo | MovementIsCaseInsensitiveAndRejectsInvalidDirections |
| AGB-FR-005 | Implemented | Game.Describe | DarkRoomConcealsContentsAndAllowsReturning |
| AGB-FR-006 | Implemented | Game.Execute / Grue.cs | AcceptedCommandsInDarknessTriggerGrue; UnavailableCommandsInDarknessDoNotRunOrTriggerGrue |
| AGB-FR-007 | Implemented | Lamp.PlanUse / Game.InDarkness | CanRelightCarriedLampButCannotGetDroppedLampInDarkness |
| AGB-FR-008 | Implemented | Room.Items / Dungeon.cs | InventoryTransfersOneItemAtATime |
| AGB-FR-009 | Implemented | Game.PlanTake / Player.Take | InventoryTransfersOneItemAtATime |
| AGB-FR-010 | Implemented | Player.Inventory / Game.ShowInventory | InventoryTransfersOneItemAtATime |
| AGB-FR-011 | Implemented | Game.PlanDrop / Player.Drop | InventoryTransfersOneItemAtATime |
| AGB-FR-012 | Implemented | Game.PlanUse / Item.cs | PotionAndWeaponRequireTheRightCondition |
| AGB-FR-013 | Implemented | Lamp / Potion / Weapon | Lamp, potion and weapon tests |
| AGB-FR-014 | Implemented | Door / TreasureChest | Door and chest tests |
| AGB-FR-015 | Implemented | OpenableFixture / Key | Door and chest tests |
| AGB-FR-016 | Implemented | IOpenable / OpenableFixture | Door and chest tests |
| AGB-FR-017 | Implemented | Lever / IInteractable | LeverChestAndVictoryAreSeparateActions |
| AGB-FR-018 | Implemented | Room.Creatures / Dungeon.cs | GoblinBlocksOnlyGuardedExitAndCanKillWoundedPlayer |
| AGB-FR-019 | Implemented | Grue / Goblin | Darkness and goblin tests |
| AGB-FR-020 | Implemented | Game.HandleGoblin / Weapon | Goblin and weapon tests |
| AGB-FR-021 | Implemented | TreasureChest / Dungeon.cs | LeverChestAndVictoryAreSeparateActions |
| AGB-FR-022 | Implemented | TreasureChest.OnOpened | LeverChestAndVictoryAreSeparateActions |
| AGB-FR-023 | Implemented | Game.PlanTake / Treasure | LeverChestAndVictoryAreSeparateActions |
| AGB-FR-024 | Implemented | Game.Execute / Game.HandleGoblin | Grue and goblin defeat tests |
| AGB-FR-025 | Implemented | Game.Quit / Program.Main | UnavailableCommandsInDarknessDoNotRunOrTriggerGrue; demo |
| AGB-RULE-001 | Implemented | Room / Player / TreasureChest | Inventory, state independence and chest tests |
| AGB-RULE-002 | Implemented | Player.Take / Player.Drop | InventoryTransfersOneItemAtATime |
| AGB-RULE-003 | Implemented | Room / OpenableFixture / Lever / Goblin | Door, lever, weapon and inventory tests |
| AGB-RULE-004 | Implemented | ICommand / IOpenable / IInteractable | Unavailable commands and lever tests |
| AGB-RULE-005 | Implemented | Item subclasses / Fixture subclasses | Lamp, potion, weapon and chest tests |
| AGB-NFR-001 | Implemented | Program.Main | Console demo |
| AGB-NFR-002 | Implemented | Commands / Game | Command and error assertions |
| AGB-NFR-003 | Implemented | Commands / ActionPlan | Invalid movement and unavailable-command tests |
| AGB-NFR-004 | Implemented | Dungeon / docs/demo.md | Repeatable victory and quit paths |
| AGB-NFR-005 | Implemented | AdventureGame.slnx / README.MD | Restore, build, test, run |
