namespace DotNetDocker;

class Advanced {
    public static async Task Lessons()
    {
        //Reflection
        MyReflection.Testing();
        Console.WriteLine();

        //Function extensions
        MyExtensions.Testing();
        Console.WriteLine();

        //Static Constructor
        MyStaticConstructor.Testing();
        Console.WriteLine();

        //typeof
        MyTypeOf.Testing();
        Console.WriteLine();

        //nameof
        MyNameOf.Testing();
        Console.WriteLine();

        //sizeof, Marshal.SizeOf()
        MySyzeOf.Testing();
        Console.WriteLine();

        //default
        MyDefault.Testing();
        Console.WriteLine();

        //Expression- badied Members
        MyWrittingShort.Testing();
        Console.WriteLine();

        //recordsimutable classes for organise data
        MyRecords.Testing();
        Console.WriteLine();

        //Null conditional operators <?, ?.>
        MyNullConditionOperator.Testing();
        Console.WriteLine();

        //Null coalescing operators <??, ??=>
        MyNullCoalescingOperator.Testing();
        Console.WriteLine();

        //Ternary conditional operators
        MyTernaryOperator.Testing();
        Console.WriteLine();

        //Nullable < ?, Nullabel, Nullable<> >
        MyNullable.Testing();
        Console.WriteLine();

        //Span use for performance optimization
        MySpan.Testing();
        Console.WriteLine();

        //Betwise operators
        MyBetwiseOperator.Testing();
        Console.WriteLine();

        //Enum flags
        MyEnumFlags.Testing();
        Console.WriteLine();

        //Preprocessor Directives
        MyPreprocessorDirectives.Testing();
        Console.WriteLine();

        //ref, out, in
        MyRefOutIn.Testing();
        Console.WriteLine();

        //Data boxing
        MyDataBoxing.Testing();
        Console.WriteLine();

        //dynamic
        MyDynamic.Testing();
        Console.WriteLine();

        //Custom class indexer
        MyCustomClassIndexer.Testing();
        Console.WriteLine();

        //Attributes (just metadata)
        MyAttributes.Testing();
        Console.WriteLine();

        //Anonymous Types they are immutable data
        MyAnonymousTypes.Testing();
        Console.WriteLine();

        //Tuples
        MyTuples.Testing();
        Console.WriteLine();

        //using, IDisposable
        MyIDisposable.Testing();
        Console.WriteLine();

        //Override operators
        MyOverrideOperator.Testing();
        Console.WriteLine();

        //Linq
        MyLinq.Testing();
        Console.WriteLine();

        //WinForms
        // MyWinForms.Testing();
        // Console.WriteLine();

        //DLLImport, extern, WinAPI // windows specific
        // MyDllImports.Testing();
        // Console.WriteLine();

        //Assert Testing // Testing frameworks: MSTest, nUnit, xUnit
        MyAssertTesting.Testing();
        Console.WriteLine();

        //unsafe, Pointers
        MyUnsafe.Testing();
        Console.WriteLine();

        //async, await, task
        // await MyAsyncAwaitTask.Testing();
        Console.WriteLine();

        //Multithreading
        // MyMultithreading.Testing();
        Console.WriteLine();
    }
}
