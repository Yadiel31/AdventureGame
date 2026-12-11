# Adventure Game

A C# console dungeon for COMP2400. Explore connected rooms, solve obstacles,
and take the treasure. Commands and item names are not case-sensitive.
Yadiel started the project and its Room model; Jarvis assisted with implementation, tests, and documentation.

## Build and run

Install or use an existing **.NET 10 SDK**. No database, web server, or secrets are required.
From a terminal:

```sh
git clone https://github.com/Yadiel31/AdventureGame.git
cd AdventureGame
dotnet restore AdventureGame.slnx
dotnet build AdventureGame.slnx --no-restore
dotnet test AdventureGame.slnx --no-build
dotnet run --no-build --project AdventureGame.csproj
```

## Commands

- GO NORTH, GO SOUTH, GO EAST, GO WEST
- LOOK, INVENTORY, MAP, QUIT
- TAKE <item>, DROP <item>, USE <item>
- OPEN <object>, INTERACT <object>

In darkness you can go back the way you came, switch on a carried lamp,
or quit. An invalid command leaves the game unchanged. MAP shows names of
visited rooms and question marks for unknown destinations.

See [the recording checklist](docs/demo.md) for a repeatable walk-through and
[the traceability matrix](RTM.MD) for where the rules are implemented and tested.
