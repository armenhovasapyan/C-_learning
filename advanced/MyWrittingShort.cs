namespace DotNetDocker;

public class MyWrittingShort
{
    public static void Testing()
    {
        
    }

    class Player
    {
        public string playerName;

        public string PlayerName {
            get => playerName;
            set => playerName = value;
        }

        public Player(string playerName) => this.playerName = playerName; 

        public string GetPlyerName() => playerName;

        public void SetPlyerName(string playerName) => this.playerName = playerName;
    }

    public class Level
    {
        private GridSystem gridSystem;

        public void SetPosition(int x, int y) => gridSystem.SetPosition(x, y);
    }

    public class GridSystem
    {
        public void SetPosition(int x, int y)
        {
            // ...
        }
    }
}
