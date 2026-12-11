namespace AdventureGame;

public static class Dungeon
{
    public static Room Create()
    {
        var entrance = new Room("Entrance", "Daylight spills through the doorway.");
        var gallery = new Room("Gallery", "Faded banners hang along the stone walls.");
        var archive = new Room("Archive", "Dusty chronicles cover the shelves.", isDark: true);
        var workshop = new Room("Workshop", "An old workbench stands in the middle.");
        var guardroom = new Room("Guardroom", "A stone arch leads deeper underground.");
        var ironDoor = new Door("Iron Door", "iron");
        workshop.Add(new Key("Iron Key", "iron"));
        Link(workshop, Direction.North, guardroom, ironDoor);
        entrance.Add(new Collectible("Coin"));
        entrance.Add(new Lamp());
        Link(entrance, Direction.East, gallery);
        Link(gallery, Direction.North, archive);
        Link(gallery, Direction.East, workshop);
        return entrance;
    }

    internal static void Link(Room first, Direction direction, Room second, Door? door = null)
    {
        first.Connect(direction, second, door);
        second.Connect(direction.Opposite(), first, door);
    }
}
