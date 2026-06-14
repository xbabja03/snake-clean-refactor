namespace SnakeGame.Core;

public sealed record GameSnapshot(
    BoardSize BoardSize,
    IReadOnlyList<Position> Snake,
    Position Food,
    Direction Direction,
    int Score,
    GameStatus Status)
{
    public Position Head => Snake[0];

    public bool IsFinished => Status != GameStatus.Running;
}
