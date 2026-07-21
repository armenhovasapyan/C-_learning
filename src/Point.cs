namespace src {
    class Point2D {
        public int X { get; set; }
        public int Y { get; set; }

        public Point2D(int x, int y) {
            X = x;
            Y = y;
            Console.WriteLine("Called construct for class Point2D.");
        }

        public void Print2D() {
            Console.WriteLine("X:\t" + X);
            Console.WriteLine("Y:\t" + Y);
        }
    }

    class Point3D : Point2D {
        public int Z { get; set; }

        public Point3D(int x, int y, int z): base(x, y) {
            Z = z;
            Console.WriteLine("Called construct for class Point3D.");
        }

        public void Print3D() {
            Print2D();
            Console.WriteLine("Z:\t" + Z);
        }
    }
}