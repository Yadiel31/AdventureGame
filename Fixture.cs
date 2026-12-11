namespace AdventureGame;

public abstract class Fixture(string name)
{
    public string Name { get; } = name;
}

internal interface IOpenable
{
    ActionPlan PlanOpen(Game game);
}

public abstract class OpenableFixture(string name, Key? requiredKey) : Fixture(name), IOpenable
{
    public bool IsLocked { get; private set; } = requiredKey is not null;
    public bool IsOpen { get; private set; }

    ActionPlan IOpenable.PlanOpen(Game game)
    {
        if (IsOpen)
            return new($"{Name} is already open.");
        if (IsLocked && (requiredKey is null || !game.Player.Carries(requiredKey)))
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

public sealed class Door(string name, Key? requiredKey = null) : OpenableFixture(name, requiredKey);
public sealed record Exit(Room Destination, Door? Door);

internal interface IInteractable
{
    string Status { get; }
    ActionPlan PlanInteraction();
}

public sealed class Lever(string name, Action enablePassage) : Fixture(name), IInteractable
{
    public bool IsPulled { get; private set; }
    public string Status => IsPulled ? "activated" : "inactive";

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

public sealed class TreasureChest(Key requiredKey, Treasure treasure)
    : OpenableFixture("Treasure Chest", requiredKey)
{
    public Treasure? ContainedTreasure { get; private set; } = treasure;

    protected override string OnOpened(Game game)
    {
        if (ContainedTreasure is Treasure released)
        {
            game.Player.CurrentRoom.Add(released);
            ContainedTreasure = null;
        }
        return "The Treasure Chest is open. You can now TAKE TREASURE.";
    }
}
