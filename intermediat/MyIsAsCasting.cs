namespace DotNetDocker;

public class MyIsAsCasting
{
    public static void Testing()
    {
        IAttackable attackable = new Player();

        if(attackable is not null and Player)
        {
            Console.WriteLine("Called Player class");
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

        public int GetHealth()
        {
            return health;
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
