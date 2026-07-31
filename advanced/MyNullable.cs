namespace DotNetDocker;

public class MyNullable
{
    public static void Testing()
    {
        Player player = null;
        int? i = null;
        bool? b;

        Data? data = null;

        int? j = null;
        Console.WriteLine(j.GetValueOrDefault(12));
        if(j.HasValue)
        {
            int attackDamage = (int) j;
        }

        Nullable<int> k = null;
        Console.WriteLine(k.GetValueOrDefault(12));
        if(k.HasValue)
        {
            int attackDamage = (int) k;
        }
    }

    public struct Data {}

    public class Player
    {
        public int? attackDamage = null;

        public void Setup(int? startingHealth = null)
        {
            
        }
    }
}
