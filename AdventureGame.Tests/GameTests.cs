using Xunit;

namespace AdventureGame.Tests;

public class GameTests
{
    private static Game NewGame() => new(Dungeon.Create());
    private static void EnterDark(Game g) => Play(g, "GO EAST", "GO NORTH");
    private static void Play(Game g, params string[] commands)
    {
        foreach (string command in commands)
            g.Execute(command);
    }

    private static Game AtGoblin(bool collectEquipment = true)
    {
        Game g = NewGame();
        Play(g, "GO EAST", "GO EAST");
        if (collectEquipment)
            Play(g, "TAKE POTION", "TAKE WEAPON");
        Play(g, "TAKE IRON KEY", "OPEN IRON DOOR", "GO NORTH");
        Assert.Equal("Guardroom", g.Player.CurrentRoom.Name);
        return g;
    }

    [Fact]
    public void MovementIsCaseInsensitiveAndRejectsInvalidDirections()
    {
        Game g = NewGame();
        Assert.Equal("Entrance", g.Player.CurrentRoom.Name);
        Assert.Contains("Choose NORTH", g.Execute("GO 1"));
        Assert.Contains("no exit", g.Execute("go   west"));
        Assert.Contains("Gallery", g.Execute("  gO  eAsT "));
        Assert.Contains("Entrance", g.Execute("GO WEST"));
    }

    [Fact]
    public void InventoryTransfersOneItemAtATime()
    {
        Game g = NewGame();
        Assert.Contains("Coin", g.Execute("TAKE coin"));
        Assert.DoesNotContain(g.Player.CurrentRoom.Items, i => i.Name == "Coin");
        Assert.Contains("Coin", g.Execute("INVENTORY"));
        Assert.Contains("not here", g.Execute("TAKE COIN"));
        Assert.Contains("Dropped", g.Execute("drop coin"));
        Assert.Empty(g.Player.Inventory);
        Assert.Contains(g.Player.CurrentRoom.Items, i => i.Name == "Coin");
    }

    [Fact]
    public void DarkRoomConcealsContentsAndAllowsReturning()
    {
        Game g = NewGame();
        g.Execute("GO EAST");
        string output = g.Execute("GO NORTH");
        Assert.Contains("too dark", output);
        Assert.DoesNotContain("Archive", output);
        Assert.DoesNotContain("chronicles", output);
        Assert.Contains("Gallery", g.Execute("GO SOUTH"));
        Assert.False(g.IsOver);
    }

    [Theory]
    [InlineData("LOOK")]
    [InlineData("INVENTORY")]
    [InlineData("MAP")]
    public void AcceptedCommandsInDarknessTriggerGrue(string command)
    {
        Game g = NewGame();
        EnterDark(g);
        Assert.Contains("Grue", g.Execute(command));
        Assert.True(g.IsOver);
        Assert.False(g.Won);
    }

    [Fact]
    public void UnavailableCommandsInDarknessDoNotRunOrTriggerGrue()
    {
        Game g = NewGame();
        EnterDark(g);
        Play(g, "", "GO 7", "GO EAST", "TAKE MISSING", "DROP LAMP", "USE LAMP",
            "OPEN MISSING", "INTERACT MISSING", "LOOK INVALID", "BANANA");
        Assert.False(g.IsOver);
        Assert.Contains("quit", g.Execute("QUIT"));
        Assert.False(g.Won);
    }

    [Fact]
    public void CanRelightCarriedLampButCannotGetDroppedLampInDarkness()
    {
        Game g = NewGame();
        Play(g, "TAKE LAMP", "USE LAMP");
        EnterDark(g);
        Assert.Contains("Archive", g.Execute("LOOK"));
        Assert.Contains("off", g.Execute("USE LAMP"));
        Assert.False(g.IsOver);
        Assert.Contains("on", g.Execute("USE LAMP"));
        Assert.Contains("Dropped", g.Execute("DROP LAMP"));
        Assert.False(g.IsOver);
        Assert.Contains("not carrying", g.Execute("USE LAMP"));
        Assert.False(g.IsOver);
        Assert.Contains("Grue", g.Execute("TAKE LAMP"));
        Assert.Empty(g.Player.Inventory);
        Assert.Contains(g.Player.CurrentRoom.Items, item => item is Lamp);
    }

