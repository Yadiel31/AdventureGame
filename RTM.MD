# Adventure Game Requirement Traceability Matrix

Reviewed against **Game Design Document v1.7.0**. Automated evidence is in
AdventureGame.Tests/GameTests.cs; the six baseline demonstration groups are
mapped to repeatable paths in docs/demo.md.

| Requirement | Status | Implementation | Evidence |
|---|---|---|---|
| AGB-FR-001 | Implemented | Dungeon.cs / Room.cs | MovementAndItemTransfersAreCaseInsensitive |
| AGB-FR-002 | Implemented | Game.Describe | DarkRoomConcealsContentsAndAllowsRetreat; demo |
| AGB-FR-003 | Implemented | Game.PlanGo / Fixture.cs | DoorSharedByBothExitsRemainsOpenAndDoesNotConsumeKey |
| AGB-FR-004 | Implemented | Game.PlanGo | MovementAndItemTransfersAreCaseInsensitive |
| AGB-FR-005 | Implemented | Game.Describe | DarkRoomConcealsContentsAndAllowsRetreat; AnActiveLampDoesNotIlluminateAnAdjacentRoom |
| AGB-FR-006 | Implemented | Game.Execute / Grue.cs | WellFormedUnsafeAttemptMeetsGrueBeforeWorldLookup; DroppedSwitchedOffLampIsNotASafeException; ARealExitThatIsNotTheEntryRouteDoesNotProtectYou |
| AGB-FR-007 | Implemented | Lamp.PlanUse / Game.InDarkness | LampCanBeRelitAndStillIlluminatesWhenDropped; ReactivatingCarriedLampDoesNotAutomaticallyLook |
| AGB-FR-008 | Implemented | Room.Items / Dungeon.cs | MovementAndItemTransfersAreCaseInsensitive |
| AGB-FR-009 | Implemented | Game.PlanTake / Player.Take | MovementAndItemTransfersAreCaseInsensitive |
| AGB-FR-010 | Implemented | Player.Inventory / Game.ShowInventory | MovementAndItemTransfersAreCaseInsensitive |
| AGB-FR-011 | Implemented | Game.PlanDrop / Player.Drop | MovementAndItemTransfersAreCaseInsensitive |
| AGB-FR-012 | Implemented | Game.PlanUse / Item.cs | PotionHealsAndWeaponTargetsOnlyLocalNamedGoblin |
| AGB-FR-013 | Implemented | Lamp / Potion / Weapon | PotionHealsAndWeaponTargetsOnlyLocalNamedGoblin; OrdinaryRejectionsDoNotConsumeEquipmentOrAlterTheWorld |
| AGB-FR-014 | Implemented | Door / TreasureChest | Door and chest tests; UnlockedClosedDoorOpensWithoutAnyKey |
| AGB-FR-015 | Implemented | OpenableFixture / Key | Door and chest tests |
| AGB-FR-016 | Implemented | IOpenable / OpenableFixture | Door and chest tests |
| AGB-FR-017 | Implemented | Lever / IInteractable | LeverCreatesTwoExitsOnlyOnceAndMapShowsNewPassage |
| AGB-FR-018 | Implemented | Room.Creatures / Dungeon.cs | GoblinBlocksOnlyGuardedExitAndCanDefeatWoundedPlayer |
| AGB-FR-019 | Implemented | Grue / Goblin | Darkness and goblin tests |
| AGB-FR-020 | Implemented | Game.HandleGoblin / Weapon | Goblin and weapon tests; DefeatedGoblinStaysGoneWhenPlayerRevisits |
| AGB-FR-021 | Implemented | TreasureChest / Dungeon.cs | ChestKeepsTheDesignatedTreasureUntilExactKeyOpensIt |
| AGB-FR-022 | Implemented | TreasureChest.OnOpened | ChestKeepsTheDesignatedTreasureUntilExactKeyOpensIt |
| AGB-FR-023 | Implemented | Game.Won / Player.Carries | ChestKeepsTheDesignatedTreasureUntilExactKeyOpensIt |
| AGB-FR-024 | Implemented | Game.Execute / Game.HandleGoblin | Grue and goblin defeat tests |
| AGB-FR-025 | Implemented | Game.Quit / Program.Main | MalformedCommandsAndQuitAreSafeInDarkness; demo |
| AGB-RULE-001 | Implemented | Room / Player / TreasureChest | Inventory, state independence and chest tests |
| AGB-RULE-002 | Implemented | Player.Take / Player.Drop | MovementAndItemTransfersAreCaseInsensitive |
| AGB-RULE-003 | Implemented | Room / OpenableFixture / Lever / Goblin | Door, lever, weapon and inventory tests |
| AGB-RULE-004 | Implemented | ICommand / IOpenable / IInteractable | Unavailable commands and lever tests |
| AGB-RULE-005 | Implemented | Item subclasses / Fixture subclasses | Lamp, potion, weapon and chest tests |
| AGB-NFR-001 | Implemented | Program.Main | Console demo |
| AGB-NFR-002 | Implemented | Commands / Game | Command and error assertions |
| AGB-NFR-003 | Implemented | Commands / ActionPlan | Invalid movement and unavailable-command tests |
| AGB-NFR-004 | Implemented | Dungeon / docs/demo.md | Repeatable victory and quit paths |
| AGB-NFR-005 | Implemented | AdventureGame.slnx / README.MD | Restore, build, test, run |
| AGB-NFR-006 | Implemented | Grue.Encounter / ICommand.InterruptedAttempt | WellFormedUnsafeAttemptMeetsGrueBeforeWorldLookup; console rehearsal |
