using Connect4;

namespace Connect4.Tests;

public class MinimaxAITests
{
    [Fact]
    public void GetMove_WhenAbleToWin_PlaysWinningMove()
    {
        var board = BuildBoard(
            1, 4, 6, 6, 6, 0, 2, 0, 3, 6,
            3, 3, 5, 3, 6, 1, 0, 3, 0, 6,
            3, 4, 5, 0, 4, 2, 1, 5, 0);
        var ai = new MinimaxAI();

        var move = ai.GetMove(board);

        var result = board.Clone();
        result.DropPiece(move, 2);
        Assert.Equal(2, result.CheckWinner());
    }

    [Fact]
    public void GetMove_WhenOpponentCanWin_BlocksWinningMove()
    {
        var board = BuildBoard(
            5, 5, 6, 6, 1, 2, 5, 5, 6, 0,
            6, 2, 4, 1, 0, 3, 3, 0, 0, 1,
            2, 3, 4, 3, 3, 1, 1, 2, 5, 5,
            2);
        var ai = new MinimaxAI();

        var move = ai.GetMove(board);

        Assert.Equal(0, move);
    }

    [Fact]
    public void GetMove_DoesNotMutateInputBoard()
    {
        var board = BuildBoard(
            5, 5, 6, 6, 1, 2, 5, 5, 6, 0,
            6, 2, 4, 1, 0, 3, 3, 0, 0, 1,
            2, 3, 4, 3, 3, 1, 1, 2, 5, 5,
            2);
        var expected = board.ToString();
        var ai = new MinimaxAI();

        ai.GetMove(board);

        Assert.Equal(expected, board.ToString());
    }

    private static GameBoard BuildBoard(params int[] moves)
    {
        var board = new GameBoard();

        for (var turn = 0; turn < moves.Length; turn++)
        {
            board.DropPiece(moves[turn], turn % 2 + 1);
        }

        Assert.Equal(0, board.CheckWinner());
        return board;
    }
}
