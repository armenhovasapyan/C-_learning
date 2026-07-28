namespace DotNetDocker;

public class MyClassProperties
{
    public static string Name { get; set; }
    
    // same as below code
    // private string name;
    // public void SetName(string n)
    // {
    //     name = n;
    // }
    // public string GetName()
    // {
    //     return name;
    // }

    public static void Testing()
    {
        // set name value
        Name = "Jon";

        //get name value
        Console.WriteLine(Name);
    }
}
