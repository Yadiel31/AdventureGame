namespace AdventureGame;

public abstract class Creature(string name)
{
    public string Name { get; } = name;
    public bool IsActive { get; protected set; } = true;
}

internal sealed class Grue() : Creature("Grue")
{
    public string Encounter() => "A Grue found you in the darkness. You lose.";
}

public sealed class Goblin(Direction guardedExit) : Creature("Goblin")
{
    public Direction GuardedExit { get; } = guardedExit;
    public void Defeat() => IsActive = false;
}