    [Fact]
    public void DoorSharedByBothExitsRemainsOpenAndDoesNotConsumeKey()
    {
        Game g = NewGame();
        Play(g, "GO EAST", "GO EAST");
        Assert.Contains("closed", g.Execute("GO NORTH"));
        Assert.Contains("locked", g.Execute("OPEN IRON DOOR"));
        Play(g, "TAKE IRON KEY");
        Assert.Contains("is open", g.Execute("open iron door"));
        Assert.Contains("already open", g.Execute("OPEN IRON DOOR"));
        Play(g, "GO NORTH", "GO SOUTH");
        Assert.Equal("Workshop", g.Player.CurrentRoom.Name);
        Assert.Contains(g.Player.Inventory, i => i is Key);
    }

    [Fact]
    public void GoblinBlocksOnlyGuardedExitAndCanKillWoundedPlayer()
    {
        Game g = AtGoblin(false);
        Assert.Contains("wounded", g.Execute("GO EAST"));
        Assert.True(g.Player.IsWounded);
        Assert.Equal("Guardroom", g.Player.CurrentRoom.Name);
        Assert.Contains("Workshop", g.Execute("GO SOUTH"));
        Assert.Contains("Guardroom", g.Execute("GO NORTH"));
        Assert.Contains("You lose", g.Execute("GO EAST"));
        Assert.True(g.IsOver);
    }

    [Fact]
    public void PotionAndWeaponRequireTheRightCondition()
    {
        Game g = AtGoblin();
        Assert.Contains("do not need", g.Execute("USE POTION"));
        Assert.Contains(g.Player.Inventory, i => i is Potion);
        Play(g, "GO EAST");
        Assert.Contains("heals", g.Execute("USE POTION"));
        Assert.False(g.Player.IsWounded);
        Assert.DoesNotContain(g.Player.Inventory, i => i is Potion);
        Assert.Contains("defeat", g.Execute("USE WEAPON"));
        Assert.Contains("no active", g.Execute("USE WEAPON"));
        Assert.Contains("Junction", g.Execute("GO EAST"));
    }

    [Fact]
    public void LeverChestAndVictoryAreSeparateActions()
    {
        Game g = AtGoblin();
        Play(g, "USE WEAPON", "GO EAST");
        Assert.Contains("no exit", g.Execute("GO NORTH"));
        Assert.Contains("not here", g.Execute("TAKE LEVER"));
        Assert.Contains("passage", g.Execute("INTERACT LEVER"));
        Assert.Contains("already", g.Execute("INTERACT LEVER"));
        Play(g, "GO NORTH");
        Assert.Contains("not here", g.Execute("TAKE TREASURE"));
        Assert.Contains("locked", g.Execute("OPEN CHEST"));
        Play(g, "GO EAST", "TAKE TREASURE KEY", "GO WEST");
        Assert.Contains("chest is open", g.Execute("OPEN CHEST"));
        Assert.False(g.IsOver);
        Assert.Contains("already open", g.Execute("OPEN CHEST"));
        Assert.Single(g.Player.CurrentRoom.Items.Where(i => i is Treasure));
        Assert.Contains("You win", g.Execute("TAKE TREASURE"));
        Assert.True(g.IsOver);
        Assert.True(g.Won);
    }

    [Fact]
    public void MapDoesNotRevealUnvisitedRoomsOrHiddenPassage()
    {
        Game g = NewGame();
        Assert.Contains("Entrance", g.Execute("MAP"));
        Assert.DoesNotContain("Gallery", g.Execute("MAP"));
        Play(g, "GO EAST");
        Assert.Contains("Entrance", g.Execute("MAP"));
        Assert.Contains("Gallery", g.Execute("MAP"));
        Assert.DoesNotContain("Archive", g.Execute("MAP"));
        g = AtGoblin();
        Play(g, "USE WEAPON", "GO EAST");
        Assert.DoesNotContain("North:", g.Execute("MAP").Split(Environment.NewLine)
            .Single(line => line.StartsWith("Junction ->")));
        Play(g, "INTERACT LEVER");
        Assert.Contains("North: ?", g.Execute("MAP").Split(Environment.NewLine)
            .Single(line => line.StartsWith("Junction ->")));
    }

    [Fact]
    public void DifferentGamesHaveIndependentState()
    {
        Game first = NewGame();
        Game second = NewGame();
        Play(first, "TAKE LAMP", "USE LAMP");
        Assert.Empty(second.Player.Inventory);
        Assert.Contains(second.Player.CurrentRoom.Items, item => item is Lamp { IsOn: false });
    }
}
