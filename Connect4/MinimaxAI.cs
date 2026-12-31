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
        public int Winner { get; }

        public int Depth { get; }
        public int Player { get; }

        public GameTree(GameBoard board, int player)
        {
            Board = board;
            Winner = board.CheckWinner();
            Depth = 0;
            Player = player;
        }
        public GameTree(GameBoard board, int player, int move, int depth)
        {
            Board = board;
            Winner = board.CheckWinner();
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

    // board hash -> (score, depth, bound type)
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
    private static int ColumnWeight(int column) => 3 - Math.Abs(3 - column);
    private static readonly (int Row, int Col)[] directions = [(0, 1), (1, 0), (1, 1), (1, -1)];

    private static (int Two, int Three) CountLines(GameBoard board, int player, int row, int col, bool onlyLineStarts = false)
    {
        if (board.GetPiece(row, col) != player)
        {
            return (0, 0);
        }

        var two = 0;
        var three = 0;
        foreach (var (dRow, dCol) in directions)
        {
            if (onlyLineStarts)
            {
                var previousRow = row - dRow;
                var previousCol = col - dCol;
                if (previousRow >= 0 && previousRow < board.RowCount && previousCol >= 0 && previousCol < board.ColumnCount
                    && board.GetPiece(previousRow, previousCol) == player)
                {
                    continue;
                }
            }

            var length = 1 + CountInDirection(board, player, row, col, dRow, dCol)
                + (onlyLineStarts ? 0 : CountInDirection(board, player, row, col, -dRow, -dCol));
            if (length == 2)
            {
                two++;
            }
            else if (length == 3)
            {
                three++;
            }
        }
        return (two, three);
    }

    private static int CountInDirection(GameBoard board, int player, int row, int col, int dRow, int dCol)
    {
        var count = 0;
        for (int distance = 1; distance <= 3; distance++)
        {
            var newRow = row + distance * dRow;
            var newCol = col + distance * dCol;
            if (newRow < 0 || newRow >= board.RowCount || newCol < 0 || newCol >= board.ColumnCount
                || board.GetPiece(newRow, newCol) != player)
            {
                break;
            }
            count++;
        }
        return count;
    }

    private static int ScoreBoard(GameBoard board)
    {
        var score = 0;
        for (int row = 0; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount; col++)
            {
                var player = board.GetPiece(row, col);
                if (player == 0)
                {
                    continue;
                }

                var playerSign = player == aiPlayerNumber ? 1 : -1;
                var (two, three) = CountLines(board, player, row, col, true);
                score += playerSign * (ColumnWeight(col) + two * twoInARowPoints + three * threeInARowPoints);
            }
        }
        return score;
    }

    private int MiniMax(GameTree tree, int alpha, int beta, bool isMaximizingPlayer)
    {
        var treeHash = hashBoardTree(tree);
        // Terminal nodes.
        if (tree.Depth == maxDepth || tree.Winner > 0 || tree.Board.IsFull())
        {
            tree.Score = tree.Winner > 0 ? (tree.Winner == aiPlayerNumber ? winPoints : -winPoints) : ScoreBoard(tree.Board);
            storedBoardHashes[treeHash] = (tree.Score, tree.Depth, HashType.Exact);
            return tree.Score;
        }

        var wasCached = storedBoardHashes.TryGetValue(treeHash, out var storedHash);
        if (wasCached && storedHash.Item2 == tree.Depth)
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

        // A cutoff at a cached bound does not establish an exact score.
        var searchAlpha = alpha;
        var searchBeta = beta;

        var validMoves = GetValidMoves(tree.Board);
        foreach (var move in validMoves)
        {
            var newBoard = tree.Board.Clone();
            var nextPlayer = (tree.Player == 2) ? 1 : 2;
            newBoard.DropPiece(move, nextPlayer);
            var child = new GameTree(newBoard, nextPlayer, move, tree.Depth + 1);
            tree.Children.Add(child);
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
        var boundType = (value <= searchAlpha) ? HashType.UpperBound : (value >= searchBeta) ? HashType.LowerBound : HashType.Exact;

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
