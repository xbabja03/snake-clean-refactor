namespace SnakeGame.Core;

public interface IFoodPositionGenerator
{
    Position NextFoodPosition(BoardSize boardSize, IReadOnlySet<Position> occupiedPositions);
}
