namespace AdventureGame;

public static class Dungeon
{
    public static Room Create()
    {
        var entrance = new Room("Entrance", "Daylight spills through the doorway.");
        var gallery = new Room("Gallery", "Faded banners hang along the stone walls.");
        var archive = new Room("Archive", "Dusty chronicles cover the shelves.", isDark: true);
        var workshop = new Room("Workshop", "An old workbench stands in the middle.");
        entrance.Add(new Collectible("Coin"));
        entrance.Add(new Lamp());
        Link(entrance, Direction.East, gallery);
        Link(gallery, Direction.North, archive);
        Link(gallery, Direction.East, workshop);
        return entrance;
    }

    private static void Link(Room first, Direction direction, Room second)
    {
        first.Connect(direction, second);
        second.Connect(direction.Opposite(), first);
    }
}
