using Xunit;

namespace AdventureGame.Tests;

public class GameTests
{
    private static void Play(Game g, params string[] commands)
    {
        foreach (string command in commands)
            g.Execute(command);
    }

    private static Game InDarkArchive()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "GO NORTH");
        return g;
    }

    private static Game InStorage()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY",
            "GO SOUTH", "OPEN IRON DOOR", "GO EAST");
        Assert.Equal("Storage", g.Player.CurrentRoom.Name);
        return g;
    }

    private static Game InWorkshop()
    {
        var g = InStorage();
        Play(g, "TAKE WEAPON", "INTERACT LEVER", "GO NORTH");
        Assert.Equal("Workshop", g.Player.CurrentRoom.Name);
        return g;
    }

    [Fact]
    public void MovementAndItemTransfersAreCaseInsensitive()
    {
        var g = Dungeon.CreateGame();
        Assert.Contains("Choose NORTH", g.Execute("GO UP"));
        Assert.Contains("no exit", g.Execute("go   west"));
        Assert.Contains("Gallery", g.Execute("  gO  eAsT "));
        Item coin = g.Player.CurrentRoom.Items.Single(i => i.Name == "Old Coin");
        Assert.Contains("Taken", g.Execute("take old coin"));
        Assert.True(g.Player.Carries(coin));
        Assert.Contains("Old Coin", g.Execute("INVENTORY"));
        Assert.Contains("not here", g.Execute("TAKE OLD COIN"));
        Assert.Contains("Dropped", g.Execute("drop old coin"));
        Assert.Empty(g.Player.Inventory);
        Assert.Same(coin, g.Player.CurrentRoom.Items.Single(i => i.Name == "Old Coin"));
    }

    [Fact]
    public void DarkRoomConcealsContentsAndAllowsRetreat()
    {
        var g = Dungeon.CreateGame();
        g.Execute("GO EAST");
        string output = g.Execute("GO NORTH");
        Assert.Contains("too dark", output);
        Assert.DoesNotContain("Archive", output);
        Assert.DoesNotContain("Brass Token", output);
        Assert.Contains("Gallery", g.Execute("GO SOUTH"));
        Assert.False(g.IsOver);
    }

    [Theory]
    [InlineData("LOOK")]
    [InlineData("INVENTORY")]
    [InlineData("MAP")]
    [InlineData("GO WEST")]
    [InlineData("GO UP")]
    [InlineData("TAKE EXCALIBUR")]
    [InlineData("DROP MICROPHONE")]
    [InlineData("USE OLD COIN")]
    [InlineData("OPEN NO CHEST HERE")]
    [InlineData("INTERACT LEVER")]
    public void WellFormedUnsafeAttemptMeetsGrueBeforeWorldLookup(string command)
    {
        var g = InDarkArchive();
        Room room = g.Player.CurrentRoom;
        Assert.Contains("A Grue devours you", g.Execute(command));
        Assert.Same(room, g.Player.CurrentRoom);
        Assert.Equal(Direction.South, g.Player.ReturnDirection);
        Assert.Empty(g.Player.Inventory);
        Assert.Contains(room.Items, i => i.Name == "Brass Token");
        Assert.Equal(PlayerHealth.Defeated, g.Player.Health);
        Assert.True(g.IsOver);
    }

    [Fact]
    public void MalformedCommandsAndQuitAreSafeInDarkness()
    {
        var g = InDarkArchive();
        foreach (string command in new[] { "", "GO", "GO EAST WEST", "TAKE", "USE", "USE WEAPON ON", "OPEN", "INTERACT", "LOOK EXTRA", "BANANA", "QUIT EXTRA" })
            Assert.DoesNotContain("Grue", g.Execute(command));
        Assert.False(g.IsOver);
        Assert.Contains("quit", g.Execute("QUIT"));
        Assert.False(g.Player.IsDefeated);
    }

    [Fact]
    public void LampCanBeRelitAndStillIlluminatesWhenDropped()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH");
        Assert.Contains("Archive", g.Execute("LOOK"));
        Assert.Contains("falls dark", g.Execute("USE LAMP"));
        Assert.Contains("on", g.Execute("USE LAMP"));
        Assert.Contains("Dropped", g.Execute("DROP LAMP"));
        Assert.Contains("Brass Token", g.Execute("LOOK"));
        Assert.Contains("not carrying", g.Execute("USE LAMP"));
        Assert.Contains("Taken", g.Execute("TAKE LAMP"));
        Assert.True(Assert.IsType<Lamp>(Assert.Single(g.Player.Inventory)).IsOn);
        Assert.True(g.Player.CurrentRoom.IsDark);
    }

    [Fact]
    public void MalformedOrUnsupportedTargetDoesNotRelightLamp()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "GO NORTH");
        Assert.Contains("Usage", g.Execute("USE LAMP ON"));
        Assert.False(g.IsOver);
        Assert.Contains("Grue", g.Execute("USE LAMP ON GOBLIN"));
    }

    [Fact]
    public void DoorSharedByBothExitsRemainsOpenAndDoesNotConsumeKey()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST");
        Assert.Contains("closed", g.Execute("GO EAST"));
        Assert.Contains("locked", g.Execute("OPEN IRON DOOR"));
        var door = g.Player.CurrentRoom.Exits[Direction.East].Door;
        Play(g, "TAKE LAMP", "USE LAMP", "GO NORTH", "TAKE IRON KEY", "GO SOUTH");
        Assert.Contains("is open", g.Execute("open iron door"));
        Assert.Contains("already open", g.Execute("OPEN IRON DOOR"));
        Play(g, "GO EAST");
        Assert.Same(door, g.Player.CurrentRoom.Exits[Direction.West].Door);
        Assert.Contains("Gallery", g.Execute("GO WEST"));
        Assert.Contains(g.Player.Inventory, i => i is Key { Name: "Iron Key" });
    }

    [Fact]
    public void LeverCreatesTwoExitsOnlyOnceAndMapShowsNewPassage()
    {
        var g = InStorage();
        Assert.Contains("no exit", g.Execute("GO NORTH"));
        Assert.DoesNotContain("North:", g.Execute("MAP").Split(Environment.NewLine).Single(x => x.StartsWith("Storage ->")));
        Assert.Contains("passage", g.Execute("INTERACT LEVER"));
        Assert.Contains("already", g.Execute("INTERACT LEVER"));
        Assert.Contains("North: ?", g.Execute("MAP").Split(Environment.NewLine).Single(x => x.StartsWith("Storage ->")));
        Assert.Contains("Workshop", g.Execute("GO NORTH"));
        Assert.Contains("Storage", g.Execute("GO SOUTH"));
    }

    [Fact]
    public void GoblinBlocksOnlyGuardedExitAndCanDefeatWoundedPlayer()
    {
        var g = InWorkshop();
        Assert.Contains("wounded", g.Execute("GO EAST"));
        Assert.Equal("Workshop", g.Player.CurrentRoom.Name);
        Assert.Equal(Direction.South, g.Player.ReturnDirection);
        Assert.Contains("Storage", g.Execute("GO SOUTH"));
        Assert.Contains("Workshop", g.Execute("GO NORTH"));
        Assert.Contains("You lose", g.Execute("GO EAST"));
        Assert.True(g.Player.IsDefeated);
    }

    [Fact]
    public void PotionHealsAndWeaponTargetsOnlyLocalNamedGoblin()
    {
        var g = InWorkshop();
        Play(g, "TAKE POTION");
        Assert.Contains("do not need", g.Execute("USE POTION"));
        Assert.Contains(g.Player.Inventory, i => i is Potion);
        Assert.Contains("no active", g.Execute("USE WEAPON ON DRAGON"));
        Play(g, "GO EAST");
        Assert.Contains("heals", g.Execute("USE POTION"));
        Assert.Equal(PlayerHealth.Healthy, g.Player.Health);
        Assert.DoesNotContain(g.Player.Inventory, i => i is Potion);
        Assert.Contains("defeat", g.Execute("USE WEAPON ON GOBLIN"));
        Assert.Empty(g.Player.CurrentRoom.Creatures);
        Assert.Contains("no active", g.Execute("USE WEAPON ON GOBLIN"));
        Assert.Contains("Inner Hall", g.Execute("GO EAST"));
    }

    [Fact]
    public void ChestKeepsTheDesignatedTreasureUntilExactKeyOpensIt()
    {
        var room = new Room("Test Hall", "A room for checking identity.");
        var treasure = new Treasure();
        var key = new Key("Chest Key");
        var lookalike = new Key("Chest Key");
        var g = new Game(room, treasure);
        var chest = new TreasureChest(key, treasure);
        room.Add(chest);
        room.Add(lookalike);
        g.Player.Take(lookalike);
        Assert.Contains("locked", g.Execute("OPEN TREASURE CHEST"));
        Assert.Same(treasure, chest.ContainedTreasure);
        Assert.DoesNotContain(treasure, room.Items);
        room.Add(key);
        g.Player.Take(key);
        Assert.Contains("is open", g.Execute("OPEN TREASURE CHEST"));
        Assert.Null(chest.ContainedTreasure);
        Assert.True(g.Player.Carries(key));
        Assert.False(g.Won);
        Assert.Contains("already open", g.Execute("OPEN TREASURE CHEST"));
        Assert.Same(treasure, Assert.Single(room.Items));
        Assert.Contains("Victory", g.Execute("TAKE TREASURE"));
        Assert.True(g.Player.Carries(treasure));
        Assert.True(g.IsOver);
    }

    [Fact]
    public void CollectingAnUnrelatedTreasureDoesNotWin()
    {
        var room = new Room("Test Hall", "");
        var g = new Game(room, new Treasure());
        room.Add(new Treasure());
        Assert.Contains("Taken", g.Execute("TAKE TREASURE"));
        Assert.False(g.Won);
    }

    [Fact]
    public void LessonTenRouteWinsWithChestKeyInInnerHall()
    {
        var g = InWorkshop();
        Play(g, "GO EAST", "TAKE POTION", "USE POTION", "USE WEAPON ON GOBLIN", "GO EAST");
        Assert.Equal("Inner Hall", g.Player.CurrentRoom.Name);
        Assert.Contains("locked", g.Execute("OPEN TREASURE CHEST"));
        Assert.Contains("not here", g.Execute("TAKE TREASURE"));
        Play(g, "TAKE CHEST KEY", "OPEN TREASURE CHEST", "LOOK");
        Assert.Contains("Victory", g.Execute("TAKE TREASURE"));
    }

    [Fact]
    public void UnlockedClosedDoorOpensWithoutAnyKey()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH");
        Assert.DoesNotContain(g.Player.Inventory, i => i is Key);
        var door = g.Player.CurrentRoom.Exits[Direction.East].Door!;
        Assert.False(door.IsLocked);
        Assert.False(door.IsOpen);
        Assert.Contains("closed", g.Execute("GO EAST"));
        Assert.Contains("is open", g.Execute("OPEN WOODEN DOOR"));
        Assert.Contains("Side Alcove", g.Execute("GO EAST"));
        Assert.Same(door, g.Player.CurrentRoom.Exits[Direction.West].Door);
        Assert.Contains("Archive", g.Execute("GO WEST"));
    }

    [Fact]
    public void ARealExitThatIsNotTheEntryRouteDoesNotProtectYou()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "OPEN WOODEN DOOR", "USE LAMP");
        Assert.True(g.Player.CurrentRoom.Exits[Direction.East].Door!.IsOpen);
        Assert.Equal(Direction.South, g.Player.ReturnDirection);
        Assert.Contains("Grue", g.Execute("GO EAST"));
        Assert.Equal("Archive", g.Player.CurrentRoom.Name);
    }

    [Fact]
    public void AnActiveLampDoesNotIlluminateAnAdjacentRoom()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "USE LAMP", "DROP LAMP");
        Assert.Contains("too dark", g.Execute("GO NORTH"));
        Assert.False(g.IsOver);
        Assert.Contains("Gallery", g.Execute("GO SOUTH"));
    }

    [Theory]
    [InlineData("TAKE SPARE LAMP")]
    [InlineData("USE SPARE LAMP")]
    public void DroppedSwitchedOffLampIsNotASafeException(string action)
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "USE LAMP", "GO NORTH", "OPEN WOODEN DOOR", "GO EAST",
            "TAKE SPARE LAMP", "GO WEST", "DROP SPARE LAMP", "USE LAMP");
        var lamp = Assert.IsType<Lamp>(g.Player.CurrentRoom.Items.Single(i => i.Name == "Spare Lamp"));
        Assert.False(lamp.IsOn);
        Assert.Contains("Grue", g.Execute(action));
        Assert.False(g.Player.Carries(lamp));
        Assert.Contains(lamp, g.Player.CurrentRoom.Items);
    }

    [Fact]
    public void ReactivatingCarriedLampDoesNotAutomaticallyLook()
    {
        var g = Dungeon.CreateGame();
        Play(g, "GO EAST", "TAKE LAMP", "GO NORTH");
        string activation = g.Execute("USE LAMP");
        Assert.Contains("lamp is on", activation);
        Assert.DoesNotContain("Archive", activation);
        Assert.DoesNotContain("Brass Token", activation);
        Assert.Contains("Brass Token", g.Execute("LOOK"));
    }

    [Fact]
    public void OrdinaryRejectionsDoNotConsumeEquipmentOrAlterTheWorld()
    {
        var g = InWorkshop();
        Play(g, "TAKE POTION");
        Assert.Contains("Usage", g.Execute("USE WEAPON ON GOBLIN ON GOBLIN"));
        Assert.Contains("without a target", g.Execute("USE LAMP ON GOBLIN"));
        Assert.Contains("without a target", g.Execute("USE POTION ON GOBLIN"));
        Assert.Contains("Name a target", g.Execute("USE WEAPON"));
        Assert.Contains("no active", g.Execute("USE WEAPON ON DRAGON"));
        Assert.Single(g.Player.CurrentRoom.Creatures);
        Assert.Contains(g.Player.Inventory, i => i is Potion);
    }

    [Fact]
    public void DefeatedGoblinStaysGoneWhenPlayerRevisits()
    {
        var g = InWorkshop();
        Play(g, "USE WEAPON ON GOBLIN", "GO EAST", "GO WEST");
        Assert.Empty(g.Player.CurrentRoom.Creatures);
        Assert.Contains("Inner Hall", g.Execute("GO EAST"));
    }
    [Fact]
    public void DifferentGamesHaveIndependentState()
    {
        var first = Dungeon.CreateGame();
        var second = Dungeon.CreateGame();
        Play(first, "GO EAST", "TAKE LAMP", "USE LAMP");
        Play(second, "GO EAST");
        Assert.Empty(second.Player.Inventory);
        Assert.Contains(second.Player.CurrentRoom.Items, item => item is Lamp { IsOn: false });
    }
}
