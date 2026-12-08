namespace project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Iterator 

            Console.WriteLine("Weapons:");

            List<string> weapons = new List<string>
            {
                "Sword",
                "Bow",
                "Dagger"
            };

            foreach (string weapon in weapons)
            {
                Console.WriteLine(weapon);
            }

            Console.WriteLine("\nNumbers:");

            List<int> numbers = new List<int>
            {
                1,
                2,
                3,
                4,
                5
            };

            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("\nPlayers:");

            List<string> players = new List<string>
            {
                "Alex",
                "Anton"
            };

            foreach (string player in players)
            {
                Console.WriteLine(player);
            }

            Console.WriteLine("\nSomething:");
            List<string> somethings = new List<string>
            {
                "Hello",
                "World"
            };

            foreach (string something in somethings)
            {
                Console.WriteLine(something);
            }
        }
    }
}