namespace SnakeGame.Core;

public sealed record GameSettings
{
    public GameSettings(BoardSize boardSize, int initialSnakeLength, TimeSpan tickDuration)
    {
        if (initialSnakeLength < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(initialSnakeLength), "Snake must have at least one segment.");
        }

        if (tickDuration <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(tickDuration), "Tick duration must be greater than zero.");
        }

        BoardSize = boardSize;
        InitialSnakeLength = initialSnakeLength;
        TickDuration = tickDuration;
    }

    public static GameSettings Default { get; } = new(
        new BoardSize(width: 32, height: 16),
        initialSnakeLength: 5,
        tickDuration: TimeSpan.FromMilliseconds(160));

    public BoardSize BoardSize { get; }

    public int InitialSnakeLength { get; }

    public TimeSpan TickDuration { get; }
}
