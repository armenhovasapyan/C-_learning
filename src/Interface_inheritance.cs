namespace src {

    interface IWeapon
    {
        int Damage { get; }

        void Fire();
    }

    interface IHasInfo {
        void ShowInfo();
    }

    abstract class Weapons: IWeapon, IHasInfo {
        public abstract int Damage { get; }

        public abstract void Fire();

        public void ShowInfo() {
            Console.WriteLine($"Class: {GetType().Name}, Damage: {Damage}");
        } 
    }

    class Guns : Weapons {
        public override int Damage { get { return 5; } }
        
        public override void Fire() {
            Console.WriteLine("Class: Gun, Method: Fire");
        }
    }

    class LaserGuns : Weapons {
        public override int Damage => 8;

        public override void Fire() {
            Console.WriteLine("Class: LaserGun, Method: Fire");
        }
    }

    class Bows : Weapons {
        public override int Damage => 3;
        public override void Fire() {
            Console.WriteLine("Class: Bow, Method: Fire");
        }
    }
    
    class Playerss {
        public void Fire(IWeapon weapon) {
            weapon.Fire();
        }

        public void CheckInfo(IHasInfo info) {
            info.ShowInfo();
        }
    }
}