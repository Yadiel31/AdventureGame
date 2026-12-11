namespace AdventureGame;

internal interface ICommand
{
    string InterruptedAttempt { get; }
    string? Validate(string target);
    ActionPlan Plan(Game game, string target);
    bool IsSafe(Game game, string target) => false;
}

internal abstract class TargetCommand(string usage, string narration) : ICommand
{
    public string InterruptedAttempt { get; } = narration;
    public virtual string? Validate(string target) => target.Length == 0 ? $"Usage: {usage}" : null;
    public abstract ActionPlan Plan(Game game, string target);
    public virtual bool IsSafe(Game game, string target) => false;
}

internal sealed class GoCommand() : TargetCommand("GO <direction>", "You hurry blindly toward an exit.")
{
    public override string? Validate(string target) =>
        target.Length == 0 || target.Contains(' ') ? "Usage: GO <direction>" : null;
    public override bool IsSafe(Game game, string target) =>
        Directions.TryParse(target, out Direction direction) && direction == game.Player.ReturnDirection;
    public override ActionPlan Plan(Game game, string target) => game.PlanGo(target);
}

internal sealed class TakeCommand() : TargetCommand("TAKE <item>", "You reach out for something you cannot see.")
{
    public override ActionPlan Plan(Game game, string target) => game.PlanTake(target);
}

internal sealed class DropCommand() : TargetCommand("DROP <item>", "You fumble in your pack in the darkness.")
{
    public override ActionPlan Plan(Game game, string target) => game.PlanDrop(target);
}

internal sealed class UseCommand() : TargetCommand("USE <item> [ON <target>]", "Something stirs as you reach for your equipment.")
{
    private static (string Item, string? Target, bool Valid) Parse(string value)
    {
        string[] words = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int on = Array.FindIndex(words, word => Game.Matches(word, "ON"));
        if (on < 0)
            return (value, null, words.Length > 0);
        if (on == 0 || on == words.Length - 1 || words.Skip(on + 1).Any(w => Game.Matches(w, "ON")))
            return ("", null, false);
        return (string.Join(" ", words.Take(on)), string.Join(" ", words.Skip(on + 1)), true);
    }

    public override string? Validate(string target) =>
        Parse(target).Valid ? null : "Usage: USE <item> [ON <target>]";
    public override bool IsSafe(Game game, string target)
    {
        var request = Parse(target);
        return request.Target is null && game.Player.Inventory.OfType<Lamp>()
            .Any(lamp => !lamp.IsOn && Game.Matches(lamp.Name, request.Item));
    }
    public override ActionPlan Plan(Game game, string target)
    {
        var request = Parse(target);
        return game.PlanUse(request.Item, request.Target);
    }
}

internal sealed class LookCommand : ICommand
{
    public string InterruptedAttempt => "You strain to see into the darkness.";
    public string? Validate(string target) => target.Length == 0 ? null : "LOOK takes no arguments.";
    public ActionPlan Plan(Game game, string target) => ActionPlan.Ready(game.Describe);
}

internal sealed class InventoryCommand : ICommand
{
    public string InterruptedAttempt => "You rustle through your belongings.";
    public string? Validate(string target) => target.Length == 0 ? null : "INVENTORY takes no arguments.";
    public ActionPlan Plan(Game game, string target) => ActionPlan.Ready(game.ShowInventory);
}

internal sealed class OpenCommand() : TargetCommand("OPEN <object>", "You feel for an unseen latch.")
{
    public override ActionPlan Plan(Game game, string target) => game.PlanOpen(target);
}

internal sealed class InteractCommand() : TargetCommand("INTERACT <object>", "You reach into the shadows.")
{
    public override ActionPlan Plan(Game game, string target) => game.PlanInteraction(target);
}

internal sealed class MapCommand : ICommand
{
    public string InterruptedAttempt => "You try to read the map without light.";
    public string? Validate(string target) => target.Length == 0 ? null : "MAP takes no arguments.";
    public ActionPlan Plan(Game game, string target) => ActionPlan.Ready(game.ShowMap);
}

internal static class Commands
{
    private static readonly Dictionary<string, ICommand> Available = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GO"] = new GoCommand(),
        ["TAKE"] = new TakeCommand(),
        ["DROP"] = new DropCommand(),
        ["USE"] = new UseCommand(),
        ["LOOK"] = new LookCommand(),
        ["INVENTORY"] = new InventoryCommand(),
        ["OPEN"] = new OpenCommand(),
        ["INTERACT"] = new InteractCommand(),
        ["MAP"] = new MapCommand()
    };

    public static ICommand? Find(string verb) => Available.GetValueOrDefault(verb);
}
