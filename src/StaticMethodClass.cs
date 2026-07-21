namespace src
{
    class StaticMethodClass
    {
        public static int a; 

        private static int b;

        public static int C { get; set; }

        public static int d;

        public static int D
        {
            get { return d; }
            set { d = value; }
        }

        private static int counter;

        public static int Counter
        {
            get { return counter; }
            private set { counter = value; }
        }

        public int ObjectsCount
        {
            get { return counter; }
        }

        public StaticMethodClass()
        {
            Counter++;
        }

        public static int GetCounter()
        {
            return counter;
        }

        public int GetObjectsCount()
        {
            return counter;
        }
        
        public void SetB(int b)
        {
            StaticMethodClass.b = b;
        }

        public void PrintB()
        {
            Console.WriteLine(b);
        }

        public static void Foo()
        {
            a = 5;
            Console.WriteLine("Method Foo called.");
            Console.WriteLine("static property a: " + a);
        }

        public void Bar()
        {
            Foo();
            Console.WriteLine("Method Bar called.");
            Console.WriteLine("static property a: " + a);
        }


    }
}