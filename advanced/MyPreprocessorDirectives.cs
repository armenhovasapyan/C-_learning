#define TESTING

namespace DotNetDocker;

public class MyPreprocessorDirectives
{
    public static void Testing()
    {
        Console.WriteLine("Hello");
        
        #if Testing
        Console.WriteLine("Testing");
        #elif TESTING2
        Console.WriteLine("TESTING2");
        #else
        Console.WriteLine("Else");
        #endif


        #pragma warning disable 0168
        int i;
        #pragma warning restore


        // defaults
        //#if DEBUG
        //#if RELEASE
        //...

        // #if
        // #region FUNCTIONS
        // #error
        // #worning

        // #pragma warning disable
        // #pragma warning disable 0168

        // #pragma warning restore
    }
}
