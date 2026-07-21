using custome_extention;

namespace src {

    class Program {
        static void Main(string[] args) {
            // Console.Write("Enter first number: ");
            // float a = Convert.ToInt16(Console.ReadLine());

            // Console.Write("Enter second number: ");
            // int b = Convert.ToInt16(Console.ReadLine());

            // float res = (a + b) / 2;
            // Console.WriteLine("Result: " + res);


            // Console.Write("Enter first number: ");
            // int a = Convert.ToInt16(Console.ReadLine());

            // Console.Write("Enter second number: ");
            // int b = Convert.ToInt16(Console.ReadLine());

            // Console.Write("Enter third number: ");
            // int c = Convert.ToInt16(Console.ReadLine());

            // int sum = a + b + c;
            // int res1 = a * b * c;
            // Console.WriteLine("Sum: " + sum + " , *: " + res1);

            // string currency = "USD";
            // int rate = 400;
            // Console.Write("Enter amount for converting USD: ");
            // float a = Convert.ToInt16(Console.ReadLine());
            // float res = a / rate;
            // Console.WriteLine("Result: " + res + currency);

            // int a;
            // a = int.Parse(Console.ReadLine());

            // if(a % 2 == 0) {
            //     Console.WriteLine("Even number");
            // } else {
            //     Console.WriteLine("Odd number");
            // }


            // Console.Write("Enter first number: ");
            // double a = double.Parse(Console.ReadLine());

            // Console.Write("Enter second number: ");
            // double b = double.Parse(Console.ReadLine());

            // Console.Write("Enter operator: ");
            // string c = Console.ReadLine();

            // double res = 0;
            // if(c == "+") {
            //     res = a + b;
            // } else if(c == "-") {
            //     res = a - b;
            // } else if(c == "*") {
            //     res = a * b;
            // } else if(c == "/") {
            //     res = a / b;
            // }

            // Console.WriteLine("Res: " + res);

            // Console.Write("Enter heigh: ");
            // int height = int.Parse(Console.ReadLine());

            // for(int i = 0; i < height; i++)
            // {
            //     for(int j = 0; j <= i; j++)
            //     {
            //         Console.Write("#");   
            //     }
            //     Console.WriteLine();
            // }

            // Console.WriteLine();
            // Console.WriteLine();

            // for(int i = 0; i < height; i++)
            // {
            //     for(int j = height; j > i; j--)
            //     {
            //         Console.Write("#");   
            //     }
            //     Console.WriteLine();
            // }

            // Console.WriteLine();
            // Console.WriteLine();

            // for(int i = height; i > 0; i--)
            // {
            //     for(int j = 0; j < height; j++)
            //     {
            //         if(i <= j + 1)
            //         {
            //         Console.Write("#");   
            //         } else
            //         {
            //             Console.Write("1");
            //         }
            //     }
            //     Console.WriteLine();
            // }
            
            // Console.WriteLine();
            // Console.WriteLine();

            // for(int i = 0; i < height; i++)
            // {
            //     for(int j = 0; j < height; j++)
            //     {
            //         if(j >= i)
            //         {
            //             Console.Write("#");   
            //         } else
            //         {
            //             Console.Write("1");
            //         }
            //     }
            //     Console.WriteLine();
            // }

            // int[] arr = new int[5];
            // int[] arr1 = new int[5] { 5, 6, 7, 8, 9 };
            // int[] arr2 = new [] { 5, 6, 7, 9 };
            // int[] arr3 = { 5, 6, 7, 8, 9 };
            // int[] arr4 = Enumerable.Repeat(5, 10).ToArray();
            // int[] arr5 = Enumerable.Range(4, 5).ToArray();

            // for (int i = 0; i < arr3.Length; i++)
            // {
            //     Console.WriteLine("Data: " + arr3[i]);
            // }

            // Console.Write("Enter array length: ");
            // int arrCount = int.Parse(Console.ReadLine());
            // int[] arr = new int[arrCount];
            // int[] revArr = new int[arrCount];
            // int smallNumber = arr[arr.Length - 1];
            // int oddSum = 0;
            // for(int i = 0, j = revArr.Length - 1; i < arr.Length; i++, j--) {
            //     Console.Write("Enter number: ");
            //     string? input = Console.ReadLine();
            //     if(input == "exit") {
            //         break;
            //     } else if (input == null) {
            //         continue;
            //     }
            //     int num = int.Parse(input);
            //     arr[i] = num;
                
            //     if(i == 0) {
            //         smallNumber = num;
            //     } else if (num < smallNumber) {
            //         smallNumber = num;
            //     }

            //     if(num % 2 == 0) {
            //         oddSum += num;
            //     }

            //     revArr[j] = num;
                
            //     Console.WriteLine("Index: " + i + " , number: " + num);
            // }

            
            
            // for(int i = 0; i < revArr.Length; i++) {
            //     Console.WriteLine(revArr[i]);
            // }

            // Console.WriteLine("Sum odd numbers: " + oddSum);
            // Console.WriteLine("Small number is: " + smallNumber);

            // int[] myArray = { 1, 2, 3, 4, 5, 6, 2, 5, 6, 1 };
            // Console.WriteLine("Min: " + myArray.Min());
            // Console.WriteLine("Max: " + myArray.Max());
            // Console.WriteLine("Sum: " + myArray.Sum());
            // Console.WriteLine("Odd sum: " + myArray.Where(i => i % 2 == 0).Sum());
            // Console.WriteLine("Even min number: " + myArray.Where(i => i % 2 != 0).Min());
            // Console.WriteLine("Numbers less then 70: " + myArray.Where(i => i < 70).ToArray());
            // Console.WriteLine(" " + myArray.Where(i => i < 70).First());
            // Console.WriteLine(" " + myArray.Where(i => i < 70).FirstOrDefault());

            // // only unique numbers from array
            // int[] unique = myArray.Distinct().ToArray();
            // foreach(int el in unique) {
            //     Console.WriteLine("El: " + el);
            // }

            // // sort array
            // // int[] sort = myArray.OrderBy(i => i).ToArray();
            // int[] sort = myArray.OrderByDescending(i => i).ToArray();
            // foreach(int el in sort) {
            //     Console.WriteLine("Sort el: " + el);
            // }

            // Array.Sort(myArray);
            // int res = Array.Find(myArray, i => i < 70);
            // int resL = Array.FindLast(myArray, i => i < 70);
            // int[] resA = Array.FindAll(myArray, i => i < 70);
            // int resI = Array.FindIndex(myArray, i => i == 70);
            // int resIL = Array.FindLastIndex(myArray, i => i == 70);
            // Array.Reverse(myArray);

            // int[] myArray = { 2, 10, 5, 6, 7 };

            // Console.WriteLine(myArray[^1]); // get last element previouse arr.Length - 1
            // Console.WriteLine(myArray[^2]); // previouse arr.Length - 2

            // int[] myArray2 = myArray[1..4]; // crate new array by arr key 1 to 4
            // int[] myArray3 = myArray[..4]; // crate new array by arr started from key 0 until key 4
            // int[] myArray4 = myArray[2..]; // crate new array by arr started key 2
            // Index myIndex = ^2;
            // Index myIndex1 = new Index(3, true);

            // Console.WriteLine(myArray[myIndex]);
            // Console.WriteLine($"value: {myIndex.Value} isFromEnd: {myIndex.IsFromEnd}");


            // Range myRange = 1..4;
            // Range myRange1 = new Range(1, 4);
            // int[] arr = myArray[myRange];
            // foreach(int el in arr) {
            //     Console.WriteLine("El: " + el);
            // }

            // string str = "Hello World !!!! :)";
            // Console.WriteLine(str[^2..]);
            // Console.WriteLine(str[6..11]);

            // int[,] nums = new int[3, 5];
            // int[,] nums2 = new int[,]
            // {
            //     {1,2,3,4,5},
            //     {1,2,3,4,5},
            //     {1,2,3,4,5}
            // };
            // int[,] nums3 =
            // {
            //     {1,2,3,4,5},
            //     {1,2,3,4,5},
            //     {1,2,3,4,5}
            // };

            // nums[0,2] = 30;
            // Console.WriteLine(nums[0,2]);

            // foreach(var item in nums3) {
            //     Console.WriteLine("Item: " + item);
            // }

            // Console.WriteLine(nums.Rank); // get array rank
            // Console.WriteLine(nums.GetLength(0)); // get row length
            // Console.WriteLine(nums.GetLength(1)); // get column length

            // int height = nums3.GetLength(0);
            // int width = nums3.GetLength(1);

            // for(int y = 0; y < height; y++) {
            //     for(int x = 0; x < width; x++) {
            //         Console.Write(nums3[y, x] + "\t");
            //     }
            //     Console.WriteLine();
            // }

            // Console.Write("Heigh of array: ");
            // int heigh = int.Parse(Console.ReadLine());

            // Console.Write("Width of array: ");
            // int width = int.Parse(Console.ReadLine());

            // int[,] nums = new int[heigh, width];

            // Random random = new Random();
            // for(int y = 0; y < heigh; y++) {
            //     for(int x = 0; x < width; x++) {
            //         nums[y, x] = random.Next(100);
            //     }
            // }

            // for(int y = 0; y < heigh; y++) {
            //     for(int x = 0; x < width; x++) {
            //         Console.Write(nums[y, x] + "\t");
            //     }
            //     Console.WriteLine();
            // }

            // int[][] arr = new int[3][];
            // int[,] arr2 = new int[10, 5];

            // int arrRank = arr.Rank;
            // int arr2Rank = arr2.Rank;

            // int arrLength = arr.Length;
            // int arr2Length = arr2.Length;

            // Console.WriteLine("arr variable rank: " + arrRank);
            // Console.WriteLine("arr2 variable rank: " + arr2Rank);

            // Console.WriteLine("arr variable length: " + arrLength);
            // Console.WriteLine("arr2 variable length: " + arr2Length);

            // int[][] arr3 = new int[3][];
            // arr3[0] = new int[5];
            // arr3[1] = new int[2];
            // arr3[2] = new int[10];
            
            // // arr[0][3] = 51;
            // // Console.WriteLine(arr[0][3]);
            // Random random = new Random();
            // for(int i = 0; i < arr3.Length; i++) {
            //     for(int j = 0; j < arr3[i].Length; j++) {
            //         arr3[i][j] =  random.Next(100);
            //     }
            // }

            // for(int i = 0; i < arr3.Length; i++) {
            //     for(int j = 0; j < arr3[i].Length; j++) {
            //         Console.Write(arr3[i][j] + "\t");
            //     }
            //     Console.WriteLine();
            // }

            // int[,,] nums = new int[4, 3, 5];
            // int[,,] nums =
            // {
            //     {
            //         {1,2,3},
            //         {3,2,1},
            //         {1,2,3},
            //     },
            //     {
            //         {1,2,3},
            //         {3,2,1},
            //         {1,2,3},
            //     },
            //     {
            //         {1,2,3},
            //         {3,2,1},
            //         {1,2,3},
            //     }
            // };

            // int z = nums.GetLength(0);
            // int y = nums.GetLength(1);
            // int x = nums.GetLength(2);

            // Random random = new Random();
            
            // for(int i = 0; i < z; i++) {
            //     for(int j = 0; j < y; j++) {
            //         for(int k = 0; k < x; k++) {
            //             nums[i, j, k] = random.Next(100);
            //         }
            //         Console.WriteLine();
            //     }
            //     Console.WriteLine();    
            // }
            
            // for(int i = 0; i < z; i++) {
            //     for(int j = 0; j < y; j++) {
            //         for(int k = 0; k < x; k++) {
            //             Console.Write(nums[i, j, k] + "\t");
            //         }
            //         Console.WriteLine();
            //     }
            //     Console.WriteLine();    
            // }

            // int [] arr = GetArray();

            // arr ??= new int[0];

            // Console.WriteLine("array length is: " + arr.Length);
            // Console.WriteLine("array length is: " + (arr?.Sum() ?? 0));
            
            // int a = 2;
            // Foo(ref a);
            // Console.WriteLine(a);


            // int[] arr = { 1, 5, 9 };
            // ref int b = ref arr[0];
            // b = -5;
            // PrintLoop(arr);

            // Console.WriteLine();
            // // int[] arr = {1,5,9};
            // ref int bb = ref Fooo(arr);
            // bb = -15;
            // PrintLoop(arr);


            // int[] nums = { 1, 2, 3 };

            // Array.Resize(ref nums, 10);
            // Resize(ref nums, 10);
            // PrintLoop(nums);

            // Append(ref nums, 20);
            // PrintLoop(nums);
            // Console.WriteLine();

            // Prepend(ref nums, 50);
            // PrintLoop(nums);
            // Console.WriteLine();
            
            // AppendByIndex(ref nums, 30, 3);
            // PrintLoop(nums);
            // Console.WriteLine();


            // DeleteByIndex(ref nums, 1);
            // PrintLoop(nums);
            // Console.WriteLine();

            // DeleteFirst(ref nums);
            // PrintLoop(nums);
            // Console.WriteLine();

            // DeleteLast(ref nums);
            // PrintLoop(nums);
            // Console.WriteLine();

            // ref equal to out but out guaranty that variable will be assigned
            // Bar(out int a);
            // Console.WriteLine(a);

            // same as ref but readonly mode
            // int a = 5;
            // Foo(a);


            // int res = Sum(5, 4, 3);
            // Console.WriteLine(res);

            // int[] arr = {1,2,3,4,5};
            // recursion1(arr);
            // Console.WriteLine();

            // recursion2(arr);
            // Console.WriteLine();

            // int number = 561;
            // recursion3(number, 0, 0);
            // Console.WriteLine();

            // Student s = new Student(firstName: "firstName", lastName: "lastName", new DateTime(2020, 10, 5), "group");
            // Student s2 = new Student(s);
            // s2.SetDOB(new DateTime(2022, 10, 10));
            // s.Print();
            // s2.Print();

            // Pointer pointer = new Pointer();
            
            // pointer.SetX(10);
            // Console.WriteLine(pointer.GetX());

            // pointer.Y = 10;
            // Console.WriteLine(pointer.Y);

            // pointer.Z = 100;
            // Console.WriteLine(pointer.Z);

            // StaticMethodClass sc1 = new StaticMethodClass();
            // Console.WriteLine("Counter 1: " + sc1.ObjectsCount);
            // StaticMethodClass sc2 = new StaticMethodClass();
            // Console.WriteLine("Counter 2: " + sc2.GetObjectsCount());
            // StaticMethodClass sc3 = new StaticMethodClass();
            // Console.WriteLine(StaticMethodClass.a);
            // sc1.SetB(5);
            // sc3.PrintB();

            // sc3.Bar();

            // // StaticMethodClass.Counter = 100;
            // Console.WriteLine("Counter 3: " + StaticMethodClass.Counter);


            // StaticConstruct.Foo();

            // new StaticConstruct();
            // new StaticConstruct();
            // new StaticConstruct();
            
            // DbRepository repository = new DbRepository();
            // repository.GetData();

            // StaticClass.Foo();

            // DateTime currentDate = DateTime.Now;
            // currentDate.Print();

            // Console.WriteLine(currentDate.IsDayOfWeek(DayOfWeek.Monday));

            // PartialClass partial = new PartialClass("FirstName", "LastName");
            // partial.PrintFullName();

            // Cat cat = new Cat();
            // cat.Name = "cat name";
            // cat.age = 1;

            // Cat cat1 = new Cat
            // {
            //     Name = "cat name",
            //     Age = 1
            // };

            // Person person = new Person();
            // person.FirstName = "Person first name";
            // person.LastName = "Person last name";
            // person.PrintName();

            // Students student = new Students();
            // student.FirstName = "Student first ame";
            // student.PrintName();
            // student.Learn();

            // Person p = new Student { FirstName = "Person first name", LastName = "Person last name" };

            // Point3D point3D = new Point3D(1, 2, 3);
            // point3D.Print3D();

            // object obj = new Pointer{ Y = 6};
            // // object obj = "hello";
            // AsChecking(obj);
            // IsChecking(obj);

            // Persons persons = new Persons();
            // persons.Drive(new SportCars());

            // Players players = new Players();
            // Weapon[] weapons = { new Gun(), new LaserGun(), new Bow() };
            // foreach(var item in weapons) {
            //     players.CheckInfo(item);
            //     players.Fire(item);
            //     Console.WriteLine();
            // }

            // IDataProcessor dataProcessor = new ConsoleDataProcessor();
            // dataProcessor.ProcessData(new DbDataProvider());
            // dataProcessor.ProcessData(new FileDataProvider());
            // dataProcessor.ProcessData(new ApiDataProvider());
            
            // Playerss players = new Playerss();
            // Weapons[] weapons = { new Guns(), new LaserGuns(), new Bows() };
            // foreach(var item in weapons) {
            //     players.CheckInfo(item);
            //     players.Fire(item);
            //     Console.WriteLine();
            // }

            // AB ab = new AB();
            // ab.Action();
            // Console.WriteLine();

            // C.Foo(ab);
            // C.Bar(ab);
            // Console.WriteLine();

            // BA ba = new BA();
            // C.Foo(ba);
            // C.Bar(ba);
            // Console.WriteLine();

            // IA ia = ba;
            // ia.Action();
            // Console.WriteLine();

            // ((IA) ba).Action(); 
            // ((IB) ba).Action();
            // Console.WriteLine();

            // object obj = new object();
            // // ((IA) obj).Action(); //error
            // // if(obj is IA var) {
            // //     var.Action();
            // // }

            // if(ba is IA var) {
            //     var.Action();
            // }



            // ClassPoint classPoint = new ClassPoint();
            // StructPoint structPoint = new StructPoint();

            // ClassVSStruct.Foo(classPoint);
            // Console.WriteLine("class X: " + classPoint.X);
            // Console.WriteLine("class Y: " + classPoint.Y);
            // ClassVSStruct.Bar(structPoint);
            // Console.WriteLine("struct X: " + structPoint.X);
            // Console.WriteLine("struct Y: " + structPoint.Y);

            // ClassPoint classPoint1 = new ClassPoint{ X = 1, Y = 3};
            // ClassPoint classPoint2 = new ClassPoint{ X = 1, Y = 3};
            // bool classEquals = classPoint1.Equals(classPoint2);
            // Console.WriteLine("class equals: " + classEquals);
            
            // StructPoint structPoint1 = new StructPoint{ X = 1, Y = 3};
            // StructPoint structPoint2 = new StructPoint{ X = 1, Y = 3};
            // bool structEquals = structPoint1.Equals(structPoint2);
            // Console.WriteLine("struct equiles: " + structEquals);


            // int a = 1;
            // object b = a; //boxing
            // int c = (int) b; //unboxing


            Generics generics = new Generics();
            
        }

