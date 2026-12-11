# Recording checklist

## Demo: 5–7 minutes

Show clone, restore, build, test, and run using the README. Start a new game at
the Entrance. Enter one command per line and pause at the visible state changes.

```text
GO WEST
GO EAST
GO NORTH
GO SOUTH
TAKE LAMP
USE LAMP
GO NORTH
LOOK
USE LAMP
USE LAMP
DROP LAMP
LOOK
TAKE LAMP
TAKE IRON KEY
GO SOUTH
TAKE OLD COIN
INVENTORY
DROP OLD COIN
GO EAST
OPEN IRON DOOR
GO EAST
TAKE WEAPON
GO NORTH
INTERACT LEVER
GO NORTH
GO EAST
TAKE POTION
USE POTION
USE WEAPON ON GOBLIN
GO EAST
OPEN TREASURE CHEST
TAKE CHEST KEY
OPEN TREASURE CHEST
LOOK
TAKE TREASURE
```

1. The invalid GO WEST leaves you in Entrance. The first visit to Archive has no
   light; GO SOUTH is the safe retreat. Get the lamp in Gallery and try again.
2. Turn the lamp off and back on. Drop it while active to show that Archive
   stays lit, then take it again. Take the Iron Key while in Archive.
3. Back in Gallery, show the Old Coin in inventory and drop it. The Iron Door
   blocks movement until you open it with the Iron Key.
4. In Storage, take the weapon and show the missing north passage. Pull the
   lever, then head north. For the MAP bonus, compare MAP here before and after
   pulling the lever.
5. In Workshop, EAST wounds you without moving you. Take and use the potion.
   Use the weapon on the Goblin and go east to Inner Hall.
6. First try opening the Treasure Chest without the Chest Key. Take the key
   from Inner Hall and try again. LOOK shows the open chest and released
   treasure; only TAKE TREASURE wins.
7. Start a separate run and enter QUIT. Use separate runs for the optional
   defeat demonstrations, so they do not cut off the winning route.

## Code walkthrough: 10–15 minutes, live with face visible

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
