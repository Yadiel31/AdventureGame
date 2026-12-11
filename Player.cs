namespace AdventureGame;

public sealed class Player(Room startingRoom)
{
    private readonly HashSet<Room> visited = [startingRoom];
    internal bool HasVisited(Room room) => visited.Contains(room);
    public Room CurrentRoom { get; private set; } = startingRoom;
    public Direction? ReturnDirection { get; private set; }

    public PlayerHealth Health { get; private set; } = PlayerHealth.Healthy;
    public bool IsWounded => Health == PlayerHealth.Wounded;
    public bool IsDefeated => Health == PlayerHealth.Defeated;
    internal void Wound() => Health = PlayerHealth.Wounded;
    internal void Heal() => Health = PlayerHealth.Healthy;
    internal void Defeat() => Health = PlayerHealth.Defeated;

    private readonly List<Item> inventory = new();

    public IReadOnlyList<Item> Inventory => inventory.AsReadOnly();
    public bool Carries(Item item) => inventory.Any(held => ReferenceEquals(held, item));

    public void Take(Item item)
    {
        if (CurrentRoom.Remove(item))
            inventory.Add(item);
    }

    internal void Consume(Item item) => inventory.Remove(item);

    public void Drop(Item item)
    {
        if (inventory.Remove(item))
            CurrentRoom.Add(item);
    }

    public void MoveTo(Room room, Direction direction)
    {
        visited.Add(room);
        CurrentRoom = room;
        ReturnDirection = direction.Opposite();
    }
}

public enum PlayerHealth { Healthy, Wounded, Defeated }
