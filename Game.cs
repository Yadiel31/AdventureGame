namespace AdventureGame;

public sealed class Game(Room entrance)
{
    public Player Player { get; } = new(entrance);
    public bool IsOver { get; private set; }
    private Room Room => Player.CurrentRoom;

    public string Execute(string input)
    {
        if (IsOver)
            return "The game has ended.";
        string[] parts = input.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return "Enter a command.";
        string target = parts.Length == 2 ? parts[1].Trim() : "";
        return parts[0].ToUpperInvariant() switch
        {
            "LOOK" when target.Length == 0 => Describe(),
            "GO" => Go(target),
            "TAKE" => Take(target),
            "DROP" => Drop(target),
            "INVENTORY" when target.Length == 0 => ShowInventory(),
            "QUIT" when target.Length == 0 => Quit(),
            _ => "Invalid command."
        };
    }

    public string Describe()
    {
        string exits = string.Join(", ", Room.Exits.Keys);
        return $"{Room.Name}: {Room.Description}\nExits: {exits}\nItems: {Names(Room.Items)}";
    }

    private string Go(string target)
    {
        if (!Directions.TryParse(target, out Direction direction))
            return "Choose NORTH, SOUTH, EAST or WEST.";
        if (!Room.Exits.TryGetValue(direction, out Room? destination))
            return "There is no exit in that direction.";
        Player.MoveTo(destination, direction);
        return Describe();
    }

    private static string Names(IEnumerable<Item> items)
    {
        var names = items.Select(item => item.Name).ToArray();
        return names.Length == 0 ? "(none)" : string.Join(", ", names);
    }

    internal static bool Matches(string name, string input) =>
        string.Equals(name, input, StringComparison.OrdinalIgnoreCase);

    private string Take(string target)
    {
        Item? item = Room.Items.FirstOrDefault(i => Matches(i.Name, target));
        if (item is null)
            return "That item is not here.";
        Player.Take(item);
        return $"Taken: {item.Name}.";
    }

    private string Drop(string target)
    {
        Item? item = Player.Inventory.FirstOrDefault(i => Matches(i.Name, target));
        if (item is null)
            return "You are not carrying that item.";
        Player.Drop(item);
        return $"Dropped: {item.Name}.";
    }

    private string ShowInventory() => $"Inventory: {Names(Player.Inventory)}";

    private string Quit()
    {
        IsOver = true;
        return "You quit the game.";
    }
}
