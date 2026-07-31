namespace DotNetDocker;

public class MyCustomClassIndexer
{
    public static void Testing()
    {
        PlayerStats playerStats = new PlayerStats
        {
            strAmount = 10,
            dexAmount = 20,
            wisAmount = 30
        };
        int strength = playerStats[PlayerStats.Stat.Str];
        Console.WriteLine("GET: " + strength);
        playerStats[PlayerStats.Stat.Str] = 15;
        Console.WriteLine("GET afetr SET: " + playerStats[PlayerStats.Stat.Str]);
    }

    public class PlayerStats
    {
        public enum Stat
        {
            Str,
            Dex,
            Wis
        }

        public int strAmount;
        public int dexAmount;
        public int wisAmount;

        public int this[Stat stat]
        {
            get
            {
                switch (stat)
                {
                    case Stat.Str: return strAmount;
                    case Stat.Dex: return dexAmount;
                    case Stat.Wis: return wisAmount;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }

            set
            {
                switch (stat)
                {
                    case Stat.Str: strAmount = value; break;
                    case Stat.Dex: dexAmount = value; break;
                    case Stat.Wis: wisAmount = value; break;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
        }
    }
}
