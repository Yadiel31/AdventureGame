namespace AdventureGame;

public abstract class Item(string name)
{
    public string Name { get; } = name;
    internal virtual ActionPlan PlanUse(Game game) => new($"{Name} cannot be used this way.");
}

public sealed class Collectible(string name) : Item(name);

public sealed class Lamp(string name = "Lamp") : Item(name)
{
    public bool IsOn { get; private set; }

    internal override ActionPlan PlanUse(Game game) => ActionPlan.Ready(() =>
    {
        IsOn = !IsOn;
        return IsOn ? "The lamp is on." : "The lamp is off.";
    }, safeInDark: !IsOn);
}

public sealed class Key(string name, string lockId) : Item(name)
{
    public string LockId { get; } = lockId;
}

public sealed class Potion() : Item("Potion")
{
    internal override ActionPlan PlanUse(Game game)
    {
        if (!game.Player.IsWounded)
            return new("You are healthy. You do not need the potion.");
        return ActionPlan.Ready(() =>
        {
            game.Player.Heal();
            game.Player.Consume(this);
            return "The potion heals you. You are healthy again.";
        });
    }
}

public sealed class Weapon() : Item("Weapon")
{
    internal override ActionPlan PlanUse(Game game)
    {
        Goblin? goblin = game.Player.CurrentRoom.Creatures.OfType<Goblin>().FirstOrDefault(g => g.IsActive);
        if (goblin is null)
            return new("There is no active Goblin here.");
        return ActionPlan.Ready(() =>
        {
            goblin.Defeat();
            return "You defeat the Goblin. Its exit is clear.";
        });
    }
}

public sealed class Treasure() : Item("Treasure");
