namespace AdventureGame;

public static class Dungeon
{
    public static Game CreateGame()
    {
        var entrance = new Room("Entrance", "Daylight spills through the doorway.");
        var gallery = new Room("Gallery", "Faded banners hang along the stone walls.");
        var archive = new Room("Archive", "Dusty chronicles cover the shelves.", isDark: true);
        var alcove = new Room("Side Alcove", "A spare lamp sits on a stone ledge.");
        var storage = new Room("Storage", "Old supply crates stand below a wall lever.");
        var workshop = new Room("Workshop", "A quiet workshop lined with tools and benches.");
        var innerHall = new Room("Inner Hall", "A quiet hall behind the workshop.");
        var ironKey = new Key("Iron Key");
        var chestKey = new Key("Chest Key");
        var treasure = new Treasure();

        gallery.Add(new Collectible("Old Coin"));
        gallery.Add(new Collectible("Copper Ring"));
        gallery.Add(new Lamp());
        archive.Add(new Collectible("Brass Token"));
        archive.Add(ironKey);
        alcove.Add(new Lamp("Spare Lamp"));
        storage.Add(new Weapon());
        storage.Add(new Lever("Lever", () => Link(storage, Direction.North, workshop)));
        workshop.Add(new Potion());
        workshop.Add(new Goblin(Direction.East));
        innerHall.Add(chestKey);
        innerHall.Add(new TreasureChest(chestKey, treasure));

        Link(entrance, Direction.East, gallery);
        Link(gallery, Direction.North, archive);
        Link(archive, Direction.East, alcove, new Door("Wooden Door"));
        Link(gallery, Direction.East, storage, new Door("Iron Door", ironKey));
        Link(workshop, Direction.East, innerHall);
        return new Game(entrance, treasure);
    }

    private static void Link(Room first, Direction direction, Room second, Door? door = null)
    {
        first.Connect(direction, second, door);
        second.Connect(direction.Opposite(), first, door);
    }
}
