namespace AdventureGame;

public abstract class Fixture(string name)
{
    public string Name { get; } = name;
}

internal interface IOpenable
{
    ActionPlan PlanOpen(Game game);
}

public abstract class OpenableFixture(string name, string? lockId) : Fixture(name), IOpenable
{
    public bool IsLocked { get; private set; } = lockId is not null;
    public bool IsOpen { get; private set; }

    ActionPlan IOpenable.PlanOpen(Game game)
    {
        if (IsOpen)
            return new($"{Name} is already open.");
        if (IsLocked && !game.Player.Inventory.OfType<Key>().Any(key => key.LockId == lockId))
            return new($"{Name} is locked. You need the matching key.");
        return ActionPlan.Ready(() =>
        {
            IsLocked = false;
            IsOpen = true;
            return OnOpened(game);
        });
    }

    protected virtual string OnOpened(Game game) => $"{Name} is open.";
}

public sealed class Door(string name, string? lockId = null) : OpenableFixture(name, lockId);
public sealed record Exit(Room Destination, Door? Door);

internal interface IInteractable
{
    ActionPlan PlanInteraction();
}

public sealed class Lever(string name, Action enablePassage) : Fixture(name), IInteractable
{
    public bool IsPulled { get; private set; }

    ActionPlan IInteractable.PlanInteraction()
    {
        if (IsPulled)
            return new("The lever has already been pulled.");
        return ActionPlan.Ready(() =>
        {
            enablePassage();
            IsPulled = true;
            return "You pull the lever. A passage opens to the north.";
        });
    }
}

public sealed class TreasureChest(string lockId) : OpenableFixture("Chest", lockId)
{
    protected override string OnOpened(Game game)
    {
        game.Player.CurrentRoom.Add(new Treasure());
        return "The chest is open. You can now TAKE TREASURE.";
    }
}
