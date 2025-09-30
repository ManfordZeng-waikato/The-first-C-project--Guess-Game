namespace The_first_C__project__Guess_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Game hint
            Console.WriteLine(">> iGuess Game Start!");
            Console.WriteLine("");
            //2. The random of number input
            Console.WriteLine("Please input the max number and min number of the scope. (example: 0,100) ");
            //3. Read the number
            string input = Console.ReadLine();
            Console.WriteLine("");
            //4. input check and random target generation
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Bad input, Game restart");
            }
            else
            {
                string[] scope = input.Split(',');

                if (scope.Length != 2)
                {
                    Console.WriteLine("Bad input, Game restart");
                }
                else
                {
                    if (!int.TryParse(scope[0], out int min) ||
                        !int.TryParse(scope[1], out int max))
                    {
                        Console.WriteLine("Bad input, Game restart");
                    }
                    else
                    {
                        if (min > max)
                        {
                            int temp;
                            temp = min;
                            min = max;
                            max = temp;
                        }
                        int target = new Random().Next(min, max);
                        //5. Loop start
                        int? guess = null;
                        do
                        {
                            Console.WriteLine("Please input the target number u guess");
                          input= Console.ReadLine();
                            if (int.TryParse(input,out int tempGuess))
                            {
                                guess = tempGuess;
                            }
                            if (guess == null)
                            {
                                Console.WriteLine("Bad Guess input");
                                continue;
                            }
                            if (guess==target)
                            {
                                Console.WriteLine("Congratulation! u win !");

                            }
                            else
                            {
                                if (guess < target)
                                {
                                    Console.WriteLine("need bigger");
                                }
                                if (guess > target)
                                {
                                    Console.WriteLine("need smaller");
                                }
                            }
                        } while (guess != target);
                    }
                }
            
            //6. Loop finish
                Console.WriteLine("Hello, World!");
            }
        }
    }
}
