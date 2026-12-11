namespace AdventureGame;

// A rejected action contains feedback. An accepted action can apply its state change.
internal sealed record ActionPlan(string Feedback, Func<string>? Apply = null)
{
    public static ActionPlan Ready(Func<string> apply) => new("", apply);
}
