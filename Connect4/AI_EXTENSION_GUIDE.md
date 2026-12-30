# Connect-4 AI Extension Guide

This document explains how to create your own AI player for the Connect-4 game.

## Why This Design?

The project uses the **Strategy Pattern** via the `IPlayer` interface. This means:
- Creating a new AI is just implementing one interface
- Your AI can be used immediately in games
- No changes needed to core game logic
- Easy to test your AI independently

## Quick Start: Create a Winning AI

Here's a complete example of a "Smart AI" that tries to win or block:

### Step 1: Create `SmartAI.cs`

```csharp
using Connect4;

public class SmartAI : IPlayer
{
    private readonly Random _random;

    public string Name { get; }

    public SmartAI(string name = "Smart AI")
    {
        Name = name;
        _random = new Random();
    }

    public int GetMove(GameBoard board)
    {
        // 1. Try to win this turn
        for (int col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
            {
                if (WouldWin(board, col, 1))
                    return col;
            }
        }

        // 2. Try to block opponent from winning
        for (int col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
            {
                if (WouldWin(board, col, 2))
                    return col;
            }
        }

        // 3. Prefer center columns (more winning opportunities)
        var centerCols = new[] { 3, 2, 4, 1, 5, 0, 6 };
        foreach (var col in centerCols)
        {
            if (board.IsValidMove(col))
                return col;
        }

        throw new InvalidOperationException("No valid moves");
    }

    private bool WouldWin(GameBoard board, int col, int player)
    {
        var testBoard = CloneBoard(board);
        testBoard.DropPiece(col, player);
        return testBoard.CheckWinner() == player;
    }

    private GameBoard CloneBoard(GameBoard original)
    {
        var clone = new GameBoard();
        
        for (int row = 0; row < original.RowCount; row++)
        {
            for (int col = 0; col < original.ColumnCount; col++)
            {
                int piece = original.GetPiece(row, col);
                if (piece != 0)
                {
                    // Simulate the piece drop to get it in the right spot
                    // This is a bit hacky but works for cloning
                    clone.DropPiece(col, piece);
                }
            }
        }
        
        return clone;
    }
}
```

### Step 2: Use It In a Game

Add to `GameMenu.cs`:

```csharp
Console.WriteLine("5. Human vs Smart AI");
// ... in the switch statement:
case 5:
    PlayGame(new HumanPlayer("You"), new SmartAI());
    break;
```

### Step 3: Test Your AI

Create `SmartAITests.cs` in the test project:

```csharp
using Connect4;

namespace Connect4.Tests;

public class SmartAITests
{
    [Fact]
    public void GetMove_ReturnsValidMove()
    {
        var board = new GameBoard();
        var ai = new SmartAI();
        
        int move = ai.GetMove(board);
        
        Assert.True(board.IsValidMove(move));
    }

    [Fact]
    public void GetMove_WinsWhenPossible()
    {
        var board = new GameBoard();
        
        // Set up: AI (player 1) can win by playing column 3
        board.DropPiece(0, 1);
        board.DropPiece(1, 2);
        board.DropPiece(1, 1);
        board.DropPiece(2, 2);
        board.DropPiece(2, 1);
        board.DropPiece(0, 2);
        
        var ai = new SmartAI();
        int move = ai.GetMove(board);
        
        Assert.Equal(3, move);
    }

    [Fact]
    public void GetMove_BlocksOpponentWhenMustWin()
    {
        var board = new GameBoard();
        
        // Set up: opponent (player 2) can win, AI must block
        board.DropPiece(0, 2);
        board.DropPiece(1, 1);
        board.DropPiece(1, 2);
        board.DropPiece(2, 1);
        board.DropPiece(2, 2);
        
        var ai = new SmartAI();
        int move = ai.GetMove(board);
        
        // AI should block at column 3
        Assert.Equal(3, move);
    }
}
```

## Understanding the GameBoard API

Your AI has access to these methods to analyze the board:

```csharp
public class GameBoard
{
    // Basic queries
    public int RowCount { get; }              // 6
    public int ColumnCount { get; }           // 7
    
    // Check if move is legal
    public bool IsValidMove(int column)
    
    // For testing moves without committing
    public int GetPiece(int row, int column)  // Returns 0 (empty), 1, or 2
    
    // Check game state (non-destructive!)
    public int CheckWinner()                   // 0=none, 1=p1, 2=p2
    public bool IsFull()
    
    // These modify the board (don't use in lookahead):
    public int DropPiece(int column, int player)
    public void Reset()
}
```

## Strategy Ideas

### Random AI (Provided)
- Chooses from valid moves at random
- Good baseline for testing

### Greedy AI (Medium)
- Wins if possible this turn
- Blocks opponent if they can win
- Random fallback

### Smart AI (Hard)
- Wins if possible
- Blocks opponent wins
- Prefers center columns
- Could add lookahead for better positions

### Minimax AI (Expert)
- Uses game tree search
- Evaluates all possible futures
- Very computationally expensive but optimal

## Tips for Writing AI

1. **Always return a valid move** - check with `board.IsValidMove(col)` first
2. **Don't modify the board** - use `GetPiece()` to read, not `DropPiece()`
3. **Clone carefully** - when doing lookahead, create a proper copy
4. **Think about performance** - deep lookahead gets expensive fast
5. **Test thoroughly** - especially edge cases like full columns

## Common Mistakes

❌ **Wrong**: 
```csharp
board.DropPiece(col, 1);  // This modifies the board!
if (board.CheckWinner() == 1) return col;
```

✅ **Right**:
```csharp
var testBoard = CloneBoard(board);
testBoard.DropPiece(col, 1);  // Test on a copy
if (testBoard.CheckWinner() == 1) return col;
```

## Running Tournaments

Once you have multiple AIs, you can test them against each other:

```csharp
var ai1 = new SmartAI("Strategy A");
var ai2 = new SmartAI("Strategy B");
var game = new Game(ai1, ai2);

while (!game.IsGameOver)
    game.PlayTurn();

Console.WriteLine($"Winner: {game.Winner}");
```

## Performance Optimization

For more complex AI, consider:
- **Memoization**: Cache board evaluations
- **Alpha-Beta Pruning**: Stop exploring bad branches early
- **Iterative Deepening**: Search deeper incrementally
- **Bitboards**: Use integers instead of arrays for board state

But start simple! Random AI and Greedy AI are surprisingly good baselines.
