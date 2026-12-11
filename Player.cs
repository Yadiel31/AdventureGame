namespace AdventureGame;

public sealed class Player(Room startingRoom)
{
    private readonly HashSet<Room> visited = [startingRoom];
    internal bool HasVisited(Room room) => visited.Contains(room);
    public Room CurrentRoom { get; private set; } = startingRoom;
    public Direction? ReturnDirection { get; private set; }

    public bool IsWounded { get; private set; }
    internal void Wound() => IsWounded = true;
    internal void Heal() => IsWounded = false;

    private readonly List<Item> inventory = new();

    public IReadOnlyList<Item> Inventory => inventory.AsReadOnly();
    public void Take(Item item)
    {
        CurrentRoom.Remove(item);
        inventory.Add(item);
    }

    internal void Consume(Item item) => inventory.Remove(item);

    public void Drop(Item item)
    {
        inventory.Remove(item);
        CurrentRoom.Add(item);
    }

    public void MoveTo(Room room, Direction direction)
    {
        visited.Add(room);
        CurrentRoom = room;
        ReturnDirection = direction.Opposite();
    }
}
