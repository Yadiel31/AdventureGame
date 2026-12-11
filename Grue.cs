namespace AdventureGame;

public abstract class Creature(string name)
{
    public string Name { get; } = name;
}

internal sealed class Grue() : Creature("Grue")
{
    public string Encounter(string interruptedAttempt) =>
        $"{interruptedAttempt}\nA Grue devours you. You have been defeated.";
}

public sealed class Goblin(Direction guardedExit) : Creature("Goblin")
{
    public Direction GuardedExit { get; } = guardedExit;
}
