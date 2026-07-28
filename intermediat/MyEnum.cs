using System.Data;

namespace DotNetDocker;

public class MyEnum
{
    private enum Stat
    {
        LookingForEnemy,
        MovingToEnemy,
        AttackingEnemy,
    }
    
    private StateChangeEventArgs state;

    public static void Testing()
    {
        Console.WriteLine(Stat.AttackingEnemy);
        Console.WriteLine((int)Stat.AttackingEnemy);

        Console.WriteLine((Stat)1);
        var values = Enum.GetValues<Stat>();
        foreach(var val in values) Console.WriteLine(val);
    }
}
