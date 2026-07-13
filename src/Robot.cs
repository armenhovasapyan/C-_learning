using System;

namespace src {
    abstract class Robot: IRun, IJump {

        private static int count;

        private string name;

        private int weight;

        private byte[] coordinantes;

        protected string surname;

        public string Name {
            get {
                return this.name;
            }
            private set {}
        }

        public int Weight {
            get {
                Console.Write("Result: ");
                return this.weight;
            }
            set {
                if(value < 1)
                    this.weight = 1;
                else if(value > 5000)
                    this.weight = 5000;
                else
                    this.weight = value;
            }
        }

        public byte[] Coordinantes {
            get {
                return this.coordinantes;
            }
            private set {}
        }

        public int Width {private get; set;}

        public float speed { get; set; }

        public float y { get; set; }

        public Robot(string name, int weight, byte[] coordinates) {
            Console.WriteLine("canstructor called");
            this.setValues(name, weight, coordinates);
            count++;
        }


        public Robot(string name) {
            this.name = name;
            count++;
        }

        public Robot() {
            count++;
        }

        public void setValues(string name, int weight, byte[] coordinates) {
            this.name = name;
            this.weight = weight;
            this.coordinantes = coordinates;
        }

        public void setValues(string name, int weight) {
            this.name = name;
            this.weight = weight;
        }

        public void setValues(int weight) {
            this.weight = weight;
        }

        // public virtual void printValues()
        // {
        //     Console.WriteLine(this.name + " weight: " + this.weight + ". Coordinates: ");
        //     foreach(byte el in this.coordinantes)
        //         Console.WriteLine(el);
        // }

        public abstract void printValues();

        public static void Print() {
            Console.WriteLine("Object created count: " + count);
        }

        public void RobotRun() {
            Console.WriteLine("Robot is running");
        }

        public void Jump() {
            Console.WriteLine("Robot can jump");
        }
    }
}