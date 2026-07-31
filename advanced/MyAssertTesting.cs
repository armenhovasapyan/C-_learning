using System.Diagnostics;

namespace DotNetDocker;

public class MyAssertTesting
{
    public static void Testing()
    {
        new Player(null);
    }

    public class Player
    {
        private string playerName;

        public Player(string playerName)
        {
            if(playerName == null){}
            // Debug.Assert(playerName != null); // will not include in compilation
            // Trace.Assert(playerName != null); // will include in compilation
            this.playerName = playerName;
        }
    }
}
