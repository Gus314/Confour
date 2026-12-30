using System.Dynamic;

namespace Connect4;

public class MinimaxAI : IPlayer
{
    public string Name { get; }

    public MinimaxAI(string name = "Minimax AI")
    {
        Name = name;
    }

    private class GameTree
    {
        public GameBoard Board { get; }
        public List<GameTree> Children { get; } = new List<GameTree>();
        public int Move { get; }
        public int Score { get; set; }

        public int Depth { get; }
        public int Player { get; }

        public GameTree(GameBoard board, int player)
        {
            Board = board;
            Depth = 0;
            Player = player;
        }
        public GameTree(GameBoard board, int player, int move, int depth)
        {
            Board = board;
            Move = move;
            Depth = depth;
            Player = player;
        }
    }

    private int hashBoardTree(GameTree tree)
    {
        // TODO: Zobrist Hashing! 
        int hash = 17;
        for (int row = 0; row < tree.Board.RowCount; row++)
        {
            for (int col = 0; col < tree.Board.ColumnCount; col++)
            {
                hash = hash * 31 + tree.Board.GetPiece(row, col);
            }
        }

        // Include player in the hash to differentiate between different player's turns
        hash = hash * 13 + tree.Player;
        return hash;
    }

    private IDictionary<int, int> storedBoardHashes = new Dictionary<int, int>();

    // TODO: Change later, not today.
    private const int aiPlayerNumber = 2;


    public int GetMove(GameBoard board)
    {
        var root = new GameTree(board, (aiPlayerNumber % 2) + 1);

        MiniMax(root, int.MinValue, int.MaxValue, true);

        return root.Children.OrderByDescending(c => c.Score).First().Move;
    }

    private const int maxDepth = 10;
    private const int winPoints = 1000;

    private int ScoreMove(GameTree tree)
    {
        var board = tree.Board;
        var winner = board.CheckWinner();
        if (winner > 0)
        {
            return winner == aiPlayerNumber ? winPoints : -winPoints;
        }

        // Checking for three-in-a-row, two-with-a-gap etc is 
        // quite compute intensive.


        return 0;
    }

    private int MiniMax(GameTree tree, int alpha, int beta, bool isMaximizingPlayer)
    {
        var treeHash = hashBoardTree(tree);
        // Terminal nodes.
        if (tree.Depth == maxDepth || tree.Board.CheckWinner() > 0 || tree.Board.IsFull())
        {
            tree.Score = ScoreMove(tree);
            storedBoardHashes[treeHash] = tree.Score;
            return tree.Score;
        }

        var validMoves = GetValidMoves(tree.Board);
        foreach (var move in validMoves)
        {
            var newBoard = tree.Board.Clone();
            var nextPlayer = (tree.Player == 2) ? 1 : 2;
            newBoard.DropPiece(move, nextPlayer);
            tree.Children.Add(new GameTree(newBoard, nextPlayer, move, tree.Depth + 1));
        }

        var value = isMaximizingPlayer ? int.MinValue : int.MaxValue;
        Func<int, int, int> minmaxfunc = isMaximizingPlayer ? Math.Max : Math.Min;

        foreach (var child in tree.Children)
        {
            var childHash = hashBoardTree(child);
            if (storedBoardHashes.TryGetValue(childHash, out var cachedScore))
            {
                value = cachedScore;
            }
            else
            {
                value = minmaxfunc(value, MiniMax(child, alpha, beta, !isMaximizingPlayer));
            }

            if (isMaximizingPlayer)
            {
                if (value >= beta)
                {
                    break;
                }
                alpha = Math.Max(alpha, value);
            }
            else
            {
                if (value <= alpha)
                {
                    break;
                }
                beta = Math.Min(beta, value);
            }
        }

        tree.Score = value;
        storedBoardHashes[treeHash] = tree.Score;
        return value;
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
