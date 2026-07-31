namespace DotNetDocker;

public class MyBetwiseOperator
{
    public static void Testing()
    {
        // 2(7) 2(6) 2(5) 2(4) 2(3) 2(2) 2(1) 2(0)
        // 128   64   32   16   8    4    2    1

        //  0    0    0    0    0    0    0    0
        //  0    0    0    0    0    0    0    1 == 0
        //  0    0    0    0    0    0    1    0 == 2
        //  0    0    0    0    0    0    1    1 == 3
        //  0    0    0    0    1    1    0    1 == 13

        //Betwise operators
        // AND  - &
        // OR   - |
        // XOR  - ^
        // NEG  - ~

        //  0    0    0    0    0    0    1    0 == 2
        //  0    0    0    0    0    0    1    1 == 3
        //Result
        // & 0   0.   0.   0.   0.   0.   1.   0 == 2
        int a = 2;
        int b = 3;
        Console.WriteLine("a & b = {0}", a & b);

        //  0    0    0    0    0    0    1    0 == 2
        //  0    0    0    0    0    0    1    1 == 3
        //Result
        // | 0   0.   0.   0.   0.   0.   1.   1 == 3
        Console.WriteLine("a | b = {0}", a | b);

        //  0    0    0    0    0    0    1    0 == 2
        //  0    0    0    0    0    0    1    1 == 3
        //Result
        // ^ 0   0.   0.   0.   0.   0.   0.   1 == 1
        Console.WriteLine("a ^ b = {0}", a ^ b);


        //  0    0    0    0    0    0    1    0 == 2
        //Result
        // ~ 1   1.   1.   1.   1.   1.   0.   1 == -3
        a = 2;
        Console.WriteLine("~a = {0}", ~a);

        Console.WriteLine("1 << 2 = {0}", 1 << 2);
        Console.WriteLine("8 >> 2 = {0}", 8 >> 2);


    }
}
