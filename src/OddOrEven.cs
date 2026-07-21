namespace homeworks
{
    class OddOrEven {
        public static int OddSum { get; set; }
        
        public static int OddCount { get; set; }
        
        public static int EvenSum { get; set; }

        public static int EvenCount { get; set; }

        public static void EnterNumberRange()
        {
            int start = UserInput("starting");
            int end = UserInput("ending");
            for(int i = start; i <= end; i++)
            {
                if(i % 2 == 0)
                {
                    EvenCount++;
                    EvenSum += i;
                } else {
                    OddCount++;
                    OddSum += i;
                }
            }
            Console.WriteLine();
            Console.WriteLine($"EvenCount: {EvenCount}");
            Console.WriteLine($"EvenSum: {EvenSum}");

            Console.WriteLine();
            Console.WriteLine($"OddCount: {OddCount}");
            Console.WriteLine($"OddSum: {OddSum}");

        }

        private static int UserInput(string position)
        {
            int number;
            bool isValid;
            do
            {
                Console.Write($"Enter {position} number: ");
                isValid = int.TryParse(Console.ReadLine(), out number);
                if (!isValid)
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            } while (!isValid);
            Console.WriteLine($"{position}: {number}");
            return number;
        }
        
    }
}