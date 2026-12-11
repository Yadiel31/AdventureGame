namespace AdventureGame;

// Decide whether a command can happen before performing any side effects.
internal sealed record ActionPlan(string Feedback, Func<string>? Apply = null, bool SafeInDark = false)
{
    public static ActionPlan Ready(Func<string> apply, bool safeInDark = false) =>
        new("", apply, safeInDark);
}
