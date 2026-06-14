namespace SnakeGame.Core;

public sealed class RandomFoodPositionGenerator : IFoodPositionGenerator
{
    private readonly Random _random;

    public RandomFoodPositionGenerator()
        : this(Random.Shared)
    {
    }

    public RandomFoodPositionGenerator(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public Position NextFoodPosition(BoardSize boardSize, IReadOnlySet<Position> occupiedPositions)
    {
        var availablePositions = boardSize
            .PlayablePositions()
            .Where(position => !occupiedPositions.Contains(position))
            .ToArray();

        if (availablePositions.Length == 0)
        {
            throw new InvalidOperationException("No free position is available for food.");
        }

        return availablePositions[_random.Next(availablePositions.Length)];
    }
}
