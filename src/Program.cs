using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace src {

    class Program {
        static void Main(string[] args) {
            /*
                Lesson 2
                output input from terminal
            */
            // inline comment
            /*
            * block comment
            */
            // Console.WriteLine("Hello World!");
            // Console.Write("Hello");
            // Console.ReadKey();
            // Console.Read();

            // string str = Console.ReadLine();


            /*
                Lesson 3
                Variable types
            */
            // // number variable types
            // byte    | Byte    | Syze = 1 | min = 0, max = 255 else will throw an error
            // sbyte   | SByte   | Syze = 1 | min = -128, max = 127 else will throw an error
            // short   | Int16   | Syze = 2 | min = -32.768, max = 32.767 else will throw an error
            // ushort  | UInt16  | Syze = 2 | min = 0, max = 65.535 else will throw an error
            // int     | Int32   | Syze = 4 | min = -2.147.483.648, max = 2.147.483.647
            // uint    | UInt32  | Syze = 4 | min = 0, max = 4.294.967.295
            // long    | Int64   | Syze = 8 | min = -9.223.372.036.854.775.808, max = 9.223.372.036.854.775.807
            // ulong   | UInt64  | Syze = 8 | min = 0, max = 18.446.744.073.709.551.615

            // float num = 4.5f | Single | Syze = 4 | min = -3.402823E+38, max = 3.402823E+38
            // double doublenumber = 5.324d | Double | Syze = 8 |
            // decimal | Descimal | Syze = 16 |  

            // number = 10;
            // // number = "5"; // Error int convert to string
            // Console.WriteLine("Variable: " + number + num + doublenumber);

            // // string variable type
            // string word = "sss"; //only with "
            // char symbol = 'a'; //one letter with single ' | Syze = 2  

            // Console.WriteLine("ss: " + word + num);

            // //boolean variable type
            // bool | Boolean | Syze = 1 | min = false, max = true 

            //object | Object
            //dynamic |  

            // int number_1 = 0, number_2 = 0;
            // number_1 = Convert.ToInt32(Console.ReadLine());
            // number_2 = Convert.ToInt32(Console.ReadLine());

            // Console.WriteLine(number_1 + " + " + number_2);


            /*
                Lesson 4
                Working with numbers
            */
            // const int num = 5;
            // Console.WriteLine(num);
            // float user_input;
            // // user_input = Convert.ToDouble(Console.ReadLine());
            // user_input = float.Parse(Console.ReadLine());


            // using System.Globalization;

            // NumberFormatInfo numberFormatInfo = new NumberFormatInfo(){
            //     NumberDecimalSeparator = "."
            // };

            // string str = "5.9";
            // double a = double.Parse(str, numberFormatInfo);

            // string str = "5 aaa";
            // int a;
            // bool isCorrect = int.TryParse(str, out a);
            // Console.WriteLine("Res: " + a + " is correct: " + isCorrect);

            // Console.WriteLine("Input: " + user_input);

            // Console.WriteLine(Math.PI);
            // Console.WriteLine(Math.E);
            // Console.WriteLine(Math.Abs(-10));
            // Console.WriteLine(Math.Ceiling(4.11f));
            // Console.WriteLine(Math.Floor(4.99f));
            // Console.WriteLine(Math.Round(4.46f));
            // Console.WriteLine(Math.Max(10, 5));
            // Console.WriteLine(Math.Min(10, 5));
            // Console.WriteLine(Math.Pow(5, 2));

            // Console.WriteLine("Enter radius of cicle");
            // double radius = Convert.ToDouble(Console.ReadLine());
            // double area = Math.PI * Math.Pow(radius, 2);
            // Console.WriteLine("Area of cicle with radius {0} equile {1}", radius, area);


            /*
                Lesson 4
                if, if else, else
            */
            // int a = 5;
            // string word = "Hello";
            // bool isHappy = false;

            // if(isHappy) {
            //     Console.WriteLine("Is Happy");
            // } else {
            //     Console.WriteLine("Is not Happy");
            // }

            // if(word == "Hello") {
            //     Console.WriteLine("String is Hello");
            // }

            // // && and operator
            // // || or operator
            // if(a == 5 && isHappy) {
            //     Console.WriteLine("Number is 5 and is Happy");
            // } else if (a < 5) {
            //     Console.WriteLine("Number is Less then 5");
            // } else if(a > 5) {
            //     Console.WriteLine("Number is Greater then 5");
            // } else {
            //     Console.WriteLine("Number is not 5");
            // }

            // Console.Write("Enter name: ");
            // string role = Console.ReadLine();

            // if(role == "Admin")
            // {
            //     Console.Write("Enter user name: ");
            //     string user_name = Console.ReadLine();
            //     Console.Write("Enter {0} age: ", user_name);
            //     short age = Convert.ToInt16(Console.ReadLine());
            //     if (age <=0 || age > 99) {
            //         Console.Write("Enter {0} age: ", user_name);
            //         age = Convert.ToInt16(Console.ReadLine());
            //     }

            //     if (age <=0 || age > 99) {
            //         Console.WriteLine("Error");
            //         age = 0;
            //     } else
            //         Console.WriteLine("User's age is {0}.", age);
            // } else
            //     Console.WriteLine("You are not Admin");


            /*
                Lesson 5
                Switch case
            */
            // short user_input = Convert.ToInt16(Console.ReadLine());

            // switch(user_input) {
            //     case 5:
            //         Console.WriteLine("Number is 5");
            //         break;
            //     case 10:
            //         Console.WriteLine("Number is 10");
            //         break;
            //     default:
            //         Console.WriteLine("Number is XX");
            // }


            /*
                Lesson 6
                Loops
            */
            // for (byte i = 0; i <=10; i++) {
            //     Console.WriteLine("Element {0}", i);
            // }

            // byte i = 0;
            // while(i < 10) {
            //     Console.WriteLine("Element {0}", i);
            //     i++;
            // }

            // byte j = 100;
            // do {
            //    Console.WriteLine("Element {0}", j);
            // } while(j < 10);

            // for(short i = 0; i <=10; i++) {
            //     if(i > 5)
            //         break;
            //     Console.WriteLine("Element {0}", i);
            // }

            // for(short i = 0; i <=10; i++) {
            //     if(i % 2 == 0)
            //         continue;
            //     Console.WriteLine("Element {0} is not odd", i);
            // }


            /*
                Lesson 6
                Array
            */
            // byte[] nums = new byte[5];
            // nums[0] = 1;
            // nums[1] = 10;
            // nums[2] = 100;
            // nums[3] = 21;
            // nums[4] = 91;

            // Console.WriteLine("El: {0}", nums[2]);

            // string[] words = new string[] {"John", "Bob", "Alex"};

            // words[1] = "Josh";

            // for(byte i = 0; i < words.Length; i++) {
            //     Console.WriteLine(words[i]);
            // }

            // short[] nums = new short[10];
            // short sum = 0;
            // Random random = new Random();
            
            // for(byte i = 0; i < nums.Length; i++) {
            //     nums[i] = Convert.ToInt16(random.Next(-15, 15));
            //     sum += nums[i];
            //     Console.WriteLine("El: {0}", nums[i]);
            // }
            // Console.WriteLine("Sum: {0}", sum);

            // char[,] symbols = new char[2, 3];
            // symbols[0, 0] = 'H';

            // Console.WriteLine(symbols[0, 0]);

            // int[,] nums = new int[,] {
            //     {4, 6, 7},
            //     {5, 7, 3},
            //     {3, 3, 2}
            // };

            // nums[1, 2] = 9;

            // for(byte i = 0; i < nums.GetLength(0); i++) {
            //     // Console.WriteLine("Parent: {0}", nums[i, 0]);
            //     for(byte j = 0; j < nums.GetLength(1); j++) {
            //         Console.Write($"{nums[i, j]} ");
            //         // Console.WriteLine("Chalid: {0}", nums[i, j]);
            //     }
            //     Console.WriteLine();
                
            // }


            /*
                Lesson 8
                Foreach
            */

            // short[] nums = {5,6,7,8,5,3,4};
            // short[,] numss =
            // {
            //     {5,6,7},
            //     {4,5,6},
            //     {1,2,3}
            // };

            // foreach(short el in nums)
            // {
            //     Console.WriteLine("El: {0}", el);
            // }

            // Console.WriteLine("---------");
            // foreach(short el in numss)
            // {
            //     Console.WriteLine("El: {0}", el);
            // }

            // List<int> numbers = new List<int>()
            // {
            //     4, 6, 7
            // };

            // numbers.Add(40);
            // numbers.Add(100);
            // numbers.Add(5);

            // numbers.Remove(100);
            // numbers.Remove(1000);
            // numbers.Sort();
            // numbers.Reverse();
            // // numbers.Clear();
            // // numbers.Clone();
            // // numbers.Exists();


            // foreach(int el in numbers)
            // {
            //     Console.WriteLine("El: {0}", el);
            // }


            /*
                Lesson 9
                Functions
            */
            // Print("Hello");
            // string words = "Hello world";
            // Print(words);
            // // Print();

            // // Sum(5, 6);

            // // int a = 5, b = 6;
            // // Sum(a, b);

            // int sum = Sum(5, 6);
            // Print(sum.ToString());

            // byte[] nums = {5,7,8,3,5};
            // byte res = Sum(nums);
            // Console.WriteLine("Result: " + res);


            /*
                Lesson 10
                Working with Files
            */
            // string word = "Hello";
            // word += " world";

            // Console.WriteLine("Length: " + word.Length);
            // word = String.Concat(word, '!');
            // Console.WriteLine("Res: " + word);

            // Console.WriteLine(String.Compare(word, "Hello world")); //result 1 not equile characters and not match, -1 greater than word characters and not equile, 0 equile
            // string people = "Alex,Bob,John";
            // string[] names = people.Split(new char[]{','});
            // foreach(string el in names)
            //     Console.WriteLine("Names: " + el);
            
            // people = String.Join(" ", names);
            // Console.WriteLine("People: " + people);

            // string word = "     Hello     ";
            // Console.WriteLine(word.Trim());
            // Console.WriteLine(word.Substring(2));
            // Console.WriteLine(word.Substring(0, word.Length  - 1));
            // Console.WriteLine(word.StartsWith(' '));
            // Console.WriteLine(word.ToLower());
            // Console.WriteLine(word.ToUpper());

            // Console.WriteLine("Enter Text: ");
            // string text = Console.ReadLine();
            // using(FileStream stream = new FileStream("info.txt", FileMode.OpenOrCreate)) {
            //     byte[] array = System.Text.Encoding.Default.GetBytes(text);
            //     // stream.Read();
            //     stream.Write(array, 0, array.Length);
            // }

            // using(FileStream stream1 = File.OpenRead("info.txt"))
            // {
            //     byte[] array = new byte[stream1.Length];
            //     stream1.Read(array, 0, array.Length);

            //     string textFromFile = System.Text.Encoding.Default.GetString(array);
            //     Console.WriteLine(textFromFile);
            // };


            /*
                Lesson 11
                try catch
            */

            // try {
            //     int num = Convert.ToInt32(Console.ReadLine());
            //     Console.WriteLine("Console: " + num);                
            // } catch(FormatException) {
            //     Console.WriteLine("Incorrect format");
            // }

            // try{
            //     int a, b, res;
            //     Console.Write("Enter number: ");
            //     a = Convert.ToInt32(Console.ReadLine());
            //     Console.Write("Enter another number: ");
            //     b = Convert.ToInt32(Console.ReadLine());
            //     res = a / b;
            //     Console.WriteLine("Result: " + res);
            // } catch(DivideByZeroException) {
            //     Console.WriteLine("Devide to zero");
            // } catch(FormatException) {
            //     Console.WriteLine("Incorrect format");
            // } finally {
                
            // }


            /*
                Lesson 12, 13
                OOP, Objects
            */
            // Robot bot = new Robot();
            // bot.setValues("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Robot killer = new Robot();
            // killer.setValues("Killer", 1000, new byte[]{0, 0, 10});
            // killer.printValues();

            /*
                Lesson 14
                constructor, static
            */
            // Robot bot = new Robot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Robot killer = new Robot();
            // killer.setValues("Killer", 1000, new byte[]{0, 0, 10});
            // killer.printValues();

            // Robot bot1 = new Robot("Bot");

            // // Robot.count = 5;
            // Robot.Print();


            /*
                Lesson 15
                this
            */
            // Robot bot = new Robot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Robot killer = new Robot();
            // killer.setValues("Killer", 1000, new byte[]{0, 0, 10});
            // killer.printValues();

            // Robot bot1 = new Robot("Bot");

            // Robot.Print();


            /*
                Lesson 15
                set/get accessors
            */
            // Robot bot = new Robot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Robot killer = new Robot();
            // killer.setValues("Killer", 1000, new byte[]{0, 0, 10});
            // killer.printValues();

            // Robot bot1 = new Robot("Bot");
            // bot1.Weight = -100;
            // // bot1.Width = 100;
            // Console.WriteLine(bot1.Weight);
            // // Console.WriteLine(bot1.Width);

            // Robot.Print();


            /*
                Lesson 17
                extend class
            */
            // Robot bot = new Robot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Killer killer = new Killer("Killer", 1000, new byte[]{0, 0, 10}, 100);
            // // killer.setValues("Killer", 1000, new byte[]{0, 0, 10});
            // // killer.Health = 100;
            // // killer.printValues();
            // killer.Lazer();

            // Robot bot1 = new Robot("Bot");
            // bot1.Weight = -100;
            // // bot1.Width = 100;
            // Console.WriteLine(bot1.Weight);
            // // Console.WriteLine(bot1.Width);

            // Robot.Print();

            /*
                Lesson 18
                is/as array
            */
            // List<Killer> robots = new List<Killer>();
            // robots.Add(new Killer("Alex", 400, new byte[]{0, 0, 0}, 100));
            // robots.Add(new Killer("Bob", 600, new byte[]{0, 0, 10}, 100));
            // robots.Add(new Killer("John", 800, new byte[]{10, 0, 10}, 100));
            // robots.Add(new Killer("Josh", 600, new byte[]{0, 50, 10}, 100));

            // Robot newRobot = null;
            // foreach(Robot obj in robots) {
            //     if(obj.Name == "John") {
            //         newRobot = obj as Robot;

            //     }
            //     // obj.Lazer();
            //     Console.WriteLine(obj is Robot);
            // }


            /*
                Lesson 19
                virtual methods
            */
            // Robot bot = new Robot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Killer killer = new Killer("Killer", 1000, new byte[]{0, 0, 10}, 100);
            // // killer.setValues("Killer", 1000, new byte[]{0, 0, 10});
            // // killer.Health = 100;
            // killer.printValues();
            // killer.Lazer();

            // Robot bot1 = new Robot("Bot");
            // bot1.Weight = -100;
            // // bot1.Width = 100;
            // Console.WriteLine(bot1.Weight);
            // // Console.WriteLine(bot1.Width);

            // Robot.Print();

            /*
                Lesson 20
                abstract class/methods
            */
            // Bot bot = new Bot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Killer killer = new Killer("Killer", 1000, new byte[]{0, 0, 10}, 100);
            // killer.printValues();
            // killer.Lazer();

            // Bot bot1 = new Bot();
            // bot1.Weight = -100;

            /*
                Lesson 21
                interface
            */
            // Bot bot = new Bot("Bot", 800, new byte[] {0, 0, 0});
            // bot.printValues();

            // Killer killer = new Killer("Killer", 1000, new byte[]{0, 0, 10}, 100);
            // killer.printValues();
            // killer.Lazer();

            // Bot bot1 = new Bot();
            // bot1.Weight = -100;


            /*
                Lesson 21
                peregruzka methodov
            */
            // Multiply(5, 6);
            // Multiply(5.0f, 6.0f);
            // Bot bot1 = new Bot();
            // bot1.setValues(-100);


            /*
                Lesson 22
                enums
            */
            // Killer killer = new Killer("Killer", 1000, new byte[]{0, 0, 10}, 100, Type.Enemy);
            // killer.printValues();
            // killer.Lazer();


            /*
                Lesson 24
                data structure
            */
            Book book = new Book();
            book.setValues("Title", "Author");
            book.printValues();
        }

        // public static void Multiply(int a, int b) {
        //     int res = a * b;
        //     Console.WriteLine("Result: " + res);
        // }

        // public static void Multiply(float a, float b) {
        //     float res = a * b;
        //     Console.WriteLine("Result: " + res);
        // }

        // public static byte Sum(byte[] digits)
        // {
        //     byte sum = 0;
        //     foreach(byte el in digits)
        //     {
        //         sum += el;
        //     }
        //     return sum;
        // }

        // public static void Print(string word)
        // {
        //     Console.WriteLine(word);
        // }

        // public static void Sum(int x, int y)
        // {
        //     int res = x + y;
        //     Print("Result: {0}", res);
        // }

        // public static int Sum(int x, int y)
        // {
        //     return x + y;
        // }
    }
}
