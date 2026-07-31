namespace DotNetDocker;

public class MyEnumFlags
{
    [Flags]
    public enum Ability : byte
    {
        None = 0,
        Jump = 1 << 0,
        Sprint = 1 << 1,
        Shoot = 1 << 2,
        Fly = 1 << 3,

        ShootAndFly = Shoot | Fly
    }

    public static void Testing()
    {
        Ability playerAbilities = Ability.Jump | Ability.Shoot;
        Console.WriteLine("Player Abilities: {0}", playerAbilities);

        Console.WriteLine(playerAbilities.HasFlag(Ability.Jump));
        Console.WriteLine((Ability.Jump & playerAbilities) == Ability.Jump);
    }
}
