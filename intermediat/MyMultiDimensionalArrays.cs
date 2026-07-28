namespace DotNetDocker;

public class MyMultiDimensionalArrays
{
    public static void Testing()
    {
        int[,] numbers = new int[2, 3];
        Console.WriteLine(numbers.GetLength(0));
        Console.WriteLine(numbers.GetLength(1));
        Random random = new Random();
        for(int i = 0; i < numbers.GetLength(0); i++)
        {
            for(int j = 0; j < numbers.GetLength(1); j++)
            {
                numbers[i, j] = random.Next(1, 10);
            }
        }

        for(int i = 0; i < numbers.GetLength(0); i++)
        {
            for(int j = 0; j < numbers.GetLength(1); j++)
            {
                Console.WriteLine("{0}, {1}", i, j);
            }
        }
    }
}
