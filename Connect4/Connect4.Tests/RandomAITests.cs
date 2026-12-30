using Connect4;

namespace Connect4.Tests;

public class RandomAITests
{
    [Fact]
    public void GetMove_ReturnsValidMove()
    {
        var board = new GameBoard();
        var ai = new RandomAI("AI");
        
        int move = ai.GetMove(board);
        
        Assert.True(board.IsValidMove(move));
    }

    [Fact]
    public void GetMove_WithFullBoard_ThrowsException()
    {
        var board = new GameBoard();
        var ai = new RandomAI("AI");
        
        // Fill all columns
        for (int col = 0; col < board.ColumnCount; col++)
        {
            for (int row = 0; row < board.RowCount; row++)
            {
                board.DropPiece(col, 1);
            }
        }
        
        Assert.Throws<ArgumentOutOfRangeException>(() => ai.GetMove(board));
    }

    [Fact]
    public void RandomAI_ProducesVariedMoves()
    {
        var random = new Random(42);
        var ai1 = new RandomAI("AI1", random);
        var ai2 = new RandomAI("AI2", random);
        
        var board = new GameBoard();
        
        // Get multiple moves from the same AI
        var moves = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            var testBoard = new GameBoard();
            moves.Add(ai1.GetMove(testBoard));
        }
        
        // Check that we got varied moves (not all the same)
        var uniqueMoves = moves.Distinct().Count();
        Assert.True(uniqueMoves > 1, "Random AI should produce varied moves");
    }
}
