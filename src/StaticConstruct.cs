namespace src
{
    class StaticConstruct
    {
        public StaticConstruct()
        {
            Console.WriteLine("Constructor call");
        }

        static StaticConstruct()
        {
            Console.WriteLine("Static Constructor call");
        }

        public static void Foo()
        {
            Console.WriteLine("Method Foo call");
        }
    }
}