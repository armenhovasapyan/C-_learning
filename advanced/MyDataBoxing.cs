namespace DotNetDocker;

public class MyDataBoxing
{
    public static void Testing()
    {
        int a = 10;
        object b = a;
        a = (int)b;
        //bool c = (bool) b;

        List<object> objectListing = new List<object>()
        {
            12,
            false,
            "hello"
        };
    }
}
