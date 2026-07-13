using System;

namespace src {
    class Bot : Robot {
        public Bot() {}

        public Bot(string name, int weight, byte[] coordinates) : base(name, weight, coordinates) {
            
        }

        public override void printValues() {
            Console.WriteLine(this.Name + " weight: " + this.Weight + ". Coordinates: ");
            foreach(byte el in this.Coordinantes)
                Console.WriteLine(el);
        }
    }
}