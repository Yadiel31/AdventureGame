namespace AdventureGame;

public sealed class Game(Room entrance)
{
    public Player Player { get; } = new(entrance);
    public bool IsOver { get; private set; }
    private Room Room => Player.CurrentRoom;
    private readonly Grue grue = new();
    private bool InDarkness => Room.IsDark;

    public string Execute(string input)
    {
        if (IsOver)
            return "The game has ended.";
        string[] parts = input.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return "Enter a command.";
        string target = parts.Length == 2 ? parts[1].Trim() : "";
        ActionPlan plan = parts[0].ToUpperInvariant() switch
        {
            "LOOK" when target.Length == 0 => ActionPlan.Ready(Describe),
            "GO" => PlanGo(target),
            "TAKE" => PlanTake(target),
            "DROP" => PlanDrop(target),
            "INVENTORY" when target.Length == 0 => ActionPlan.Ready(ShowInventory),
            "QUIT" when target.Length == 0 => ActionPlan.Ready(Quit, safeInDark: true),
            _ => new("Invalid command.")
        };
        if (plan.Apply is null)
            return plan.Feedback;
        if (InDarkness && !plan.SafeInDark)
        {
            IsOver = true;
            return grue.Encounter();
        }
        return plan.Apply();
    }

    public string Describe()
    {
        if (InDarkness)
            return "It is too dark to see. You can go back the way you came.";
        string exits = string.Join(", ", Room.Exits.Keys);
        return $"{Room.Name}: {Room.Description}\nExits: {exits}\nItems: {Names(Room.Items)}";
    }

    internal ActionPlan PlanGo(string target)
    {
        if (!Directions.TryParse(target, out Direction direction))
            return new("Choose NORTH, SOUTH, EAST or WEST.");
        if (!Room.Exits.TryGetValue(direction, out Room? destination))
            return new("There is no exit in that direction.");
        return ActionPlan.Ready(() =>
        {
            Player.MoveTo(destination, direction);
            return Describe();
        }, safeInDark: direction == Player.ReturnDirection);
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

    internal string ShowInventory() => $"Inventory: {Names(Player.Inventory)}";
    internal string Quit()
    {
        IsOver = true;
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
