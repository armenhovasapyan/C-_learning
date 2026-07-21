namespace src {
    class MyClass
    {
        public const int a = 10;
        public readonly int b;
        public static readonly int c;

        static MyClass()
        {
            c = 100;
        }

        public MyClass(int b)
        {
            this.b = b;           
        }

        public void Foo()
        {
            
        }
    }
}