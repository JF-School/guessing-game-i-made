using System.Diagnostics.Metrics;
using System.Reflection.Emit;

namespace guessing_game_i_made
{
    internal class Program
    {
        public static string enter = "Press [ENTER] to continue.";
        public static Random generator = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public static void GuessingGame()
        {
            int guess, guessNum, minNum, maxNum;
            int guessMax = 0, guesses = 0;
            string inputGuess, inputHints;
            bool done = false;
            bool hints = false;
            Console.Write("Enter the minimum value: ");
            while (!Int32.TryParse(Console.ReadLine(), out minNum) || (minNum <= 0))
            {
                Console.WriteLine("Invald Integer.");
                Console.WriteLine();
                Console.Write("Enter the minimum value: ");
            }
            Console.WriteLine();
            Console.WriteLine("Please ensure that your maximum value is at least 10 greater than your minimum.");
            Console.Write("Enter the maximum value: ");
            while (!Int32.TryParse(Console.ReadLine(), out maxNum) || (maxNum < (minNum + 10)))
            {
                Console.WriteLine("Invalid Integer.");
                Console.WriteLine();
                Console.Write("Enter the maximum value: ");
            }
            Console.WriteLine();
            Console.Write("Randomized amount of guesses? (y/n) ");
            inputGuess = Console.ReadLine().Trim().ToLower();
            while (!((inputGuess == "y") || (inputGuess == "n")))
            {
                Console.WriteLine("Invalid Input.");
                Console.WriteLine();
                Console.Write("Randomized amount of guesses? (y/n) ");
                inputGuess = Console.ReadLine().Trim().ToLower();
            }
            Console.WriteLine();
            if (inputGuess == "y")
                guessMax = generator.Next((maxNum / 10), ((maxNum / 2) + 1));
            else if (inputGuess == "n")
            {
                Console.WriteLine("You may not have more guesses than half of your max number.");
                Console.WriteLine($"Your min number is {minNum} and your max number is {maxNum}");
                Console.Write("How many guesses? ");
                while (!Int32.TryParse(Console.ReadLine(), out guessMax) || (guessMax <= 0) || (guessMax > (maxNum / 2)))
                {
                    Console.WriteLine("Invalid Integer.");
                    Console.WriteLine();
                    Console.Write("How many guesses? ");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Lastly, do you want hints enabled?");
            Console.WriteLine("Hints will tell you if you are 'Higher' or 'Lower'.");
            Console.Write("Enable Hints? (y/n) ");
            inputHints = Console.ReadLine().Trim().ToLower();
            while (!((inputHints == "y") || (inputHints == "n")))
            {
                Console.WriteLine("Invalid Input.");
                Console.WriteLine();
                Console.Write("Enable Hints? (y/n) ");
                inputHints = Console.ReadLine().Trim().ToLower();
            }
            Console.WriteLine();
            if (inputHints == "y")
            {
                hints = true;
                Console.WriteLine("Hints are enabled.");
            }
            else if (inputHints == "n")
            {
                hints = false;
                Console.WriteLine("Hints are disabled.");
            }
            Console.WriteLine();
            Console.Write(enter);
            Console.ReadLine();
            Console.Clear();

            guessNum = generator.Next(minNum, (maxNum + 1));
            // guess
            while (!done)
            {
                Console.WriteLine($"You have {guessMax - guesses} total guesses");
                Console.Write($"Guess a number between {minNum} and {maxNum}: ");
                while ((!Int32.TryParse(Console.ReadLine(), out guess)) || ((guess < minNum) || (guess > maxNum)))
                {
                    Console.WriteLine("Invalid Integer.");
                    Console.Write($"Guess a number between {minNum} and {maxNum}: ");
                }
                guesses++;
                if (guess == guessNum)
                {
                    done = true;
                    Console.WriteLine("You guessed the correct number!");
                    Console.WriteLine();
                }
                else if (guesses >= guessMax)
                {
                    done = true;
                    Console.WriteLine("You ran out of guesses.");
                    Console.WriteLine("Better luck next time.");
                    Console.WriteLine();
                }
                if (hints)
                {
                    if (guess > guessNum)
                    {
                        Console.WriteLine("Lower!");
                        Console.WriteLine();
                    }
                    else if (guess < guessNum)
                    {
                        Console.WriteLine("Higher!");
                        Console.WriteLine();
                    }
                }

            }
        }
    }
}
