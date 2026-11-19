
namespace project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // CYCLES
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("================================");
            Console.WriteLine("CYCLES".PadLeft(19));
            Console.WriteLine("================================");
            Console.ResetColor();

            // TASK 1 - SQUARES FROM 10 TO 20
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nTask 1 - Squares");
            Console.ResetColor();

            // WHILE
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nWHILE");
            Console.ResetColor();

            int i1 = 10;

            while (i1 <= 20)
            {
                Console.WriteLine(i1 * i1);
                i1++;
            }

            // DO WHILE
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nDO WHILE");
            Console.ResetColor();

            int i2 = 10;

            do
            {
                Console.WriteLine(i2 * i2);
                i2++;
            }
            while (i2 <= 20);

            // FOR
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nFOR");
            Console.ResetColor();

            for (int i3 = 10; i3 <= 20; i3++)
            {
                Console.WriteLine(i3 * i3);
            }

            // TASK 2 - SUM FROM 1 TO N
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nTask 2 - Sum of Numbers");
            Console.ResetColor();

            // WHILE
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nWHILE");
            Console.ResetColor();

            Console.Write("Enter n: ");
            int n4 = Convert.ToInt32(Console.ReadLine());

            int i4 = 1;
            int sum4 = 0;

            while (i4 <= n4)
            {
                sum4 = sum4 + i4;
                i4++;
            }

            Console.WriteLine("Sum: " + sum4);


            // DO WHILE
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nDO WHILE");
            Console.ResetColor();

            Console.Write("Enter n: ");
            int n5 = Convert.ToInt32(Console.ReadLine());

            int i5 = 1;
            int sum5 = 0;

            do
            {
                sum5 = sum5 + i5;
                i5++;
            }
            while (i5 <= n5);

            Console.WriteLine("Sum: " + sum5);


            // FOR
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nFOR");
            Console.ResetColor();

            Console.Write("Enter n: ");
            int n6 = Convert.ToInt32(Console.ReadLine());

            int sum6 = 0;

            for (int i6 = 1; i6 <= n6; i6++)
            {
                sum6 = sum6 + i6;
            }

            Console.WriteLine("Sum: " + sum6);

            // TASK 3 - DIVISIBILITY
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nTask 3 - Divisibility");
            Console.ResetColor();

            // WHILE
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nWHILE");
            Console.ResetColor();

            int i7 = 20;

            while (i7 <= 50)
            {
                if (i7 % 3 == 0 && i7 % 5 != 0)
                {
                    Console.WriteLine(i7);
                }

                i7++;
            }


            // DO WHILE
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nDO WHILE");
            Console.ResetColor();

            int i8 = 20;

            do
            {
                if (i8 % 3 == 0 && i8 % 5 != 0)
                {
                    Console.WriteLine(i8);
                }

                i8++;
            }
            while (i8 <= 50);


            // FOR
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nFOR");
            Console.ResetColor();

            for (int i9 = 20; i9 <= 50; i9++)
            {
                if (i9 % 3 == 0 && i9 % 5 != 0)
                {
                    Console.WriteLine(i9);
                }
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n================================");
            Console.WriteLine("     Thanks! Have a great day!");
            Console.WriteLine("================================");
            Console.ResetColor();
        }
    }
}
