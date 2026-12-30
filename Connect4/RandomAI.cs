namespace Connect4;

public class RandomAI : IPlayer
{
    private readonly Random _random;

    public string Name { get; }

    public RandomAI(string name = "Random AI", Random? random = null)
    {
        Name = name;
        _random = random ?? new Random();
    }

    public int GetMove(GameBoard board)
    {
        var validMoves = GetValidMoves(board);
        return validMoves[_random.Next(validMoves.Count)];
    }

    protected List<int> GetValidMoves(GameBoard board)
    {
        var validMoves = new List<int>();
        for (int col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
                validMoves.Add(col);
        }
        return validMoves;
    }
}
