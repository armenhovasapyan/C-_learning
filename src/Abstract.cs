namespace src {
    abstract class Weapon {
        public abstract int Damage { get; }

        public abstract void Fire();   

        public void ShowInfo() {
            Console.WriteLine($"Class: {GetType().Name}, Damage: {Damage}");
        } 
    }

    class Gun : Weapon {
        public override int Damage { get { return 5; } }
        
        public override void Fire() {
            Console.WriteLine("Class: Gun, Method: Fire");
        }
    }

    class LaserGun : Weapon {
        public override int Damage => 8;

        public override void Fire() {
            Console.WriteLine("Class: LaserGun, Method: Fire");
        }
    }

    class Bow : Weapon {
        public override int Damage => 3;
        public override void Fire() {
            Console.WriteLine("Class: Bow, Method: Fire");
        }
    }
    
    class Players {
        public void Fire(Weapon weapon) {
            weapon.Fire();
        }

        public void CheckInfo(Weapon weapon) {
            weapon.ShowInfo();
        }
    }
}