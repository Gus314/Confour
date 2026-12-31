using Connect4;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;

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

    [Fact]
    public void GetMove_BlocksImmediateOpponentWinInsteadOfMakingOwnThree()
    {
        var board = BuildBoard(0, 6, 1, 6, 2, 5);

        var move = new MinimaxAI().GetMove(board);

        Assert.Equal(3, move);
    }

    [Fact]
    public void CountLines_WhenMoveBridgesTwoPieces_CountsOneThreeNotTwoTwos()
    {
        var board = BuildColumns((0, [2]), (2, [2]));
        var row = board.DropPiece(1, 2);

        Assert.Equal((0, 1), CountLines(board, 2, row, 1));
        Assert.Equal((0, 0), CountLines(board, 1, row, 1));
    }

    [Fact]
    public void CountLines_WhenPiecesAreOnDifferentAxes_CountsEachTwo()
    {
        var board = BuildColumns((0, [2]), (1, [2]), (2, [2]));
        var row = board.DropPiece(1, 2);

        Assert.Equal((3, 0), CountLines(board, 2, row, 1));
    }

    [Fact]
    public void CountLines_WhenPiecesAreNonContiguousOrBelongToOpponent_IgnoresThem()
    {
        var board = BuildColumns((0, [2]), (1, [1]), (3, [1]), (4, [2]), (5, [2]));
        var row = board.DropPiece(2, 2);

        Assert.Equal((0, 0), CountLines(board, 2, row, 2));
    }

    [Fact]
    public void CountLines_WhenMoveIsOnTheEdge_DoesNotReadOutsideTheBoard()
    {
        var board = BuildColumns((1, [2]));
        var row = board.DropPiece(0, 2);

        Assert.Equal((1, 0), CountLines(board, 2, row, 0));
    }

    [Fact]
    public void CountLines_WhenMoveIsAboveBottom_ChecksTheActualRow()
    {
        var board = BuildColumns((2, [1, 2, 2]), (3, [1, 1, 2]));
        var row = board.DropPiece(2, 2);

        Assert.Equal((1, 1), CountLines(board, 2, row, 2));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CountLines_WhenThreeAreDiagonal_CountsOneThree(bool rising)
    {
        var left = rising ? 0 : 2;
        var right = rising ? 2 : 0;
        var board = BuildColumns((left, [2]), (1, [1]), (right, [1, 1, 2]));
        var row = board.DropPiece(1, 2);

        Assert.Equal((0, 1), CountLines(board, 2, row, 1));
    }

    [Fact]
    public void CountLines_WhenExistingLineDoesNotTouchMove_IgnoresIt()
    {
        var board = BuildColumns((0, [2]), (1, [2]), (2, [2]));
        var row = board.DropPiece(6, 2);

        Assert.Equal((0, 0), CountLines(board, 2, row, 6));
    }

    [Fact]
    public void ScoreBoard_WhenBoardHasOwnThree_ScoresItOnce()
    {
        var board = BuildColumns((0, [2]), (2, [2]));
        board.DropPiece(1, 2);

        Assert.Equal(53, ScoreBoard(board));
    }

    [Fact]
    public void ScoreBoard_WhenBoardHasOpponentThree_SubtractsItOnce()
    {
        var board = BuildColumns((0, [1]), (2, [1]));
        board.DropPiece(1, 1);

        Assert.Equal(-53, ScoreBoard(board));
    }

    [Fact]
    public void ScoreBoard_WhenBothPlayersHaveLines_ScoresBoth()
    {
        var board = BuildColumns((0, [2]), (1, [2]), (5, [1]), (6, [1]));

        Assert.Equal(0, ScoreBoard(board));
    }

    [Fact]
    public void ScoreBoard_WhenSameBoardIsReachedInDifferentOrders_HasSameScore()
    {
        var first = BuildColumns((0, [2]), (2, [2]), (1, [2]));
        var second = BuildColumns((1, [2]), (2, [2]), (0, [2]));

        Assert.Equal(first.ToString(), second.ToString());
        Assert.Equal(53, ScoreBoard(first));
        Assert.Equal(ScoreBoard(first), ScoreBoard(second));
    }

    [Theory]
    [InlineData(true, "LowerBound")]
    [InlineData(false, "UpperBound")]
    public void MiniMax_WhenCachedBoundTightensWindow_DoesNotMarkResultExact(bool maximizing, string expectedBound)
    {
        var board = BuildNearFullBoard();
        var player = maximizing ? 1 : 2;
        var exact = Search(new MinimaxAI(), board, player, 8, int.MinValue, int.MaxValue, maximizing);
        var ai = new MinimaxAI();

        var bound = maximizing
            ? Search(ai, board, player, 8, exact, int.MaxValue, true)
            : Search(ai, board, player, 8, int.MinValue, exact, false);

        Assert.Equal(exact, bound);
        Assert.Equal(maximizing ? "UpperBound" : "LowerBound", GetCacheBound(ai, board, player, 8));

        var result = Search(ai, board, player, 8, int.MinValue, int.MaxValue, maximizing);

        Assert.Equal(exact, result);
        Assert.Equal(expectedBound, GetCacheBound(ai, board, player, 8));
    }

    [Fact]
    public void MiniMax_CacheKeyDependsOnlyOnBoardAndPlayer()
    {
        var ai = new MinimaxAI();
        var board = BuildColumns((0, [2]), (1, [2]));
        var first = CreateTree(board, 2, 8, 0);
        var second = CreateTree(board.Clone(), 2, 8, 1);

        Assert.Equal(HashBoard(ai, first), HashBoard(ai, second));
        var cacheField = typeof(MinimaxAI).GetField("storedBoardHashes", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(cacheField);
        Assert.Equal(typeof(ulong), cacheField.FieldType.GenericTypeArguments[0]);
    }

    private static (int, int) CountLines(GameBoard board, int player, int row, int col)
    {
        var method = typeof(MinimaxAI).GetMethod("CountLines", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);
        return Assert.IsType<(int, int)>(method.Invoke(null, [board, player, row, col, false]));
    }

    private static int ScoreBoard(GameBoard board)
    {
        var method = typeof(MinimaxAI).GetMethod("ScoreBoard", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);
        return Assert.IsType<int>(method.Invoke(null, [board]));
    }

    private static object CreateTree(GameBoard board, int player, int depth, int move = 0)
    {
        var type = typeof(MinimaxAI).GetNestedType("GameTree", BindingFlags.NonPublic);
        Assert.NotNull(type);
        var tree = Activator.CreateInstance(type, [board, player, move, depth]);
        Assert.NotNull(tree);
        return tree;
    }

    private static int Search(MinimaxAI ai, GameBoard board, int player, int depth, int alpha, int beta, bool maximizing)
    {
        var method = typeof(MinimaxAI).GetMethod("MiniMax", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(method);
        return Assert.IsType<int>(method.Invoke(ai, [CreateTree(board, player, depth), alpha, beta, maximizing]));
    }

    private static ulong HashBoard(MinimaxAI ai, object tree)
    {
        var method = typeof(MinimaxAI).GetMethod("hashBoardTree", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(method);
        return Assert.IsType<ulong>(method.Invoke(ai, [tree]));
    }

    private static string GetCacheBound(MinimaxAI ai, GameBoard board, int player, int depth)
    {
        var field = typeof(MinimaxAI).GetField("storedBoardHashes", BindingFlags.NonPublic | BindingFlags.Instance);
        Assert.NotNull(field);
        var cache = Assert.IsAssignableFrom<IDictionary>(field.GetValue(ai));
        var entry = cache[HashBoard(ai, CreateTree(board, player, depth))];
        Assert.NotNull(entry);
        return Assert.IsAssignableFrom<ITuple>(entry)[2]!.ToString()!;
    }

    private static GameBoard BuildNearFullBoard()
    {
        var board = new GameBoard();
        int[] top = [1, 1, 2, 2, 1, 1, 2];
        int[] second = [2, 2, 1, 1, 2, 2, 1];
        for (var row = 5; row >= 0; row--)
        {
            for (var col = 0; col < board.ColumnCount; col++)
            {
                if (row != 0 || col >= 2)
                {
                    board.DropPiece(col, (row % 2 == 0 ? top : second)[col]);
                }
            }
        }
        Assert.Equal(0, board.CheckWinner());
        return board;
    }

    private static GameBoard BuildColumns(params (int Column, int[] Players)[] columns)
    {
        var board = new GameBoard();
        foreach (var (column, players) in columns)
        {
            foreach (var player in players)
            {
                board.DropPiece(column, player);
            }
        }
        return board;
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
