namespace AdventureGame;

public static class Program
{
    public static void Main()
    {
        var game = new Game(Dungeon.Create());
        Console.WriteLine("Adventure Game");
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
