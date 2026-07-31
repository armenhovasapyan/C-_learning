namespace DotNetDocker;

public class MyIDisposable
{
    public static void Testing()
    {
        // FileStream fileStream = File.Open("info.txt", FileMode.OpenOrCreate);
        // fileStream.Read(new Span<byte>());
        // fileStream.Dispose();

        using(FileStream fileStream = File.Open("info.txt", FileMode.OpenOrCreate))
        {
            fileStream.Read(new Span<byte>());
        }

        using(SaveSystem saveSystem = new SaveSystem())
        {
            saveSystem.SavePlayerData();
            saveSystem.SaveObjectData();
        }

    }

    public class SaveSystem : IDisposable
    {
        private FileStream fileStream;

        public SaveSystem()
        {
            fileStream = File.Open("info.txt", FileMode.OpenOrCreate);
        }

        ~SaveSystem()
        {
            Dispose();
        }

        public void SavePlayerData()
        {
            // ...
        }

        public void SaveObjectData()
        {
            // ...
        }

        public void Dispose()
        {
            Console.WriteLine("Dispose");
        }
    }
}
