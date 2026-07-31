using System.Dynamic;
using Newtonsoft.Json.Linq;

namespace DotNetDocker;

public class MyDynamic
{
    private static string json = "{\"assets\": [{\"type\": \"test1\"}, {\"type\": \"test2\"}, {\"type\": \"test3\"}]}";
    public static void Testing()
    {
        dynamic d;   // type will be defined only in runtime when code will be executed
        var a = 56;  // type will be valued at the compile time

        dynamic dd = new object();
        dd.ToString();

        dynamic jsonDynamic = JObject.Parse(json);
        Console.WriteLine(jsonDynamic.assets[0].type);
        
        Console.WriteLine();
        foreach (var item in jsonDynamic.assets)
        {
            Console.WriteLine(item.type);
        }
        Console.WriteLine();

        Console.WriteLine(jsonDynamic.GetType().GetProperties());

        dynamic b = Test();
        Console.WriteLine(b.name);
    }

    public static dynamic Test()
    {
        // return 10;
        // return 10.5f;
        // return false;
        return new {name = "Hello", health = 10};
    }
}
