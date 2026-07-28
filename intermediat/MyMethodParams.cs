namespace DotNetDocker;

public class MyMethodParams
{
    public static void Testing()
    {
        MethodParams("Hello", "World", "!!!");
    }

    static void MethodParams(params string[] arguments)
    {
        foreach(string el in arguments) Console.WriteLine(el);
    }
}
