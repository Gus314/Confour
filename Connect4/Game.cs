namespace Connect4;

public class Game
{
    private readonly GameBoard _board;
    private readonly IPlayer _player1;
    private readonly IPlayer _player2;
    private int _currentPlayer;
    private int _gameState; // 0 = playing, >0 = winner, -1 = draw

    public int CurrentPlayer => _currentPlayer;
    public int GameState => _gameState;
    public string? Winner => _gameState > 0 ? (_gameState == 1 ? _player1.Name : _player2.Name) : null;

    public Game(IPlayer player1, IPlayer player2)
    {
        _board = new GameBoard();
        _player1 = player1;
        _player2 = player2;
        _currentPlayer = 1;
        _gameState = 0;
    }

    public void PlayTurn()
    {
        if (_gameState != 0)
            throw new InvalidOperationException("Game is already over");

        var currentPlayer = _currentPlayer == 1 ? _player1 : _player2;
        int column = currentPlayer.GetMove(_board);
        
        _board.DropPiece(column, _currentPlayer);

        _gameState = _board.CheckWinner();
        if (_gameState == 0 && _board.IsFull())
            _gameState = -1;
        else if (_gameState == 0)
            _currentPlayer = _currentPlayer == 1 ? 2 : 1;
    }

    public bool IsGameOver => _gameState != 0;

    public void Display()
    {
        Console.Clear();
        Console.WriteLine($"{_player1.Name} (X) vs {_player2.Name} (O)");
        Console.WriteLine(_board.ToString());

        if (IsGameOver)
        {
            if (_gameState == -1)
                Console.WriteLine("Game Over: Draw!");
            else
                Console.WriteLine($"Game Over: {Winner} wins!");
        }
        else
        {
            var current = _currentPlayer == 1 ? _player1 : _player2;
            Console.WriteLine($"Current turn: {current.Name}");
        }
    }

    public void Reset()
    {
        _board.Reset();
        _currentPlayer = 1;
        _gameState = 0;
    }
}
