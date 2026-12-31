using System.Dynamic;

namespace Connect4;

public class MinimaxAI : IPlayer
{
    public string Name { get; }

    public MinimaxAI(string name = "Minimax AI")
    {
        Name = name;
        InitializeZobristTable();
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

    private ulong[,,] zobristTable = new ulong[6, 7, 3];
    private ulong p1Zobrist = (ulong)random.NextInt64();
    private ulong p2Zobrist = (ulong)random.NextInt64();


    private static Random random = new Random();

    private void InitializeZobristTable()
    {
        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                for (int k = 0; k < 3; k++)
                {
                    zobristTable[row, col, k] = (ulong)random.NextInt64();
                }
            }
        }
    }

    private ulong hashBoardTree(GameTree tree)
    {
        // Zobrist hashing.
        ulong hash = 0;
        for (int row = 0; row < tree.Board.RowCount; row++)
        {
            for (int col = 0; col < tree.Board.ColumnCount; col++)
            {
                hash = (ulong)(hash ^ (zobristTable[row, col, tree.Board.GetPiece(row, col)]));
            }
        }

        hash = (ulong)(hash ^ (tree.Player == 1 ? p1Zobrist : p2Zobrist));
        return hash;
    }

    // hash -> (score, depth)
    private enum HashType
    {
        Exact,
        LowerBound,
        UpperBound
    }
    private IDictionary<ulong, (int, int, HashType)> storedBoardHashes = new Dictionary<ulong, (int, int, HashType)>();

    // TODO: Change later, not today.
    private const int aiPlayerNumber = 2;


    public int GetMove(GameBoard board)
    {
        var root = new GameTree(board, (aiPlayerNumber % 2) + 1);

        // Reset the zobrist table for a new game tree evaluation.
        storedBoardHashes.Clear();
        MiniMax(root, int.MinValue, int.MaxValue, true);

        return root.Children.OrderByDescending(c => c.Score).First().Move;
    }

    private const int maxDepth = 10;
    private const int winPoints = 10000;
    private const int threeInARowPoints = 50;
    private const int twoInARowPoints = 20;
    private Func<int, int> ColumnWeight = (int column) => 3 - Math.Abs(3 - column);

    private int GetMoveColumn(int move)
    {
        return move % 7;
    }

    private int CountTwoTogethers(GameBoard board, int player)
    {
        // Allows for horizontals, verticals and diagonals
        // Check horizontal
        int count = 0;
        for (int row = 0; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount - 1; col++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row, col + 1) == player)
                {
                    count++;
                }
            }
        }
        // Check vertical
        for (int col = 0; col < board.ColumnCount; col++)
        {
            for (int row = 0; row < board.RowCount - 1; row++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row + 1, col) == player)
                {
                    count++;
                }
            }
        }
        // Check diagonal (top-left to bottom-right)
        for (int row = 0; row < board.RowCount - 1; row++)
        {
            for (int col = 0; col < board.ColumnCount - 1; col++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row + 1, col + 1) == player)
                {
                    count++;
                }
            }
        }

        // Check diagonal (bottom-left to top-right)
        for (int row = 1; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount - 1; col++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row - 1, col + 1) == player)
                {
                    count++;
                }
            }
        }
        return count;
    }

    private int CountThreeTogethers(GameBoard board, int player)
    {
        var count = 0;
        var nextPlayer = player == 1 ? 2 : 1;

        // Ignore blocked threes, e.g., three in a row with an opponent's piece at either end

        // Allows for horizontals, verticals and diagonals
        // Check horizontal
        for (int row = 0; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount - 2; col++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row, col + 1) == player &&
                    board.GetPiece(row, col + 2) == player &&
                    (col == 0 || board.GetPiece(row, col - 1) != nextPlayer) &&
                    (col + 3 == board.ColumnCount || board.GetPiece(row, col + 3) != nextPlayer))
                {
                    count++;
                }
            }
        }

        // Check diagonal (top-left to bottom-right)
        for (int row = 0; row < board.RowCount - 2; row++)
        {
            for (int col = 0; col < board.ColumnCount - 2; col++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row + 1, col + 1) == player &&
                    board.GetPiece(row + 2, col + 2) == player &&
                    (row == 0 || col == 0 || board.GetPiece(row - 1, col - 1) != nextPlayer) &&
                    (row + 3 == board.RowCount || col + 3 == board.ColumnCount || board.GetPiece(row + 3, col + 3) != nextPlayer))
                {
                    count++;
                }
            }
        }

        // Check diagonal (bottom-left to top-right)
        for (int row = 2; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount - 2; col++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row - 1, col + 1) == player &&
                    board.GetPiece(row - 2, col + 2) == player &&
                    (row == board.RowCount - 1 || col == 0 || board.GetPiece(row + 1, col - 1) != nextPlayer) &&
                    (row - 3 < 0 || col + 3 == board.ColumnCount || board.GetPiece(row - 3, col + 3) != nextPlayer))
                {
                    count++;
                }
            }
        }
        // Check vertical
        for (int col = 0; col < board.ColumnCount; col++)
        {
            for (int row = 0; row < board.RowCount - 2; row++)
            {
                if (board.GetPiece(row, col) == player &&
                    board.GetPiece(row + 1, col) == player &&
                    board.GetPiece(row + 2, col) == player &&
                    (row == 0 || board.GetPiece(row - 1, col) != nextPlayer)
                    )
                {
                    count++;
                }
            }
        }
        return count;
    }

    private int ScoreMove(GameTree tree)
    {
        var board = tree.Board;
        var winner = board.CheckWinner();
        var nextPlayer = (aiPlayerNumber == 2) ? 1 : 2;
        if (winner > 0)
        {
            return winner == aiPlayerNumber ? winPoints : -winPoints;
        }

        // No winner so need to approximate value.
        var score = 0;

        // This re-does a lot of work. Can probably
        // memoize and then compute a diff, or something.
        var twoInARows = CountTwoTogethers(board, aiPlayerNumber);
        var opponentTwoInARows = CountTwoTogethers(board, nextPlayer);

        var threeInARows = CountThreeTogethers(board, aiPlayerNumber);
        var opponentThreeInARows = CountThreeTogethers(board, nextPlayer);
        score += threeInARows * threeInARowPoints;
        score -= opponentThreeInARows * threeInARowPoints;
        score += twoInARows * twoInARowPoints;
        score -= opponentTwoInARows * twoInARowPoints;

        // Small individual column weighting for when all other things are equal
        score += ColumnWeight(GetMoveColumn(tree.Move));

        return score;
    }

    private int MiniMax(GameTree tree, int alpha, int beta, bool isMaximizingPlayer)
    {
        var treeHash = hashBoardTree(tree);
        // Terminal nodes.
        if (tree.Depth == maxDepth || tree.Board.CheckWinner() > 0 || tree.Board.IsFull())
        {
            tree.Score = ScoreMove(tree);
            storedBoardHashes[treeHash] = (tree.Score, tree.Depth, HashType.Exact);
            return tree.Score;
        }

        var oldAlpha = alpha;
        var oldBeta = beta;

        var wasCached = storedBoardHashes.TryGetValue(treeHash, out var storedHash);
        if (wasCached && storedHash.Item2 <= tree.Depth)
        {
            switch (storedHash.Item3)
            {
                case HashType.Exact:
                    {
                        tree.Score = storedHash.Item1;
                        return storedHash.Item1;
                    }
                case HashType.UpperBound:
                    beta = Math.Min(beta, storedHash.Item1);
                    break;
                case HashType.LowerBound:
                    alpha = Math.Max(alpha, storedHash.Item1);
                    break;
            }

            if (alpha >= beta)
            {
                tree.Score = storedHash.Item1;
                return storedHash.Item1;
            }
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
            child.Score = MiniMax(child, alpha, beta, !isMaximizingPlayer);
            value = minmaxfunc(value, child.Score);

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
        var boundType = (value <= oldAlpha) ? HashType.UpperBound : (value >= oldBeta) ? HashType.LowerBound : HashType.Exact;

        storedBoardHashes[treeHash] = (tree.Score, tree.Depth, boundType);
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
