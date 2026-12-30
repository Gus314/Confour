using Connect4;

namespace Connect4.Tests;

public class GameIntegrationTests
{
    [Fact]
    public void GameFlow_AIVsAI_Completes()
    {
        var ai1 = new RandomAI("AI1");
        var ai2 = new RandomAI("AI2");
        var game = new Game(ai1, ai2);
        
        int maxTurns = 1000;
        int turn = 0;
        
        while (!game.IsGameOver && turn < maxTurns)
        {
            game.PlayTurn();
            turn++;
        }
        
        // Game should complete eventually
        Assert.True(game.IsGameOver);
        Assert.True(turn < maxTurns);
    }

    [Fact]
    public void GameFlow_MultipleGames_EachCompletesIndependently()
    {
        var results = new List<int>();
        
        for (int i = 0; i < 5; i++)
        {
            var game = new Game(new RandomAI("AI1"), new RandomAI("AI2"));
            int turn = 0;
            
            while (!game.IsGameOver && turn < 1000)
            {
                game.PlayTurn();
                turn++;
            }
            
            results.Add(game.GameState);
        }
        
        // All games completed
        Assert.Equal(5, results.Count);
        Assert.True(results.All(r => r != 0)); // All have a final state
    }

    [Fact]
    public void GameReset_AllowsMultipleGames()
    {
        var game = new Game(new RandomAI("AI1"), new RandomAI("AI2"));
        
        // Play first game
        while (!game.IsGameOver)
            game.PlayTurn();
        
        var firstGameState = game.GameState;
        Assert.True(game.IsGameOver);
        
        // Reset and play another
        game.Reset();
        Assert.False(game.IsGameOver);
        Assert.Equal(1, game.CurrentPlayer);
        
        while (!game.IsGameOver)
            game.PlayTurn();
        
        // Both games completed
        Assert.NotEqual(0, game.GameState);
    }
}

