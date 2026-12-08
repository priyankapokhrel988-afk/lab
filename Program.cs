//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        Logger.GetInstance().Log("Program started.");

//        Player test = new Player(999, "Tester", 100, 1);

//        Console.WriteLine(test);
//    }
//} test 1

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Logger.GetInstance().Log("Program started.");

        PlayerStore store = new PlayerStore("players.json");

        List<Player> players = store.Load();

        if (players.Count == 0)
        {
            Logger.GetInstance().Log(
                "No players found. Adding 8 starter players.");

            players = SeedPlayers();
            store.Save(players);
        }

        ShowPlayers("All players (file order)", players);
    }

    static List<Player> SeedPlayers()
    {
        List<Player> players = new List<Player>();

        players.Add(new Player(104, "Aarav", 2450, 12));
        players.Add(new Player(101, "Sita", 3100, 15));
        players.Add(new Player(108, "Bikash", 1980, 9));
        players.Add(new Player(102, "Maya", 2875, 14));
        players.Add(new Player(107, "Rohan", 3320, 16));
        players.Add(new Player(103, "Priya", 1540, 7));
        players.Add(new Player(106, "Kiran", 2690, 13));
        players.Add(new Player(105, "Anisha", 3005, 15));

        return players;
    }

    static void ShowPlayers(string title, List<Player> players)
    {
        Console.WriteLine();
        Console.WriteLine("=== " + title + " ===");
        Console.WriteLine($"{"Id",-6}{"Name",-10}{"Score",7}{"Level",7}");

        foreach (Player p in players)
            Console.WriteLine(p);
    }
}
