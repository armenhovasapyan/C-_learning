namespace src {
    interface IPoint {
        void Foo();
    }

    class ClassPoint : IPoint {
        public int X { get; set; }
        public int Y { get; set; }

        //construct without params
        public ClassPoint() {
            
        }

        //construct with params
        public ClassPoint(int x, int y) {
            
        }

        //fanalizer - destruct
        ~ClassPoint() {
            
        }

        public void Foo() {
            
        }

        public void Print() {
            Console.WriteLine($"X: {X} \t, Y: {Y}");
        }
    }

    struct StructPoint : IPoint {
        public int X { get; set; }
        
        public int Y { get; set; }

        //construct with params
        public StructPoint(int x, int y) {
            
        }

        public void Foo() {
            
        }

        public void Print() {
            Console.WriteLine($"X: {X} \t, Y: {Y}");
        }
    }

    class ClassVSStruct {
        public static void Foo(ClassPoint classPoint) {
            classPoint.X++;
            classPoint.Y++;
        }

        public static void Bar(StructPoint structPoint) {
            structPoint.X++;
            structPoint.Y++;
        }
    }

}