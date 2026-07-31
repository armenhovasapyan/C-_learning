namespace DotNetDocker;

public class CodeMonkey
{
    private const string YOUTUBE_URL = "https://www.youtube.com/watch?v=qZpMX8Re_2Q";

    static async Task Main(string[] args)
    {
        //Basic lessons
        WriteLines();
        // Basic.Lessons();
        WriteLines();

        //intermediat lessons
        WriteLines();
        // Intermediat.Lessons();
        WriteLines();

        //Avenced lessons
        WriteLines();
        await Advanced.Lessons();
        WriteLines();
    }

    private static void WriteLines()
    {
        Console.WriteLine();
        for(int i = 0; i < 50; i++)
        {
            Console.Write('-');
        }
        Console.WriteLine();
    }
}