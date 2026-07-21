namespace src {
    interface IA {
        void Action();
    }

    interface IB {
        void Action();
    }

    class AB : IA, IB {
        public void Action() {
            Console.WriteLine("Hello");
        }
    }

    class BA : IA, IB {
        void IA.Action()
        {
            Console.WriteLine("Call to A interface Action method");
        }

        void IB.Action()
        {
            Console.WriteLine("Call to B interface Action method");
        }
    }

    class C
    {
        public static void Foo(IA ia) {
            ia.Action();
        }

        public static void Bar(IB ib) {
            ib.Action();
        }
    }
}