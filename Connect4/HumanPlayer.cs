namespace Connect4;

public class HumanPlayer : IPlayer
{
    public string Name { get; }

    public HumanPlayer(string name = "Human")
    {
        Name = name;
    }

    public int GetMove(GameBoard board)
    {
        while (true)
        {
            Console.Write($"{Name}, enter column (0-{board.ColumnCount - 1}): ");
            if (int.TryParse(Console.ReadLine(), out int column))
            {
                if (board.IsValidMove(column))
                    return column;
                
                Console.WriteLine("Invalid move. Column is full or out of range.");
            }
            else
            {
                Console.WriteLine("Please enter a valid number.");
            }
        }
    }
}
