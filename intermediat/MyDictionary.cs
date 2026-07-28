namespace DotNetDocker;

public class MyDictionary
{
    public static void Testing()
    {
        Dictionary<string, int> keyValuePairs = new Dictionary<string, int>()
        {
            { "hello", 10 }
        };
        keyValuePairs.Add("hello1", 15);
        foreach(var el in keyValuePairs)
        {
            Console.WriteLine("{0}, {1}", el.Key, el.Value);
        }
    }

}
