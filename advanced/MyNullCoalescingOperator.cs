namespace DotNetDocker;

public class MyNullCoalescingOperator
{
    private static string playerName = "hello";
    public static void Testing()
    {
        int playerNameLength = GetStrLength(playerName ?? "");
        Console.WriteLine(playerNameLength);

        Player player = null;

        player ??= new Player();

        Console.WriteLine(player.ToString());
        Console.WriteLine(player?.GetPlayerName() ?? "Unknown player");
    }

    private static int GetStrLength(string str)
    {
        return str.Length;
    }

    private class Player
    {
        private List<Player> playerTargetList;

        public void AddTargetPlayer(Player targetPalyer)
        {
            playerTargetList ??= new List<Player>();

            playerTargetList.Add(targetPalyer);
        }

        public string? GetPlayerName()
        {
            return null;
        } 
    }
}
