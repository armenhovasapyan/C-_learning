using System.Data;

namespace DotNetDocker;

public class MyRefOutIn
{
    public enum State
    {
        Idle,
        Patrolling,
        Attacking    
    }

    public static void Testing()
    {
        Unit unit = new Unit();
        // State state = unit.GetUnitsStateV1();
        // Unit.UnitDetails state = unit.GetUnitsStateV2();
        
        // unit.GetUnitsStateV3(out State state, out int health, out string name);
        // Console.WriteLine("Health: {0}, State: {1}, Name: {1}", health, state, name);

        State state = State.Idle;
        unit.GetUnitsStateV4(ref state, out int health, out string name);
        Console.WriteLine("Health: {0}, State: {1}, Name: {1}", health, state, name);
    }

    public class Unit
    {
        // public State GetUnitsStateV1()
        // {
        //     return State.Idle;
        // }

        public void GetUnitsStateV4(ref State state, out int healthAmount, out string name)
        {
            healthAmount = 56;
            name = "Hello";
            bool b = false;
            if (b)
            {
                return;
            }
            else
            {
                state = State.Idle;
                return;
            }
        }

        public void GetUnitsStateV5(ref State state, in int healthAmount, out string name)
        {
            // healthAmount = 56; //will throw an error variable is set as readonly
            name = "Hello";
            bool b = false;
            if (b)
            {
                return;
            }
            else
            {
                state = State.Idle;
                return;
            }
        }

        // public void GetUnitsStateV3(out State state, out int healthAmount, out string name)
        // {
        //     state = State.Idle;
        //     healthAmount = 56;
        //     name = "Hello";
        // }

        // public UnitDetails GetUnitsStateV2()
        // {
        //     return new UnitDetails()
        //     {
        //         state = State.Idle,
        //         healthAmount = 56,
        //         name = "Hello"
        //     };
        // }

        // public class UnitDetails
        // {
        //     public State state;
        //     public int healthAmount;
        //     public string name;
        // }
    }
}
