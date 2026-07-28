namespace DotNetDocker;

public class MyRecursion
{
    public static void Testing()
    {
        MyMethod(0);
    }

    private static void MyMethod(int num)
    {
        Console.WriteLine("Calling MyMethod with number: {0}", num);

        if(num < 5)
        {
            num++;
            MyMethod(num);
        }
    }
}
