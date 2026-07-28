namespace DotNetDocker;

public class MyDelegate
{
    private delegate void AttackDelegate();
    
    private delegate int MyTestDelegate(string str);

    private static AttackDelegate attackDelegate;

    private static Action myAction; // same as  -  private delegate void AttackDelegate();

    private static Action<int> myGenericAction; // same as  -  private delegate void MyDelegate(int number);

    private static Func<int> myGenericFunc; // only int out

    private static Func<int, int> myGenericFunc2; // in int and int out

    public static void Testing()
    {
        attackDelegate = MeleeAttack;
        attackDelegate();
        Console.WriteLine();


        MyTestDelegate myDelegate = MyTestingDelegate;
        myDelegate("hello");
        Console.WriteLine();


        myAction = MeleeAttack;
        myAction();
        Console.WriteLine();


        myGenericAction = MyActionDelegate;
        myGenericAction(1);
        Console.WriteLine();


        myGenericFunc = funcDelegate;
        myGenericFunc();
        Console.WriteLine();


        myGenericFunc2 = funcDelegate2;
        myGenericFunc2(10);
        Console.WriteLine();


        Action myLambdaAction = () =>
        {
            Console.WriteLine("Hello from lambda/anonimuze funcion");
        };
        myLambdaAction();
        Console.WriteLine();


        Action<int> myLambdaAction1 = (int num) =>
        {
            Console.WriteLine("Hello from lambda/anonimuze funcion 2");
        };
        myLambdaAction1(1);
        Console.WriteLine();

        Func<int, bool> myLambdaAction2 = (int num) =>
        {
            Console.WriteLine("Hello from lambda/anonimuze funcion 3");
            return true;
        };
        if (myLambdaAction2(1))
        {
            Console.WriteLine("Hello");
        }
        Console.WriteLine();

        Func<int, bool> myLambdaAction3 = (int num) => true; // shoret where one line

        Action customDelegate = MeleeAttack;
        customDelegate += MeleeAttack1;
        customDelegate();
        Console.WriteLine();
        
        customDelegate -= MeleeAttack1;
        customDelegate();
        Console.WriteLine();
    }

    private static void MeleeAttack()
    {
        Console.WriteLine("Hello from MeleeAttack delegate");
    }

    private static int MyTestingDelegate(string str)
    {
        Console.WriteLine("Hello from MyTestingDelegate delegate");
        return 20;
    }

    private static void MyActionDelegate(int number)
    {
        
    }

    private static int funcDelegate()
    {
        return 1;
    }

    private static int funcDelegate2(int number)
    {
        return number;
    }

    private static void MeleeAttack1()
    {
        Console.WriteLine("Hello from MeleeAttack delegate 1");
    }
}
