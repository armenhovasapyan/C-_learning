namespace src {
    class Cars {
        public virtual void Drive() {
            Console.WriteLine("Class: Cars, method: Drive");
        }
    }

    class SportCars : Cars {
        // public new void Drive()
        // {
        //     Console.WriteLine("Class: SportCars, method: Drive");
        // }

        public override void Drive()
        {
            Console.WriteLine("Class: SportCars, method: Drive");
        }
        
    }

    class Persons {
        public void Drive(Cars cars) {
            cars.Drive();
        }
    }
}