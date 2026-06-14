using SnakeGame.Core;
using Xunit;

namespace SnakeGame.Core.Tests;

public sealed class SnakeGameTests
{
    [Fact]
    public void Tick_moves_snake_in_current_direction()
    {
        var game = CreateGame(foodPositions: new Position(1, 1));

        var snapshot = game.Tick();

        Assert.Equal(new Position(6, 4), snapshot.Head);
        Assert.Equal(Direction.Right, snapshot.Direction);
        Assert.Equal(3, snapshot.Snake.Count);
        Assert.Equal(GameStatus.Running, snapshot.Status);
    }

    [Fact]
    public void Change_direction_rejects_immediate_reverse()
    {
        var game = CreateGame(foodPositions: new Position(1, 1));

        var directionChanged = game.TryChangeDirection(Direction.Left);
        var snapshot = game.Tick();

        Assert.False(directionChanged);
        Assert.Equal(Direction.Right, snapshot.Direction);
        Assert.Equal(new Position(6, 4), snapshot.Head);
    }

    [Fact]
    public void Change_direction_accepts_only_one_turn_before_next_tick()
    {
        var game = CreateGame(foodPositions: new Position(1, 1));

        var firstTurnAccepted = game.TryChangeDirection(Direction.Up);
        var secondTurnAccepted = game.TryChangeDirection(Direction.Left);
        var snapshot = game.Tick();

        Assert.True(firstTurnAccepted);
        Assert.False(secondTurnAccepted);
        Assert.Equal(Direction.Up, snapshot.Direction);
        Assert.Equal(new Position(5, 3), snapshot.Head);
    }

    [Fact]
    public void Tick_grows_snake_and_increases_score_when_food_is_eaten()
    {
        var game = CreateGame(
            foodPositions: new[]
            {
                new Position(6, 4),
                new Position(7, 4)
            });

        var snapshot = game.Tick();

        Assert.Equal(1, snapshot.Score);
        Assert.Equal(4, snapshot.Snake.Count);
        Assert.Equal(new Position(6, 4), snapshot.Head);
        Assert.Equal(new Position(7, 4), snapshot.Food);
        Assert.Equal(GameStatus.Running, snapshot.Status);
    }

    [Fact]
    public void Tick_ends_game_when_snake_hits_wall()
    {
        var game = CreateGame(
            boardSize: new BoardSize(width: 7, height: 7),
            initialSnakeLength: 1,
            foodPositions: new Position(1, 1));

        game.Tick();
        game.Tick();
        var snapshot = game.Tick();

        Assert.Equal(GameStatus.GameOver, snapshot.Status);
        Assert.True(snapshot.IsFinished);
    }

    [Fact]
    public void Food_generator_never_places_food_on_snake()
    {
        var boardSize = new BoardSize(width: 6, height: 6);
        var occupiedPositions = new HashSet<Position>
        {
            new(1, 1),
            new(2, 1),
            new(3, 1)
        };
        var generator = new RandomFoodPositionGenerator(new Random(seed: 1));

        var food = generator.NextFoodPosition(boardSize, occupiedPositions);

        Assert.DoesNotContain(food, occupiedPositions);
        Assert.True(boardSize.ContainsPlayableArea(food));
    }

    private static SnakeGame.Core.SnakeGame CreateGame(
        Position foodPositions,
        BoardSize? boardSize = null,
        int initialSnakeLength = 3)
    {
        return CreateGame(new[] { foodPositions }, boardSize, initialSnakeLength);
    }

    private static SnakeGame.Core.SnakeGame CreateGame(
        IEnumerable<Position> foodPositions,
        BoardSize? boardSize = null,
        int initialSnakeLength = 3)
    {
        var settings = new GameSettings(
            boardSize ?? new BoardSize(width: 10, height: 8),
            initialSnakeLength,
            TimeSpan.FromMilliseconds(1));

        return new SnakeGame.Core.SnakeGame(settings, new SequenceFoodPositionGenerator(foodPositions));
    }

    private sealed class SequenceFoodPositionGenerator : IFoodPositionGenerator
    {
        private readonly Queue<Position> _positions;

        public SequenceFoodPositionGenerator(IEnumerable<Position> positions)
        {
            _positions = new Queue<Position>(positions);
        }

        public Position NextFoodPosition(BoardSize boardSize, IReadOnlySet<Position> occupiedPositions)
        {
            while (_positions.Count > 0)
            {
                var position = _positions.Dequeue();

                if (boardSize.ContainsPlayableArea(position) && !occupiedPositions.Contains(position))
                {
                    return position;
                }
            }

            throw new InvalidOperationException("No test food positions are available.");
        }
    }
}
