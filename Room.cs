namespace AdventureGame;

public class Room
{
    public string Name { get; }
    public string Description { get; set; }
    public bool IsDark { get; }
    private readonly Dictionary<Direction, Room> exits = new();

    private readonly List<Item> items = new();

    public IReadOnlyList<Item> Items => items.AsReadOnly();
    public void Add(Item item) => items.Add(item);
    public void Remove(Item item) => items.Remove(item);

    public Room(string name, string description, bool isDark = false)
    {
        Name = name;
        Description = description;
        IsDark = isDark;
    }

    public IReadOnlyDictionary<Direction, Room> Exits => exits;
    public void Connect(Direction direction, Room destination) => exits.Add(direction, destination);
}
