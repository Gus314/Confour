namespace Connect4;

public interface IPlayer
{
    string Name { get; }
    int GetMove(GameBoard board);
}
