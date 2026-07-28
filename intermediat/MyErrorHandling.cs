namespace DotNetDocker;

public class MyErrorHandling
{
    public static void Testing()
    {
        Console.WriteLine("Hello ErrorHandling class");
        try
        {
            // int a = 10;
            // int b = a / 0;
            Player.MyCustomError();

            Console.WriteLine("Try output after error, will not work!!!");
        }
         catch(DivideByZeroException)
        {
            Console.WriteLine("DivideByZeroException");
        } 
        // catch(MyCustomException)
        // {
        //     Console.WriteLine("MyCustomException");
        // } 
        catch(Exception ex) when (ex is DivideByZeroException)
        {
            // Console.WriteLine(ex.Message + " " + ex.StackTrace);
            return;
            // throw; rethrow same exception
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message + " " + ex.StackTrace);
            // return;
            // throw; rethrow same exception
        }
         finally
        {
            Console.WriteLine("Finally");
        }
        Console.WriteLine("We are here!!!");
    }

    public class MyCustomException : Exception{
        
    }

    public class Player
    {


        public static void MyCustomError()
        {
            throw new MyCustomException();
        }
    }
}
