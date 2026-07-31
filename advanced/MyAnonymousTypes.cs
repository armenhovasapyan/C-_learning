namespace DotNetDocker;

public class MyAnonymousTypes
{
    public static void Testing()
    {
        var message = new { Message = "Hello World!!!" };
        var playerData = new { Name = "Hello", id = 10, message };
        Console.WriteLine(playerData);
        // playerData.Name = "Hello World!!";   //will throw an error
        var playerData2 = playerData with { Name = "Name" };
        Console.WriteLine(playerData2);

        var playerDataArray = new[]
        {
            new { Name = "Name", Team = "Red"},
            new { Name = "Name2", Team = "Blue"},
            new { Name = "Name3", Team = "Red"},
            new { Name = "Name4", Team = "Blue"},
        };

        var readTeamPlayers = playerDataArray.Where(p => p.Team == "Red").Select(p => new { p.Name });
        foreach(var el in readTeamPlayers) Console.WriteLine(el.Name);
    }
}
