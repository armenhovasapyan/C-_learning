namespace DotNetDocker;

public class MyStaticConstructor
{
    public static void Testing()
    {
        Console.WriteLine(Player.i);

        Player.MyFunc();

        Player player = new Player();
        Console.WriteLine(player.j);
    }

    public class Player
    {
        public static int i;

        public int j;

        static Player()
        {
            Console.WriteLine("Static Constructor call");
            i = 56;
        }

        public Player()
        {
            Console.WriteLine("Constructor call");
            j = 12;
        }

        public static void MyFunc()
        {
            Console.WriteLine("MyFunc call");
        }
    }
}
