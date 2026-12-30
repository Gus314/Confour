using Connect4;

namespace Connect4.Tests;

public class GameBoardTests
{
    [Fact]
    public void NewBoard_AllPositionsEmpty()
    {
        var board = new GameBoard();
        
        for (int row = 0; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount; col++)
            {
                Assert.Equal(0, board.GetPiece(row, col));
            }
        }
    }

    [Fact]
    public void IsValidMove_EmptyColumn_ReturnsTrue()
    {
        var board = new GameBoard();
        
        for (int col = 0; col < board.ColumnCount; col++)
        {
            Assert.True(board.IsValidMove(col));
        }
    }

    [Fact]
    public void IsValidMove_InvalidColumn_ReturnsFalse()
    {
        var board = new GameBoard();
        
        Assert.False(board.IsValidMove(-1));
        Assert.False(board.IsValidMove(7));
    }

    [Fact]
    public void DropPiece_ValidColumn_PlacesPieceAtBottom()
    {
        var board = new GameBoard();
        
        int row = board.DropPiece(0, 1);
        
        Assert.Equal(5, row); // Bottom row in 6-row board
        Assert.Equal(1, board.GetPiece(5, 0));
    }

    [Fact]
    public void DropPiece_MultipleInSameColumn_StacksPieces()
    {
        var board = new GameBoard();
        
        int row1 = board.DropPiece(0, 1);
        int row2 = board.DropPiece(0, 2);
        int row3 = board.DropPiece(0, 1);
        
        Assert.Equal(5, row1);
        Assert.Equal(4, row2);
        Assert.Equal(3, row3);
        
        Assert.Equal(1, board.GetPiece(5, 0));
        Assert.Equal(2, board.GetPiece(4, 0));
        Assert.Equal(1, board.GetPiece(3, 0));
    }

    [Fact]
    public void DropPiece_FullColumn_ThrowsException()
    {
        var board = new GameBoard();
        
        for (int i = 0; i < 6; i++)
        {
            board.DropPiece(0, 1);
        }
        
        Assert.Throws<InvalidOperationException>(() => board.DropPiece(0, 1));
    }

    [Fact]
    public void CheckWinner_HorizontalWin_ReturnsWinner()
    {
        var board = new GameBoard();
        
        board.DropPiece(0, 1);
        board.DropPiece(0, 2);
        board.DropPiece(1, 1);
        board.DropPiece(1, 2);
        board.DropPiece(2, 1);
        board.DropPiece(2, 2);
        board.DropPiece(3, 1); // Winning move
        
        Assert.Equal(1, board.CheckWinner());
    }

    [Fact]
    public void CheckWinner_VerticalWin_ReturnsWinner()
    {
        var board = new GameBoard();
        
        board.DropPiece(0, 1);
        board.DropPiece(1, 1);
        board.DropPiece(0, 1);
        board.DropPiece(1, 1);
        board.DropPiece(0, 1);
        board.DropPiece(1, 1);
        board.DropPiece(0, 1); // Fourth in vertical line
        
        Assert.Equal(1, board.CheckWinner());
    }

    [Fact]
    public void CheckWinner_DiagonalWinUp_ReturnsWinner()
    {
        var board = new GameBoard();
        
        // Build a simple diagonal win: (5,0), (4,1), (3,2), (2,3) for player 1
        // Row 5, Col 0: Player 1
        board.DropPiece(0, 1);
        
        // Row 5, Col 1: Player 2, then Row 4, Col 1: Player 1
        board.DropPiece(1, 2);
        board.DropPiece(1, 1);
        
        // Row 5, Col 2: Player 2, Row 4, Col 2: Player 2, Row 3, Col 2: Player 1
        board.DropPiece(2, 2);
        board.DropPiece(2, 2);
        board.DropPiece(2, 1);
        
        // Row 5, Col 3: Player 2, Row 4, Col 3: Player 2, Row 3, Col 3: Player 2, Row 2, Col 3: Player 1 (winning move)
        board.DropPiece(3, 2);
        board.DropPiece(3, 2);
        board.DropPiece(3, 2);
        board.DropPiece(3, 1); // This should create a diagonal win
        
        Assert.Equal(1, board.CheckWinner());
    }

    [Fact]
    public void IsFull_AllColumnsFilled_ReturnsTrue()
    {
        var board = new GameBoard();
        
        for (int col = 0; col < board.ColumnCount; col++)
        {
            for (int row = 0; row < board.RowCount; row++)
            {
                board.DropPiece(col, 1);
            }
        }
        
        Assert.True(board.IsFull());
    }

    [Fact]
    public void IsFull_OneSpaceRemaining_ReturnsFalse()
    {
        var board = new GameBoard();
        
        for (int col = 0; col < board.ColumnCount; col++)
        {
            for (int row = 0; row < board.RowCount; row++)
            {
                if (col == 3 && row == 0)
                    continue;
                
                board.DropPiece(col, 1);
            }
        }
        
        Assert.False(board.IsFull());
    }

    [Fact]
    public void Reset_ClearsBoard()
    {
        var board = new GameBoard();
        
        board.DropPiece(0, 1);
        board.DropPiece(1, 2);
        board.DropPiece(2, 1);
        
        board.Reset();
        
        for (int row = 0; row < board.RowCount; row++)
        {
            for (int col = 0; col < board.ColumnCount; col++)
            {
                Assert.Equal(0, board.GetPiece(row, col));
            }
        }
    }
}
