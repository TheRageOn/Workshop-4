namespace GameApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Object using default constructor
            Player player1 = new Player();
            // Set values manually for demonstration
            player1.playerName = "DefaultPlayer";
            player1.level = 1;
            player1.health = 100;

            Console.WriteLine("\nPlayer 1 Details:");
            Console.WriteLine("Name: " + player1.playerName);
            Console.WriteLine("Level: " + player1.level);
            Console.WriteLine("Health: " + player1.health);

            // Object using parameterized constructor
            Player player2 = new Player("Ronaldo", 5, 150);

            Console.WriteLine("\nPlayer 2 Details:");
            Console.WriteLine("Name: " + player2.playerName);
            Console.WriteLine("Level: " + player2.level);
            Console.WriteLine("Health: " + player2.health);

            Console.ReadLine();   // Keep console open
        }
    }
}
