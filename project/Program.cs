namespace project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Task 1:");
            Console.ResetColor();

            // Four-digit number input

            Console.Write("Enter a four-digit number: ");

            while (true)
            {
                string input = Console.ReadLine() ?? string.Empty;

                if (int.TryParse(input, out int number) && number >= 1000 && number <= 9999)
                {
                    Console.WriteLine($"You entered: {number}");

                    int evenCount = 0;

                    foreach (char digit in input)
                    {
                        if ((digit - '0') % 2 == 0)
                        {
                            evenCount++;
                        }
                    }

                    Console.WriteLine($"Amount of even numbers: {evenCount}");
                    break;
                }
                else
                {
                    Console.WriteLine("Please enter a four-digit number.");
                }
            }


            // Task 2

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nTask 2:");
            Console.ResetColor();

            // Positive number input

            Console.Write("Enter a positive number: ");

            string input2 = Console.ReadLine() ?? string.Empty;

            if (long.TryParse(input2, out long positiveNumber) && positiveNumber > 0)
            {
                int maxSeries = 1;
                int currentSeries = 1;

                for (int i = 1; i < input2.Length; i++)
                {
                    if (input2[i] == input2[i - 1])
                    {
                        currentSeries++;

                        if (currentSeries > maxSeries)
                        {
                            maxSeries = currentSeries;
                        }
                    }
                    else
                    {
                        currentSeries = 1;
                    }
                }

                input2 = maxSeries.ToString();
            }
            else
            {
                Console.WriteLine("Please enter a positive number.");
            }

            Console.WriteLine($"Maximum series of identical digits = {input2}");


            // Task 3

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nTask 3:");
            Console.ResetColor();

            // Password input

            int password = 12345;
            int attempts = 5;

            Console.WriteLine("You have 5 attempts to enter the correct password.\n");
            Console.WriteLine($"Attempts left: {attempts}");
            Console.Write("Enter your password: ");

            if (int.TryParse(Console.ReadLine(), out int passwordInput))
            {
                while (passwordInput != password && attempts > 0)
                {
                    Console.WriteLine($"\nAttempts left: {attempts}");

                    attempts--;

                    Console.WriteLine("Incorrect password.\n");
                    Console.Write("Enter your password: ");

                    passwordInput = int.Parse(Console.ReadLine() ?? string.Empty);
                }
            }
            else
            {
                Console.WriteLine("Please enter your password.");
                Console.WriteLine($"Attempts left: {attempts}");
            }

            if (passwordInput == password)
            {
                Console.WriteLine("Welcome!");
                Console.WriteLine("Do you want to play? (yes/no)");

                string welcome = Console.ReadLine() ?? string.Empty;
                welcome = welcome.ToLower();

                if (welcome == "yes" || welcome == "y" || welcome == "yeah" )
                {
                    Console.WriteLine("Let's play!");

                }
                else
                {
                    Console.WriteLine("Maybe next time.");
                }
            }

            else
            {
                Console.WriteLine($"Attempts left: {attempts}");
                Console.WriteLine("Access denied. You have used all your attempts.");
            }

            if (passwordInput != password)
            {
                Environment.Exit(0);
            }
        }
    }
}