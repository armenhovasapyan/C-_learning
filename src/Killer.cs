using System;

namespace src {
    enum Type {
        Enemy, Hero, Traitor
    }

    class Killer : Robot {

        public int Health { get; set; }

        public Type type;

        public Killer() {}

        public Killer(string name, int weight, byte[] coordinates, int health, Type type) : base(name, weight, coordinates) {
            this.Health = health;
            this.type = type;
        }

        public void Lazer() {
            Console.WriteLine("Laser shooting");
            this.surname = "Doe";
        }

        public override void printValues() {
            Console.WriteLine(this.Name + " weight: " + this.Weight + ". Coordinates: ");
            Console.WriteLine("Health: " + this.Health);
            if(this.type == Type.Hero) {
                Console.WriteLine("Hero was selected");
            }
        }
    }
}