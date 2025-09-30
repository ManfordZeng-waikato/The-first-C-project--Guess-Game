using System;
using System.Diagnostics;

namespace The_first_C__project__Guess_Game
{
    internal class Program
    {
        // Reuse a single Random instance to avoid poor randomness from frequent re-seeding.
        private static readonly Random Rng = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine(">> iGuess Game Start!");
            Console.WriteLine();

            while (true)
            {
                Console.WriteLine("Please input the min and max (comma-separated). Example: 0,100  (or 'q' to quit)");
                Console.Write("Range> ");

                string input = Console.ReadLine();
                Console.WriteLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Bad input. Try again.\n");
                    continue;
                }

                if (input.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Bye!");
                    return;
                }

                // Split and trim parts, remove empty entries like ", ,"
                string[] parts = input.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    Console.WriteLine("Bad input format. Use: min,max  (e.g., 0,100)\n");
                    continue;
                }

                if (!int.TryParse(parts[0].Trim(), out int min) ||
                    !int.TryParse(parts[1].Trim(), out int max))
                {
                    Console.WriteLine("Both min and max must be integers. Try again.\n");
                    continue;
                }

                if (min == max)
                {
                    Console.WriteLine("Min equals Max. No range to guess. Try a wider range.\n");
                    continue;
                }

                // Normalize if min > max
                if (min > max)
                {
                    (min, max) = (max, min);
                    Console.WriteLine($"Note: swapped to normalized range: [{min}, {max}]");
                }

                // Inclusive max, guard overflow then use max + 1.
                int upperExclusive = (max == int.MaxValue) ? max : max + 1;
                int target = Rng.Next(min, upperExclusive);

                Console.WriteLine($"Okay! I picked a number in [{min}, {max}] (inclusive).");
                Console.WriteLine("Type your guess (or 'q' to quit).");

                int attempts = 0;
                var sw = Stopwatch.StartNew();

                // guessing loop
                while (true)
                {
                    Console.Write("Guess> ");
                    string guessInput = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(guessInput))
                    {
                        Console.WriteLine("Bad guess input. Please enter an integer.");
                        continue;
                    }

                    if (guessInput.Trim().Equals("q", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"You quit. The target was {target}. 👋\n");
                        break;
                    }

                    if (!int.TryParse(guessInput.Trim(), out int guess))
                    {
                        Console.WriteLine("Not an integer. Try again.");
                        continue;
                    }

                    attempts++;

                    if (guess == target)
                    {
                        sw.Stop();
                        Console.WriteLine(" Congratulation! You win! Attempts: {attempts}, Time: {sw.Elapsed.TotalSeconds:F1}s\n");
                        break;
                    }

                    // Give directional hint
                    if (guess < target)
                    {
                        Console.WriteLine("Too small → try a bigger number.");
                    }
                    else
                    {
                        Console.WriteLine("Too big → try a smaller number.");
                    }
                }

                // Ask to play again
                Console.Write("Play again? (y/n): ");
                var again = Console.ReadLine();
                Console.WriteLine();
                if (again == null || again.Trim().ToLower() != "y")
                {
                    Console.WriteLine("Thanks for playing!");
                    return;
                }
            }
        }
    }
}
