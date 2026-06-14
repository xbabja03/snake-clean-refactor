namespace SnakeGame.Core;

public sealed class SnakeGame
{
    private readonly BoardSize _boardSize;
    private readonly IFoodPositionGenerator _foodPositionGenerator;
    private readonly HashSet<Position> _occupiedPositions = new();
    private readonly LinkedList<Position> _snake = new();

    private Direction _direction = Direction.Right;
    private bool _directionChangedInCurrentTick;
    private Position _food;
    private int _score;
    private GameStatus _status = GameStatus.Running;

    public SnakeGame(GameSettings settings, IFoodPositionGenerator foodPositionGenerator)
    {
        ArgumentNullException.ThrowIfNull(settings);
        _foodPositionGenerator = foodPositionGenerator ?? throw new ArgumentNullException(nameof(foodPositionGenerator));
        _boardSize = settings.BoardSize;

        CreateInitialSnake(settings.InitialSnakeLength);
        _food = GenerateFoodPosition();
    }

    public GameSnapshot Snapshot => CreateSnapshot();

    public bool TryChangeDirection(Direction requestedDirection)
    {
        if (_status != GameStatus.Running || _directionChangedInCurrentTick)
        {
            return false;
        }

        if (_direction.IsOppositeOf(requestedDirection))
        {
            return false;
        }

        _direction = requestedDirection;
        _directionChangedInCurrentTick = true;
        return true;
    }

    public GameSnapshot Tick()
    {
        if (_status != GameStatus.Running)
        {
            return CreateSnapshot();
        }

        var nextHead = Head.Move(_direction);
        var willEatFood = nextHead == _food;

        if (HitsWall(nextHead) || HitsSnake(nextHead, willEatFood))
        {
            _status = GameStatus.GameOver;
            _directionChangedInCurrentTick = false;
            return CreateSnapshot();
        }

        MoveSnake(nextHead, willEatFood);
        _directionChangedInCurrentTick = false;
        return CreateSnapshot();
    }

    private Position Head => _snake.First!.Value;

    private Position Tail => _snake.Last!.Value;

    private void CreateInitialSnake(int initialSnakeLength)
    {
        var head = new Position(_boardSize.Width / 2, _boardSize.Height / 2);

        for (var offset = 0; offset < initialSnakeLength; offset++)
        {
            var segment = new Position(head.X - offset, head.Y);
            AddSegmentToTail(segment);
        }
    }

    private void AddSegmentToTail(Position segment)
    {
        if (!_boardSize.ContainsPlayableArea(segment))
        {
            throw new ArgumentException("Initial snake does not fit inside the playable area.");
        }

        _snake.AddLast(segment);
        _occupiedPositions.Add(segment);
    }

    private bool HitsWall(Position position)
    {
        return !_boardSize.ContainsPlayableArea(position);
    }

    private bool HitsSnake(Position nextHead, bool willEatFood)
    {
        if (!_occupiedPositions.Contains(nextHead))
        {
            return false;
        }

        var movesIntoTailThatWillMoveAway = !willEatFood && nextHead == Tail;
        return !movesIntoTailThatWillMoveAway;
    }

    private void MoveSnake(Position nextHead, bool willEatFood)
    {
        if (!willEatFood)
        {
            RemoveTail();
        }

        _snake.AddFirst(nextHead);
        _occupiedPositions.Add(nextHead);

        if (willEatFood)
        {
            _score++;
            PlaceFoodOrFinishGame();
        }
    }

    private void RemoveTail()
    {
        var tail = Tail;
        _snake.RemoveLast();
        _occupiedPositions.Remove(tail);
    }

    private void PlaceFoodOrFinishGame()
    {
        if (_occupiedPositions.Count == _boardSize.PlayableCellCount)
        {
            _status = GameStatus.Won;
            return;
        }

        _food = GenerateFoodPosition();
    }

    private Position GenerateFoodPosition()
    {
        return _foodPositionGenerator.NextFoodPosition(_boardSize, _occupiedPositions);
    }

    private GameSnapshot CreateSnapshot()
    {
        return new GameSnapshot(
            _boardSize,
            _snake.ToArray(),
            _food,
            _direction,
            _score,
            _status);
    }
}
