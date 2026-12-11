namespace AdventureGame;

public sealed class Player(Room startingRoom)
{
    public Room CurrentRoom { get; private set; } = startingRoom;
    public Direction? ReturnDirection { get; private set; }

    public void MoveTo(Room room, Direction direction)
    {
        CurrentRoom = room;
        ReturnDirection = direction.Opposite();
    }
}