        // static void AsChecking(object obj) {
        //     Pointer pointer = obj as Pointer;
        //     pointer?.Print();
        // }

        // static void IsChecking(object obj) {
        //     if(obj is Pointer pointer)
        //     {
        //         pointer.Print();
        //     }
        // }

        // static void recursion3(int num, int index = 0, int sum = 0)
        // {
        //     string str = Convert.ToString(num);
        //     if (index < str.Length) {
        //         char letter = str[index];
        //         recursion3(num, index + 1, sum + int.Parse(letter.ToString()));
        //     } else {
        //         Console.WriteLine(sum);
        //     }
        // }

        // static void recursion2(int[] arr, int index = 0, int sum = 0)
        // {
        //     if (index < arr.Length) {
        //         recursion2(arr, index + 1, sum + arr[index]);
        //     } else {
        //         Console.WriteLine(sum);                
        //     }
        // }

        // static void recursion1(int[] arr, int index = 0)
        // {
        //     if (index < arr.Length) {
        //         Console.WriteLine(arr[index]);
        //         recursion1(arr, index + 1);
        //     }
            
        // }

        // static int Sum(params int[] parametrs)
        // {
        //     int result = 0;
        //     for(int i = 0; i < parametrs.Length; i++)
        //     {
        //         result += parametrs[i];
        //     }

