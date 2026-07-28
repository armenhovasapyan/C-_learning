namespace DotNetDocker;

public class MyHashSet
{
    public static void Testing()
    {
        HashSet<string> hashSet = new HashSet<string>();
        hashSet.Add("Hello");
        hashSet.Add("Hello");

        Console.WriteLine(hashSet.Count);
    }
}
