namespace SnakeGame.Core;

public readonly record struct BoardSize
{
    private const int MinimumSize = 5;

    public BoardSize(int width, int height)
    {
        if (width < MinimumSize)
        {
            throw new ArgumentOutOfRangeException(nameof(width), $"Board width must be at least {MinimumSize}.");
        }

        if (height < MinimumSize)
        {
            throw new ArgumentOutOfRangeException(nameof(height), $"Board height must be at least {MinimumSize}.");
        }

        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    public int PlayableCellCount => (Width - 2) * (Height - 2);

    public bool Contains(Position position)
    {
        return position.X >= 0
            && position.X < Width
            && position.Y >= 0
            && position.Y < Height;
    }

    public bool ContainsPlayableArea(Position position)
    {
        return position.X > 0
            && position.X < Width - 1
            && position.Y > 0
            && position.Y < Height - 1;
    }

    public IEnumerable<Position> PlayablePositions()
    {
        for (var y = 1; y < Height - 1; y++)
        {
            for (var x = 1; x < Width - 1; x++)
            {
                yield return new Position(x, y);
            }
        }
    }
}
