namespace DotNetDocker;

public class MyStack
{
    public static void Testing()
    {
        Stack<string> stack = new Stack<string>();
        stack.Push("Hello");
        stack.Push("World");
        stack.Push("!!!");

        Console.WriteLine(stack.Pop());
    }
}
