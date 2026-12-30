namespace Connect4;

public class MinimaxAI : IPlayer
{
    public string Name { get; }

    public MinimaxAI(string name = "Minimax AI")
    {
        Name = name;
    }

    public int GetMove(GameBoard board)
    {
        var validMoves = GetValidMoves(board);
        return validMoves[0];
    }

    protected List<int> GetValidMoves(GameBoard board)
    {
        var validMoves = new List<int>();
        for (var col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
                validMoves.Add(col);
        }
        return validMoves;
    }
}
