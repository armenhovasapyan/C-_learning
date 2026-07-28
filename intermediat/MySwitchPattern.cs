namespace DotNetDocker;

public class MySwitchPattern
{
    public static void Testing()
    {
        
        IAttackable attackable = new Player()
        {
            health = 20
        };

        switch (attackable)
        {
            default:
                break;
            case Player player when player.health > 50:
                player.Attack();
                Console.WriteLine("Case 'Player player when player.health > 50'");
                break;
            case Player player:
                player.Attack();
                Console.WriteLine("Case 'Player player'");
                break;
            case Enemy enemy:
                break;
        }
    }

    public interface IAttackable
    {
        public void Attack();
    }

    public class Player : IAttackable
    {
        public int health;

        public void Attack()
        {
            Console.WriteLine("Method Attack of Player");
        }
    }

    public class Enemy : IAttackable
    {
        public void Attack()
        {
            Console.WriteLine("Method Attack of Enemy");
        }
    }
}
