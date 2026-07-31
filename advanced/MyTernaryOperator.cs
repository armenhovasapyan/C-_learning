namespace DotNetDocker;

public class MyTernaryOperator
{
    public static void Testing()
    {
        Player player = new Player()
        {
            health = 10
        };
        Console.WriteLine(player.GetPlayerStateString());

        Player enemy = new Player()
        {
            health = 0
        };
        Console.WriteLine(enemy.GetPlayerStateString());
    }

    private class Player
    {
        public int health;

        public string GetPlayerStateString()
        {
            return health > 0 ? "Alive" : "Dead";
        }
    }
}
