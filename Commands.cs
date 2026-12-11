namespace AdventureGame;

internal interface ICommand
{
    ActionPlan Plan(Game game, string target);
}

internal sealed class Command(Func<Game, string, ActionPlan> plan) : ICommand
{
    public ActionPlan Plan(Game game, string target) => plan(game, target);
}

internal static class Commands
{
    private static ICommand NoTarget(Func<Game, string> action, bool safeInDark = false) =>
        new Command((game, target) => target.Length == 0
            ? ActionPlan.Ready(() => action(game), safeInDark)
            : new("This command does not take a target."));

    private static ICommand WithTarget(string usage, Func<Game, string, ActionPlan> action) =>
        new Command((game, target) => target.Length == 0 ? new($"Usage: {usage}") : action(game, target));

    private static readonly Dictionary<string, ICommand> Available = new(StringComparer.OrdinalIgnoreCase)
    {
        ["MAP"] = NoTarget(g => g.ShowMap()),
        ["LOOK"] = NoTarget(g => g.Describe()),
        ["GO"] = WithTarget("GO <direction>", (g, t) => g.PlanGo(t)),
        ["TAKE"] = WithTarget("TAKE <item>", (g, t) => g.PlanTake(t)),
        ["USE"] = WithTarget("USE <item>", (g, t) => g.PlanUse(t)),
        ["OPEN"] = WithTarget("OPEN <object>", (g, t) => g.PlanOpen(t)),
        ["INTERACT"] = WithTarget("INTERACT <object>", (g, t) => g.PlanInteraction(t)),
        ["DROP"] = WithTarget("DROP <item>", (g, t) => g.PlanDrop(t)),
        ["INVENTORY"] = NoTarget(g => g.ShowInventory()),
        ["QUIT"] = NoTarget(g => g.Quit(), safeInDark: true)
    };

    public static ActionPlan Plan(Game game, string input)
    {
        string[] parts = input.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return new("Enter a command.");
        string target = parts.Length == 2 ? parts[1].Trim() : "";
        return Available.TryGetValue(parts[0], out ICommand? command)
            ? command.Plan(game, target)
            : new("Invalid command.");
    }
}
