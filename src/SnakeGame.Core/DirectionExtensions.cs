namespace SnakeGame.Core;

public static class DirectionExtensions
{
    public static bool IsOppositeOf(this Direction direction, Direction otherDirection)
    {
        return direction switch
        {
            Direction.Up => otherDirection == Direction.Down,
            Direction.Down => otherDirection == Direction.Up,
            Direction.Left => otherDirection == Direction.Right,
            Direction.Right => otherDirection == Direction.Left,
            _ => false
        };
    }
}
