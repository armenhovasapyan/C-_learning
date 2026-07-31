namespace DotNetDocker;

public class MyDefault
{
    public static void Testing()
    {
        Console.WriteLine("Int type default value is: {0}", default(int));
        Console.WriteLine("Bool type default value is: {0}", default(bool));
        Console.WriteLine("String type default value is: {0}", default(string));
        Console.WriteLine("Struct type default value is: {0}", default(TestingStruct));
        Console.WriteLine("Object type default value is: {0}", default(TestingClass));
        
        Console.WriteLine();
        Console.WriteLine("Int type default value is: {0}", new Box<int>().GetDefaultValue());
        Console.WriteLine("String type default value is: {0}", new Box<string>().GetDefaultValue());
        Console.WriteLine("Bool type default value is: {0}", new Box<bool>().GetDefaultValue());
        Console.WriteLine("Object type default value is: {0}", new Box<TestingClass>().GetDefaultValue());
    }
    public struct TestingStruct {}

    public class TestingClass {}

    public class Box<T>
    {
        public T GetDefaultValue()
        {
            return default(T);
        }
    }
}
