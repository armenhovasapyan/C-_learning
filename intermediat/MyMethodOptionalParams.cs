namespace DotNetDocker;

public class MyMethodOptionalParams
{
    public static void Testing()
    {
        MethodDefaultParams();
    }

    static void MethodDefaultParams(int number = default, string str = default)
    {
        Console.WriteLine("Default value for 'number' is: {0}, for string: '{1}'", number, str);
    }
}
