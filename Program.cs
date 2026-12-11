namespace AdventureGame;

public static class Program
{
    public static void Main()
    {
        var game = Dungeon.CreateGame();
        Console.WriteLine("Adventure Game");
        Console.WriteLine("Commands: GO, LOOK, TAKE, DROP, INVENTORY, USE, OPEN, INTERACT, MAP, QUIT.");
        Console.WriteLine(game.Describe());
        while (!game.IsOver)
        {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line is null)
                break;
            Console.WriteLine(game.Execute(line));
        }
    }
}
