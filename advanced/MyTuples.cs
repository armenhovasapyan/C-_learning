namespace DotNetDocker;

public class MyTuples
{
    public static void Testing()
    {
        var myTuple = (name: "Hello", value: 10);
        Console.WriteLine(myTuple);
        myTuple.name = "World";
        Console.WriteLine(myTuple);

        string playerName = "John";
        int value = 56;
        var myTuple1 = (playerName, value);
        myTuple1.playerName = "An";
        Console.WriteLine(myTuple1);

        (string playerName, int value) myTuple2 = ("Jak", 67);
        myTuple2.playerName = "Gorg";
        Console.WriteLine(myTuple2);

        var tuple = GetTuple((false, 1.2f));
        Console.WriteLine(tuple);

        //destruct tuple
        (string player, int data) = tuple;
        var (p, d) = tuple;
        Console.WriteLine(player + " " + data);
        Console.WriteLine(p + " " + d);

        Console.WriteLine(tuple.GetType());

        //imutable
        // System.Tuple a = (10, 5);

    }

    public static(string name, int value) GetTuple((bool b, float f) tuple)
    {
        return ("Hello", 32);
    }
}
