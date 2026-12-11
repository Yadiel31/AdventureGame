# Adventure Game recording checklist

## Gameplay demo: 5–7 minutes

First show clone, restore, build, test, and run using the README. This guide
covers the six GDD v1.7.0 demonstration groups. Record separate takes for
different endings. Trim setup and repeated travel for the final demo, but keep
each relevant command and its result readable.

### Main run: victory, interactions and persistence

Start at Entrance. Each line is one command. Keep or insert breaks at the
checkpoints below.

```text
GO WEST
GO UP
LOOK
GO EAST
GO EAST
OPEN IRON DOOR
GO NORTH
GO SOUTH
TAKE LAMP
GO NORTH
FLY NORTH
LOOK EXTRA
USE LAMP
LOOK
OPEN WOODEN DOOR
GO EAST
GO WEST
USE LAMP
USE LAMP
LOOK
DROP LAMP
LOOK
USE LAMP
TAKE LAMP
TAKE IRON KEY
GO SOUTH
tAkE oLd CoIn
INVENTORY
DROP OLD COIN
LOOK
GO WEST
GO EAST
TAKE OLD COIN
OPEN IRON DOOR
INVENTORY
GO EAST
GO WEST
OPEN IRON DOOR
GO EAST
TAKE LEVER
OPEN LEVER
USE POTION
TAKE WEAPON
GO NORTH
INTERACT LEVER
INTERACT LEVER
GO NORTH
GO SOUTH
GO NORTH
TAKE POTION
USE POTION
INVENTORY
USE WEAPON
USE WEAPON ON GHOST
USE LAMP ON GOBLIN
USE POTION ON GOBLIN
USE WEAPON ON
USE WEAPON ON GOBLIN ON GHOST
GO EAST
USE POTION
INVENTORY
USE WEAPON ON GOBLIN
LOOK
GO EAST
GO WEST
LOOK
GO EAST
TAKE TREASURE
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
INVENTORY
TAKE TREASURE
```

What should be visible:

1. **Entrance and Archive (9.1–9.2):** invalid moves do not move the player.
   The Iron Door initially blocks movement and rejects OPEN without its key.
   Enter Archive once without light and return south. Enter again carrying the
   switched-off lamp. Show that FLY and LOOK EXTRA are rejected, USE LAMP
   switches it on without displaying the room, and LOOK reveals contents.
2. **Wooden Door and lamp (9.1–9.2):** the unlocked Wooden Door needs no key.
   Walk east to Side Alcove and back. Turn the lamp off and on in Archive,
   then drop it while on. Show LOOK still works, USE fails while it is on the
   ground, and TAKE recovers the lamp with its light still on.
3. **Inventory and door persistence (9.1, 9.4–9.5):** display the Iron Key and
   Old Coin. Drop the coin, leave, return and retake it. Use the Iron Key on
   the Iron Door by opening the door, not by typing USE IRON KEY. Show the
   key stays in the inventory and the door stays open when you return.
4. **Lever and Goblin (9.1, 9.4–9.5):** north is unavailable before using the
   lever. Repeat INTERACT and revisit the passage after it opens. Try the
   ordinary command failures shown in the route while in a lit room.
   The Healthy player keeps the potion; after the Goblin wounds you, using it
   heals you and consumes the potion. Use the weapon ON GOBLIN, show the
   Goblin disappears, then cross the exit and come back to confirm it stays gone.
5. **Chest (9.1, 9.4):** attempt TAKE TREASURE before opening the chest. The
   Iron Key is incompatible with it. Open it with the Chest Key, show the
   released Treasure and the retained Key, then take Treasure to win.
6. **Optional MAP bonus:** in Storage, type MAP before and after pulling the
   lever. Explain that the new connection appears without giving away the
   name of an unexplored room.

### Separate takes: defeat, lighting edge cases and QUIT

Restart the game before each row. Semicolons separate commands; don't type
them into the game. For the dark TAKE BRASS TOKEN run, show that you never get
the normal “Taken” feedback. In the alternate-exit run the Wooden Door was
already open; EAST still isn't the entry route.

| Take | Commands |
|---|---|
| Lamp in another room | GO EAST; TAKE LAMP; USE LAMP; DROP LAMP; GO NORTH; GO SOUTH; QUIT |
| Unavailable action in the dark | GO EAST; GO NORTH; DROP MICROPHONE |
| Otherwise valid action in the dark | GO EAST; GO NORTH; TAKE BRASS TOKEN |
| Open exit other than entry route | GO EAST; TAKE LAMP; USE LAMP; GO NORTH; OPEN WOODEN DOOR; USE LAMP; GO EAST |
| TAKE a dropped, switched-off lamp | GO EAST; TAKE LAMP; USE LAMP; GO NORTH; OPEN WOODEN DOOR; GO EAST; TAKE SPARE LAMP; GO WEST; DROP SPARE LAMP; USE LAMP; TAKE SPARE LAMP |
| USE a dropped, switched-off lamp | GO EAST; TAKE LAMP; USE LAMP; GO NORTH; OPEN WOODEN DOOR; GO EAST; TAKE SPARE LAMP; GO WEST; DROP SPARE LAMP; USE LAMP; USE SPARE LAMP |
| Goblin defeats you | GO EAST; TAKE LAMP; USE LAMP; GO NORTH; TAKE IRON KEY; GO SOUTH; OPEN IRON DOOR; GO EAST; INTERACT LEVER; GO NORTH; GO EAST; GO EAST |
| QUIT in a lit room | QUIT |
| QUIT in unlit darkness | GO EAST; GO NORTH; QUIT |

## Code walkthrough: 10-15 minutes, live with face visible

Use this outline rather than reading a script:

- Encapsulation: the player's Health, a door's open/locked state, and the
  lamp's IsOn change through the operations that own those rules.
- Inheritance and polymorphism: an Item can be a Lamp, Potion, Weapon, Key,
  or Treasure. ICommand validates and plans different verbs. IOpenable
  handles both Door and TreasureChest; IInteractable handles the Lever.
- Follow USE WEAPON ON GOBLIN from Program.Main to Game.Execute, Commands.Find,
  UseCommand, Game.PlanUse, and Weapon.PlanUse. Show why the target is local
  and how removing it allows the next GO EAST.
- Follow OPEN TREASURE CHEST from Program.Main to Game.Execute, OpenCommand,
  Game.PlanOpen, the IOpenable operation, and TreasureChest.OnOpened. Show the
  matching key check and the one reference moving from chest to room. Then
  show that taking the designated Treasure is what wins.

Upload both videos as public or unlisted. Check readable picture and clear
sound, correct the closed captions, and test the three links while signed out.
