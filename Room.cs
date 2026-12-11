namespace AdventureGame;

public class Room
{
    public string Name { get; }
    public string Description { get; set; }
    public bool IsDark { get; }
    private readonly Dictionary<Direction, Exit> exits = new();

    private readonly List<Item> items = new();

    public IReadOnlyList<Item> Items => items.AsReadOnly();
    public void Add(Item item) => items.Add(item);
    public bool Remove(Item item) => items.Remove(item);

    public Room(string name, string description, bool isDark = false)
    {
        Name = name;
        Description = description;
        IsDark = isDark;
    }

    public IReadOnlyDictionary<Direction, Exit> Exits => exits;
    private readonly List<Creature> creatures = new();
    public IReadOnlyList<Creature> Creatures => creatures.AsReadOnly();
    public void Add(Creature creature) => creatures.Add(creature);
    internal void Remove(Creature creature) => creatures.Remove(creature);

    private readonly List<Fixture> fixtures = new();
    public IReadOnlyList<Fixture> Fixtures => fixtures.AsReadOnly();
    public void Add(Fixture fixture) => fixtures.Add(fixture);

    public void Connect(Direction direction, Room destination, Door? door = null)
    {
        exits.Add(direction, new Exit(destination, door));
        if (door is not null)
            Add(door);
    }
}
