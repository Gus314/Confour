namespace Connect4;

public class GameBoard
{
    private const int Rows = 6;
    private const int Columns = 7;

    private readonly int[,] _board;

    public int RowCount => Rows;
    public int ColumnCount => Columns;

    public GameBoard()
    {
        _board = new int[Rows, Columns];
    }

    public GameBoard Clone()
    {
        var clone = new GameBoard();
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                clone._board[row, col] = _board[row, col];
            }
        }
        return clone;
    }

    public bool IsValidMove(int column)
    {
        if (column < 0 || column >= Columns)
            return false;

        return _board[0, column] == 0;
    }

    public int DropPiece(int column, int player)
    {
        if (!IsValidMove(column))
            throw new InvalidOperationException($"Column {column} is full or invalid");

        for (int row = Rows - 1; row >= 0; row--)
        {
            if (_board[row, column] == 0)
            {
                _board[row, column] = player;
                return row;
            }
        }

        throw new InvalidOperationException($"Column {column} is full");
    }

    public int GetPiece(int row, int column)
    {
        if (row < 0 || row >= Rows || column < 0 || column >= Columns)
            throw new ArgumentOutOfRangeException("Position out of bounds");

        return _board[row, column];
    }

    public bool IsFull()
    {
        for (int col = 0; col < Columns; col++)
        {
            if (_board[0, col] == 0)
                return false;
        }
        return true;
    }

    public int CheckWinner()
    {
        // Check horizontal
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col <= Columns - 4; col++)
            {
                if (IsLine(row, col, 0, 1))
                    return _board[row, col];
            }
        }

        // Check vertical
        for (int col = 0; col < Columns; col++)
        {
            for (int row = 0; row <= Rows - 4; row++)
            {
                if (IsLine(row, col, 1, 0))
                    return _board[row, col];
            }
        }

        // Check diagonal (top-left to bottom-right)
        for (int row = 0; row <= Rows - 4; row++)
        {
            for (int col = 0; col <= Columns - 4; col++)
            {
                if (IsLine(row, col, 1, 1))
                    return _board[row, col];
            }
        }

        // Check diagonal (top-right to bottom-left)
        for (int row = 0; row <= Rows - 4; row++)
        {
            for (int col = 3; col < Columns; col++)
            {
                if (IsLine(row, col, 1, -1))
                    return _board[row, col];
            }
        }

        return 0;
    }

    private bool IsLine(int startRow, int startCol, int rowDelta, int colDelta)
    {
        int player = _board[startRow, startCol];
        if (player == 0)
            return false;

        for (int i = 1; i < 4; i++)
        {
            int row = startRow + (i * rowDelta);
            int col = startCol + (i * colDelta);
            if (_board[row, col] != player)
                return false;
        }

        return true;
    }

    public void Reset()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                _board[row, col] = 0;
            }
        }
    }

    public override string ToString()
    {
        var sb = new System.Text.StringBuilder();

        for (int row = 0; row < Rows; row++)
        {
            sb.Append("| ");
            for (int col = 0; col < Columns; col++)
            {
                int piece = _board[row, col];
                sb.Append(piece switch
                {
                    0 => ". ",
                    1 => "X ",
                    2 => "O ",
                    _ => "? "
                });
            }
            sb.AppendLine("|");
        }

        sb.Append("+");
        for (int col = 0; col < Columns; col++)
            sb.Append("--");
        sb.AppendLine("+");

        sb.Append("  ");
        for (int col = 0; col < Columns; col++)
            sb.Append($"{col} ");
        sb.AppendLine();

        return sb.ToString();
    }
}
