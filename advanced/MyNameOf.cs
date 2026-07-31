namespace DotNetDocker;

public class MyNameOf
{
    public static void Testing()
    {
        Console.WriteLine(nameof(Player));
        Console.WriteLine(nameof(Player.speed));
        Console.WriteLine(nameof(Player.IsGrounded));

        Player player1 = new Player();
        player1.SetSpeed(10);
    }

    public class Player
    {
        public int speed;

        public bool IsGrounded()
        {
            return true;
        }

        public void SetSpeed(int s)
        {
            if(s == 0)
            {
                Console.WriteLine(nameof(speed) + " can't be 0");                
            } else {
                speed = s;
            }
        }
    }

}
