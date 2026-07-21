namespace homeworks
{
    class DiceGame {
        public static Random Target {
            get {
                return new Random();        
            }
        }

        public static Random Roll {
            get {
                return new Random();        
            }
        }

        public static bool ShouldPlay() {
            string? response = Console.ReadLine();
            return response?.ToLower().Equals("y") ?? false;
        }

        public static void PlayGame() {
            Console.WriteLine("Would you like to play? (Y/N)");
            if(!ShouldPlay()) {
                Console.WriteLine("You enter N. By by...");
                return;
            }
            bool playGame = true;
            Console.WriteLine();
            while(playGame) {
                int target = Target.Next(1, 6);
                int userRoll = Roll.Next(1, 7);
                Console.WriteLine($"Roll a number greater than {target} to win!");
                Console.WriteLine($"You rolled a {userRoll}");
                WinOrLose(target, userRoll);
                Console.WriteLine("\nPlay again? (Y/N)");

                playGame = ShouldPlay();
            }
        }

        public static void WinOrLose(int target, int userRoll) {
            if(target < userRoll) {
                Console.WriteLine("You win!");
            } else if(target > userRoll) {
                Console.WriteLine("You louse!");
            } else {
                Console.WriteLine("Try again!");
            }
        }
    }
}