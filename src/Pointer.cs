namespace src
{
    class Pointer
    {
        private int x;

        public void SetX(int x)
        {
            if(x < 1)
            {
                this.x = 1;
                return;
            }

            if(x  > 5)
            {
                this.x = 5;
                return;
            }
            this.x = x;
        }

        public int GetX()
        {
            return x;
        }

        private int y;

        public int Y
        {
            set
            {
                y = value;    
            }

            get
            {
                return y;
            }
        }

        public int Z {get; private set;}

        public Pointer()
        {
        }

        // public Pointer(int x, int y, int z)
        // {
        //     X = x;
        //     Y = y;
        //     Z = z;
        // }

        public void Print()
        {
            Console.WriteLine($"Y: {Y}.");
        }
    }
}