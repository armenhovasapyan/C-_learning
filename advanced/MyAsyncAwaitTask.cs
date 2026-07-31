namespace DotNetDocker;

public class MyAsyncAwaitTask
{
    private static string serverReturnData;
    public static async Task Testing()
    {
        // Task task = ContactWebServer();
        // while (true)
        // {
        //     if (task.IsCompleted)
        //     {
        //         int dataLength = serverReturnData.Length;
        //         Console.WriteLine(dataLength);
        //     }
        // }

        // await ContactWebServer();

        // int dataLength = serverReturnData.Length;
        // Console.WriteLine(dataLength);

        //sync workflow
        await CookEggs();
        await CookBacon();
        await MakeToast();
        Console.WriteLine("Brackfast done!");
        Console.WriteLine();

        string data = await ContactWebServer2();
        Console.WriteLine(data);
        Console.WriteLine();

        //async workflow
        Task eggsTask = CookEggs();
        Task baconTask = CookBacon();
        Task toastTask = MakeToast();

        await Task.WhenAll(eggsTask, baconTask, toastTask);
        Console.WriteLine("Brackfast done!");
    }

    public static async Task ContactWebServer()
    {
        Console.WriteLine("Connecting server...");
        await Task.Delay(3000);
        serverReturnData = "Data";
        Console.WriteLine("Get response!");
    }

    public static async Task<string> ContactWebServer2()
    {
        Console.WriteLine("Connecting server...");
        await Task.Delay(3000);
        Console.WriteLine("Get response!");
        return "Data";
    }

    public static async Task CookEggs()
    {
        Console.WriteLine("Starting cooking eggs...");
        await Task.Delay(3000);
        Console.WriteLine("Eggs done!");
    }

    public static async Task CookBacon()
    {
        Console.WriteLine("Starting cooking bacon...");
        await Task.Delay(4000);
        Console.WriteLine("Bacon done!");
    }
    public static async Task MakeToast()
    {
        Console.WriteLine("Making toast...");
        await Task.Delay(1000);
        Console.WriteLine("Toast done!");
    }

}
