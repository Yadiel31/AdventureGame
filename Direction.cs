namespace AdventureGame;

public enum Direction { North, South, East, West }

public static class Directions
{
    public static Direction Opposite(this Direction direction) => direction switch
    {
        Direction.North => Direction.South,
        Direction.South => Direction.North,
        Direction.East => Direction.West,
        Direction.West => Direction.East,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public static bool TryParse(string text, out Direction direction)
    {
        foreach (Direction candidate in Enum.GetValues<Direction>())
        {
            if (string.Equals(text, candidate.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                direction = candidate;
                return true;
            }
        }
        direction = default;
        return false;
    }
}
