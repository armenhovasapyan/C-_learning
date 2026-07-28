namespace DotNetDocker;

public class MySingleton
{

    public static void Testing()
    {
        Console.WriteLine(GameManager.Instance);
        GameManager.Instance.TestMethod();
    }

    public class GameManager
    {
        private static GameManager? instance;
        public static GameManager Instance
        {
            get {
                // instance ??= new GameManager(); // short
                if(instance == null)
                {
                    instance = new GameManager();
                }
                return instance;
            }
            private set
            {
                instance = value;
            }
        }
        private GameManager(){}

        public void TestMethod()
        {
            Console.WriteLine("Calling TestMethod");
        }
    }


}
