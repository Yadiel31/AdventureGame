namespace AdventureGame;

public abstract class Item(string name)
{
    public string Name { get; } = name;
    internal virtual ActionPlan PlanUse(Game game, string? target) => new($"{Name} cannot be used this way.");
}

public sealed class Collectible(string name) : Item(name);

public sealed class Lamp(string name = "Lamp") : Item(name)
{
    public bool IsOn { get; private set; }

    internal override ActionPlan PlanUse(Game game, string? target)
    {
        if (target is not null)
            return new("Use LAMP without a target.");
        return ActionPlan.Ready(() =>
        {
            IsOn = !IsOn;
            if (IsOn)
                return "The lamp is on.";
            return game.InDarkness ? "The lamp is off. The room falls dark." : "The lamp is off.";
        });
    }
}

public sealed class Key(string name) : Item(name);

public sealed class Potion() : Item("Potion")
{
    internal override ActionPlan PlanUse(Game game, string? target)
    {
        if (target is not null)
            return new("Use POTION without a target.");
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
    internal override ActionPlan PlanUse(Game game, string? target)
    {
        if (target is null)
            return new("Name a target: USE WEAPON ON <Goblin name>.");
        Goblin? goblin = game.Player.CurrentRoom.Creatures.OfType<Goblin>().FirstOrDefault(g => Game.Matches(g.Name, target));
        if (goblin is null)
            return new("There is no active Goblin here.");
        return ActionPlan.Ready(() =>
        {
            game.Player.CurrentRoom.Remove(goblin);
            return "You defeat the Goblin. Its exit is clear.";
        });
    }
}

public sealed class Treasure() : Item("Treasure");