        //     return result;
        // }

        // static void Foo(in int value)
        // {
        //     value = 5;
        // }

        // static void Bar(out int a)
        // {
        //     a = 10;
        // }

        // static void DeleteByIndex(ref int[] arr, int index)
        // {
        //     int[] newArr = new int[arr.Length - 1];
        //     for(int i = 0, j = 0; i < arr.Length; i++)
        //     {
        //         if(index == i) {
        //             continue;
        //         }
                
        //         newArr[j] = arr[i];
        //         j++;
        //     }
        //     arr = newArr;
        // }

        // static void DeleteFirst(ref int[] arr)
        // {
        //     DeleteByIndex(ref arr, 0);
        // }

        // static void DeleteLast(ref int[] arr)
        // {
        //     DeleteByIndex(ref arr, arr.Length - 1);
        // }

        // static void Append<T>(ref T[] arr, T data)
        // {
        //     T[] newArr = new T[arr.Length + 1];
        //     newArr[0] = data;
        //     for(int i = 0; i < arr.Length; i++)
        //     {
        //         newArr[i + 1] = arr[i];
        //     }
        //     arr = newArr;
        // }

        // static void Prepend<T>(ref T[] arr, T data)
        // {
        //     T[] newArr = new T[arr.Length + 1];
            
        //     for(int i = 0; i < arr.Length; i++)
        //     {
        //         newArr[i] = arr[i];
        //     }
        //     newArr[arr.Length] = data;
        //     arr = newArr;
        // }


        // static void AppendByIndex<T>(ref T[] arr, T data, int index)
        // {
        //     T[] newArr = new T[arr.Length + 1];
            
        //     for(int i = 0; i < newArr.Length; i++)
        //     {
        //         if (i == index) {
        //             newArr[i] = data;    
        //         } else if (i == 0) {
        //             newArr[i] = arr[i];
        //         } else {
        //             newArr[i] = arr[i - 1];
        //         }
        //     }
        //     arr = newArr;
        // }

        // static void Resize<T>(ref T[] arr, int count)
        // {
        //     T[] newArr = new T[count];
            
        //     for(int i = 0; i < arr.Length && i < arr.Length; i++)
        //     {
        //         newArr[i] = arr[i];
        //     }
            
        //     arr = newArr;
        // }

        // static ref int Fooo(int[] nums)
        // {
        //     return ref nums[1];
        // }

        // static void Foo(ref int a)
        // {
        //     a = -5;
        // }

        // static int[] GetArray() {
        //     int[] arr = null;
        //     return arr;
        // }

        static void PrintLoop(int [] nums)
        {
            for(int i = 0; i < nums.Length; i++)
            {
                Console.WriteLine("Nums: " + nums[i]);
            }
            
        }
    }
}
