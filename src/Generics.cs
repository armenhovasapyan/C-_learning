namespace src {
    class Generics {
        public Generics() {
            int a1 = 10;
            int b = 100;
            Foo(ref a1, ref b);
            Console.WriteLine($"A: {a1}, B: {b}");
            Console.WriteLine();

            string x = "Hello";
            string y = "World";
            Foo(ref x, ref y);
            Console.WriteLine($"X: {x}, Y: {y}");
            Console.WriteLine();

            int res = Bar<int>();
            Console.WriteLine($"Res: {res}");


            // List<int> list = new List<int>();
            // list.Add(2);
            // list.Add(3);
            // Console.WriteLine(list[0]);
            // list[0] = 5;

            // ArrayList list = new ArrayList();
            // list.Add(2);
            // list.Add("Hello");
        }

        private void Foo<T>(ref T a, ref T b) {
            T temp = a;
            a = b;
            b = temp; 
        }

        private T Bar<T>() {
            return default(T);
        }
    }
}