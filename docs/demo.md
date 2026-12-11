# Recording checklist

## Demo: 5–7 minutes

Show clone, restore, build, test, and run using the README. Start a new game at
the Entrance and enter these commands; each line is one command. Pause briefly
where the result changes so it is readable in the video.

```text
GO WEST
GO EAST
GO NORTH
GO SOUTH
GO WEST
TAKE LAMP
USE LAMP
GO EAST
GO NORTH
LOOK
USE LAMP
USE LAMP
GO SOUTH
GO WEST
TAKE COIN
INVENTORY
DROP COIN
GO EAST
GO EAST
GO NORTH
OPEN IRON DOOR
TAKE IRON KEY
OPEN IRON DOOR
TAKE POTION
TAKE WEAPON
GO NORTH
GO EAST
USE POTION
USE WEAPON
GO EAST
GO NORTH
INTERACT LEVER
GO NORTH
OPEN CHEST
GO EAST
TAKE TREASURE KEY
GO WEST
OPEN CHEST
TAKE TREASURE
```

What to point out:

- GO WEST is invalid; the first unlit Archive visit ends safely with GO SOUTH.
- After picking up the lamp, LOOK shows the Archive. Use the lamp twice to
  demonstrate turning it off and restoring light before another command.
- TAKE COIN, INVENTORY, and DROP COIN transfer just one object.
- The Iron Door blocks movement before it opens. The first east attempt in
  the Guardroom wounds the player. The potion heals; the weapon clears the exit.
- At the Junction, north is unavailable before INTERACT LEVER. At the Vault,
  trying OPEN CHEST with only the Iron Key fails. The Treasure Key in the Annex
  opens it. TAKE TREASURE ends the game with victory.
- For the optional MAP bonus, type MAP in a lit room. At the Junction compare
  it before and after pulling the lever to show the newly available exit.
- Start a second run and type QUIT to show the voluntary ending.

## Code walkthrough: 10–15 minutes, live with face visible

Use these as prompts, not a script. Explain in your own words:

1. Point out properties with private setters in Player and the state hidden in
   OpenableFixture; room connections and a shared Door reference.
2. Compare the abstract Item class and Lamp/Potion/Weapon subclasses. Show
   how USE resolves one Item and dispatches to its behavior. Show IOpenable
   for the Door and TreasureChest and IInteractable for the Lever.
3. Trace **USE LAMP**: Program.Main -> Game.Execute -> Commands.Plan ->
   Game.PlanUse -> Lamp.PlanUse -> check for darkness -> run the action ->
   return the text to Program.Main.
4. Trace **OPEN CHEST**: Program.Main -> Game.Execute -> Commands.Plan ->
   Game.PlanOpen -> OpenableFixture's IOpenable implementation ->
   matching key check -> TreasureChest.OnOpened -> show the result. Show why
   opening the chest and taking the treasure are two separate operations.

Record both with readable text and clear sound. Make the links public or
unlisted, correct CC tracks, and check the two video links and public GitHub
link while signed out before submitting.
