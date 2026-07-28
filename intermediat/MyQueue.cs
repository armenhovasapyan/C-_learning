namespace DotNetDocker;

public class MyQueue
{
    public static void Testing()
    {
        Queue<string> queue = new Queue<string>();
        queue.Enqueue("Hello");
        queue.Enqueue("World");
        queue.Enqueue("!!!");

        Console.WriteLine(queue.Dequeue());
    }
}
