# Connect-4 Game

A terminal-based Connect-4 game written in C# with .NET 10, designed for easy AI extension.

## Features

- Terminal-based gameplay (no graphics/assets)
- Multiple game modes:
  - Human vs Random AI
  - AI vs AI
  - Human vs Human
- Clean, extensible architecture
- Comprehensive unit tests

## Project Structure

```
Connect4/
├── GameBoard.cs          # Game board logic and win detection
├── Game.cs              # Game state and turn management
├── IPlayer.cs           # Player interface for AI/Human extensibility
├── HumanPlayer.cs       # Human player implementation
├── RandomAI.cs          # Simple random AI strategy
├── GameMenu.cs          # Menu and game orchestration
├── Program.cs           # Entry point
├── Connect4.Tests/      # Unit tests
│   ├── GameBoardTests.cs
│   ├── GameTests.cs
│   └── RandomAITests.cs
```

## Running the Game

```bash
cd Connect4
dotnet run
```

## Running Tests

```bash
cd Connect4/Connect4.Tests
dotnet test
```

## Creating Your Own AI

The project uses the **Strategy Pattern** to make it extremely easy to create custom AI players. Here's how:

### Step 1: Create a New AI Class

Create a new file `MyCustomAI.cs`:

```csharp
using Connect4;

public class MyCustomAI : IPlayer
{
    public string Name { get; }

    public MyCustomAI(string name = "My Custom AI")
    {
        Name = name;
    }

    public int GetMove(GameBoard board)
    {
        // Your AI logic here
        // Return a column number (0-6) that is a valid move
        
        // Example: Return the first valid move found
        for (int col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
                return col;
        }
        
        throw new InvalidOperationException("No valid moves available");
    }
}
```

### Step 2: Use Your AI in the Game

Modify `GameMenu.cs` to include your AI:

```csharp
// Add a new menu option
case 4:
    PlayGame(new HumanPlayer("You"), new MyCustomAI());
    break;
```

### Step 3: Test Your AI

Write tests in `Connect4.Tests/MyCustomAITests.cs`:

```csharp
using Connect4;
using Xunit;

public class MyCustomAITests
{
    [Fact]
    public void GetMove_ReturnsValidMove()
    {
        var board = new GameBoard();
        var ai = new MyCustomAI();
        
        int move = ai.GetMove(board);
        
        Assert.True(board.IsValidMove(move));
    }
}
```

## GameBoard API

The `GameBoard` class provides these methods for your AI to analyze the board:

```csharp
// Properties
int RowCount { get; }              // Number of rows (6)
int ColumnCount { get; }           // Number of columns (7)

// Methods
bool IsValidMove(int column)       // Check if column is playable
int DropPiece(int column, int player)  // Drop piece, returns row
int GetPiece(int row, int col)     // Get piece at position (0 = empty, 1 = player1, 2 = player2)
bool IsFull()                       // Check if board is full
int CheckWinner()                   // Returns 0 (no winner), 1, or 2
void Reset()                        // Clear the board
```

## Example: Building a Smarter AI

Here's a example of a "Greedy AI" that tries to win immediately or block opponent:

```csharp
public class GreedyAI : RandomAI
{
    public GreedyAI(string name = "Greedy AI") : base(name) { }

    public override int GetMove(GameBoard board)
    {
        // Try to win
        for (int col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
            {
                var testBoard = CloneBoard(board);
                testBoard.DropPiece(col, 1);
                if (testBoard.CheckWinner() == 1)
                    return col;
            }
        }

        // Try to block opponent
        for (int col = 0; col < board.ColumnCount; col++)
        {
            if (board.IsValidMove(col))
            {
                var testBoard = CloneBoard(board);
                testBoard.DropPiece(col, 2);
                if (testBoard.CheckWinner() == 2)
                    return col;
            }
        }

        // Fall back to random
        return base.GetMove(board);
    }

    private GameBoard CloneBoard(GameBoard original)
    {
        // Simple clone for analysis
        // Note: GameBoard doesn't have a public Clone method,
        // so you'd need to add one or implement this differently
        throw new NotImplementedException();
    }
}
```

## Class Responsibilities

- **GameBoard**: Manages piece placement, win detection, and board state
- **Game**: Orchestrates turns, tracks current player, and game status
- **IPlayer**: Interface for any player type (human or AI)
- **HumanPlayer**: Prompts user for column input
- **RandomAI**: Makes random valid moves
- **GameMenu**: Provides CLI interface and game selection

## Testing Strategy

Tests focus on critical functionality:
- Board operations (piece placement, stacking, win conditions)
- Game flow (player alternation, game state)
- AI behavior (valid moves, deterministic testing)

Tests use xUnit and are designed to be simple and maintainable.
