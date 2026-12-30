using Connect4;

namespace Connect4.Tests;

public class GameTests
{
    [Fact]
    public void NewGame_IsNotOver()
    {
        var player1 = new RandomAI("AI1");
        var player2 = new RandomAI("AI2");
        var game = new Game(player1, player2);
        
        Assert.False(game.IsGameOver);
        Assert.Equal(0, game.GameState);
    }

    [Fact]
    public void NewGame_Player1StartsFirst()
    {
        var player1 = new RandomAI("AI1");
        var player2 = new RandomAI("AI2");
        var game = new Game(player1, player2);
        
        Assert.Equal(1, game.CurrentPlayer);
    }

    [Fact]
    public void PlayTurn_AlternatesPlayers()
    {
        var player1 = new RandomAI("AI1");
        var player2 = new RandomAI("AI2");
        var game = new Game(player1, player2);
        
        Assert.Equal(1, game.CurrentPlayer);
        game.PlayTurn();
        Assert.Equal(2, game.CurrentPlayer);
        game.PlayTurn();
        Assert.Equal(1, game.CurrentPlayer);
    }

    [Fact]
    public void Reset_ClearsGameState()
    {
        var player1 = new RandomAI("AI1");
        var player2 = new RandomAI("AI2");
        var game = new Game(player1, player2);
        
        game.PlayTurn();
        game.PlayTurn();
        
        game.Reset();
        
        Assert.Equal(1, game.CurrentPlayer);
        Assert.False(game.IsGameOver);
        Assert.Equal(0, game.GameState);
    }

    [Fact]
    public void GameState_ReflectsWinner()
    {
        var board = new GameBoard();
        
        // Set up a winning position for player 1
        board.DropPiece(0, 1);
        board.DropPiece(0, 2);
        board.DropPiece(1, 1);
        board.DropPiece(1, 2);
        board.DropPiece(2, 1);
        board.DropPiece(2, 2);
        
        // Create a mock player for testing
        var player1 = new DeterministicAI("AI1", new[] { 3 });
        var player2 = new DeterministicAI("AI2", new[] { 0, 0, 0, 0 });
        
        var game = new Game(player1, player2);
        
        while (!game.IsGameOver)
        {
            game.PlayTurn();
        }
        
        Assert.True(game.IsGameOver);
        Assert.Equal(1, game.GameState);
    }
}

// Helper class for deterministic testing
public class DeterministicAI : IPlayer
{
    private readonly int[] _moves;
    private int _moveIndex = 0;

    public string Name { get; }

    public DeterministicAI(string name, int[] moves)
    {
        Name = name;
        _moves = moves;
    }

    public int GetMove(GameBoard board)
    {
        int move = _moves[_moveIndex % _moves.Length];
        _moveIndex++;
        return move;
    }
}
