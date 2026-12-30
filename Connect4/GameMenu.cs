namespace Connect4;

public class GameMenu
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Connect-4 ===");
            Console.WriteLine("1. Human vs Random AI");
            Console.WriteLine("2. Human vs Minimax AI");
            Console.WriteLine("3. Random AI vs Minimax AI");
            Console.WriteLine("4. Human vs Human");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Press any key to continue...");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    PlayGame(new HumanPlayer("You"), new RandomAI("AI"));
                    break;
                case 2:
                    PlayGame(new HumanPlayer("You"), new MinimaxAI("AI"));
                    break;
                case 3:
                    PlayGame(new RandomAI("AI 1"), new MinimaxAI("AI 2"));
                    break;
                case 4:
                    PlayGame(new HumanPlayer("Player 1"), new HumanPlayer("Player 2"));
                    break;
                case 5:
                    return;
                default:
                    Console.WriteLine("Invalid option. Press any key to continue...");
                    Console.ReadKey();
                    continue;
            }
        }
    }

    private static void PlayGame(IPlayer player1, IPlayer player2)
    {
        var game = new Game(player1, player2);

        while (!game.IsGameOver)
        {
            game.Display();
            game.PlayTurn();
        }

        game.Display();
        Console.WriteLine("\nPress any key to return to menu...");
        Console.ReadKey();
    }
}
