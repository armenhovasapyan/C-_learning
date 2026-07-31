namespace DotNetDocker;

public class MyNullConditionOperator
{
    public static void Testing()
    {
        Player player = null;
        Console.WriteLine(player?.GetPlayerName() == null);

        Player player1 = new Player();
        Console.WriteLine(player?.GetPlayerName() == null);
        Console.WriteLine(player?.playerName);
        player?.target?.TakeDamage();

        // List<string> playerNameList = new List<string>{ "Hello" };
        List<string> playerNameList = null;
        Console.WriteLine(playerNameList?[0]);

        List<Player> players = new List<Player>() { new Player() };
        players?[0]?.TakeDamage();
    }

    public class Player
    {
        public event EventHandler OnDamaged;

        public string playerName;
        public Player target;

        public void TakeDamage()
        {
            OnDamaged?.Invoke(this, EventArgs.Empty);
        }

        public string GetPlayerName()
        {
            return "Hello";
        }
    }
}
