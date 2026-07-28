namespace DotNetDocker;

class Intermediat {
    public static void Lessons()
    {
        // Enums
        MyEnum.Testing();
        Console.WriteLine();

        // Properties
        MyClassProperties.Testing();
        Console.WriteLine();

        // Multi dimensional arrays
        MyMultiDimensionalArrays.Testing();
        Console.WriteLine();

        // Recursion
        MyRecursion.Testing();
        Console.WriteLine();

        // Dictionary    Key - Value type
        MyDictionary.Testing();
        Console.WriteLine();
        
        // Stack     First In Last Out(FILO)
        MyStack.Testing();
        Console.WriteLine();

        // Queue      First In First Out(FIFO)
        MyQueue.Testing();
        Console.WriteLine();

        //HashSet  unique
        MyHashSet.Testing();
        Console.WriteLine();

        //Same as List but already storted data
        SortedList<int, string> sortedList = new SortedList<int, string>();
        SortedSet<int> sortedSet = new SortedSet<int>();

        // MethodParams
        MyMethodParams.Testing();
        Console.WriteLine();

        // MethodDefaultParams();
        MyMethodOptionalParams.Testing();
        Console.WriteLine();

        // // public struct MyStruct{}
        // // public class MyClass{}
        // // public abstract class MyClass{}
        // // public sealed class MyClass{}

        // is / as / type casting (int)
        MyIsAsCasting.Testing();
        Console.WriteLine();

        // switch pattern matching
        MySwitchPattern.Testing();
        Console.WriteLine();

        //Delegates
        MyDelegate.Testing();
        Console.WriteLine();

        //Events
        MyEvents.Testing();
        Console.WriteLine();

        //Generics
        MyGenerics.Testing();
        Console.WriteLine();

        //ExceptionHandling
        MyErrorHandling.Testing();
        Console.WriteLine();

        //Singleton
        MySingleton.Testing();
        Console.WriteLine();
    }
}
