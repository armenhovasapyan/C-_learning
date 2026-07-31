namespace DotNetDocker;

public class MyUnsafe
{
    public static void Testing()
    {
        // unsafe class, method or code block
        // * define pointer
        // & define memory address
        int i = 56;
        string b = "Hello";
        unsafe
        {
            int* intArrayPtr = stackalloc int[10];
            intArrayPtr += 5;
            for(int j = 0; j < 20; j++)
            {
                Console.WriteLine(intArrayPtr[j]);
            }
            Console.WriteLine(((IntPtr)intArrayPtr).ToString("x"));

            GameData gameData = new GameData();
            GameData* gameDataPtr = &gameData;
            gameDataPtr->coins = 12;
            gameDataPtr->isGameOver = false;

            int a = 5;
            PowerTwo(&a);
            Console.WriteLine("a: " + a);

            byte[] bytes = new byte[] { 1, 2, 3, 4, 5 };
            fixed(byte* bytePtr = bytes)
            {
                
            }

        }
    }

    public struct GameData
    {
        public int coins;
        public bool isGameOver;
    }

    public static unsafe void PowerTwo(int* value)
    {
        *value *= *value;
    }
}
