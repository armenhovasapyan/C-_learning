namespace DotNetDocker;

public class MyLinq
{
    public static void Testing()
    {
        List<Player> players = new List<Player> {
            new Player { playerName = "Jon", team = "Red"},
            new Player { playerName = "Jan", team = "Green"},
            new Player { playerName = "Gorge", team = "Red"},
            new Player { playerName = "An", team = "Blue"}
        };

        List<Player> redPlayers = players.Where(p => p.team == "Red").ToList();
        IEnumerable<Player> redPlayerList =
        from player in players
        where player.team == "Red"
        select player;

        foreach(Player player in redPlayers) Console.WriteLine(player);
        Console.WriteLine();

        foreach(Player player in redPlayerList) Console.WriteLine(player);
    }

    public class Player
    {
        public string playerName;
        public string team;

        public override string ToString()
        {
            return playerName + " " + team;
        }
    }
}
