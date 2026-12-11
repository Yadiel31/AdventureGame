namespace AdventureGame;

public sealed class Game(Room entrance, Treasure goal)
{
    public Player Player { get; } = new(entrance);
    private bool quit;
    public bool IsOver => quit || Player.IsDefeated || Won;
    public bool Won => Player.Carries(goal);
    private Room Room => Player.CurrentRoom;
    private readonly Grue grue = new();
    internal bool InDarkness => Room.IsDark && !Player.Inventory.Concat(Room.Items).OfType<Lamp>().Any(l => l.IsOn);

    public string Execute(string input)
    {
        if (IsOver)
            return "The game has ended.";
        string[] words = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
            return "Enter a command.";
        string target = string.Join(" ", words.Skip(1));
        if (Matches(words[0], "QUIT"))
            return target.Length == 0 ? Quit() : "QUIT takes no arguments.";

        ICommand? command = Commands.Find(words[0]);
        if (command is null)
            return "Invalid command.";
        string? syntaxError = command.Validate(target);
        if (syntaxError is not null)
            return syntaxError;
        if (InDarkness && !command.IsSafe(this, target))
        {
            Player.Defeat();
            return grue.Encounter(command.InterruptedAttempt);
        }

        ActionPlan plan = command.Plan(this, target);
        string result = plan.Apply is null ? plan.Feedback : plan.Apply();
        return Won ? result + "\nYou recovered the Treasure. Victory!" : result;
    }

    public string Describe()
    {
        if (InDarkness)
            return "It is too dark to see. You can go back the way you came.";
        string exits = string.Join(", ", Room.Exits.Select(exit =>
            exit.Value.Door is { } door ? $"{exit.Key} ({door.Name}: {(door.IsOpen ? "open" : "closed")})" : exit.Key.ToString()));
        string fixtures = Room.Fixtures.Count == 0 ? "(none)" : string.Join(", ", Room.Fixtures.Select(fixture => fixture switch
        {
            OpenableFixture openable => $"{fixture.Name} ({(openable.IsOpen ? "open" : openable.IsLocked ? "locked" : "closed")})",
            IInteractable mechanism => $"{fixture.Name} ({mechanism.Status})",
            _ => fixture.Name
        }));
        string creatures = string.Join(", ", Room.Creatures.Select(c => c.Name));
        if (creatures.Length == 0)
            creatures = "(none)";
        return $"{Room.Name}: {Room.Description}\nExits: {exits}\nItems: {Names(Room.Items)}\nObjects: {fixtures}\nCreatures: {creatures}";
    }

    internal ActionPlan PlanGo(string target)
    {
        if (!Directions.TryParse(target, out Direction direction))
            return new("Choose NORTH, SOUTH, EAST or WEST.");
        if (!Room.Exits.TryGetValue(direction, out Exit? exit))
            return new("There is no exit in that direction.");
        if (exit.Door is { IsOpen: false } door)
            return new($"{door.Name} is closed.");
        if (Room.Creatures.OfType<Goblin>().Any(goblin => goblin.GuardedExit == direction))
            return ActionPlan.Ready(HandleGoblin);
        return ActionPlan.Ready(() =>
        {
            Player.MoveTo(exit.Destination, direction);
            return Describe();
        });
    }

    internal ActionPlan PlanTake(string target)
    {
        Item? item = Room.Items.FirstOrDefault(i => Matches(i.Name, target));
        if (item is null)
            return new("That item is not here.");
        return ActionPlan.Ready(() =>
        {
            Player.Take(item);
            return $"Taken: {item.Name}.";
        });
    }

    internal ActionPlan PlanDrop(string target)
    {
        Item? item = Player.Inventory.FirstOrDefault(i => Matches(i.Name, target));
        if (item is null)
            return new("You are not carrying that item.");
        return ActionPlan.Ready(() =>
        {
            Player.Drop(item);
            return $"Dropped: {item.Name}.";
        });
    }

    internal ActionPlan PlanUse(string itemName, string? target)
    {
        Item? item = Player.Inventory.FirstOrDefault(i => Matches(i.Name, itemName));
        return item is null ? new("You are not carrying that item.") : item.PlanUse(this, target);
    }

    internal ActionPlan PlanOpen(string target)
    {
        Fixture? fixture = Room.Fixtures.FirstOrDefault(f => Matches(f.Name, target) || (f is TreasureChest && Matches("Chest", target)));
        return fixture is IOpenable openable ? openable.PlanOpen(this) : new("You cannot open that here.");
    }

    internal ActionPlan PlanInteraction(string target)
    {
        Fixture? fixture = Room.Fixtures.FirstOrDefault(f => Matches(f.Name, target));
        return fixture is IInteractable interactable ? interactable.PlanInteraction() : new("You cannot interact with that here.");
    }

    private string HandleGoblin()
    {
        if (Player.IsWounded)
        {
            Player.Defeat();
            return "The Goblin strikes again. You lose.";
        }
        Player.Wound();
        return "The Goblin blocks the exit. You are wounded.";
    }

    internal string ShowMap()
    {
        var seen = new HashSet<Room>();
        var pending = new Queue<Room>();
        var lines = new List<string> { $"Map (visited rooms). You are in {Room.Name}." };
        pending.Enqueue(Room);
        while (pending.TryDequeue(out Room? room))
        {
            if (!seen.Add(room))
                continue;
            var exits = new List<string>();
            foreach ((Direction direction, Exit exit) in room.Exits)
            {
                bool visited = Player.HasVisited(exit.Destination);
                exits.Add($"{direction}: {(visited ? exit.Destination.Name : "?")}");
                if (visited)
                    pending.Enqueue(exit.Destination);
            }
            lines.Add($"{room.Name} -> {string.Join(", ", exits)}");
        }
        return string.Join(Environment.NewLine, lines);
    }

    internal string ShowInventory() => $"Inventory: {Names(Player.Inventory)}";
    internal string Quit()
    {
        quit = true;
        return "You quit the game.";
    }

    internal static bool Matches(string name, string input) =>
        string.Equals(name, input, StringComparison.OrdinalIgnoreCase);

    private static string Names(IEnumerable<Item> items)
    {
        var names = items.Select(item => item.Name).ToArray();
        return names.Length == 0 ? "(none)" : string.Join(", ", names);
    }
}
