using System.Diagnostics;
using SnakeGame.Core;

namespace SnakeGame.ConsoleApp;

public sealed class ConsoleGameRunner
{
    private readonly SnakeGame.Core.SnakeGame _game;
    private readonly GameSettings _settings;
    private readonly IConsoleRenderer _renderer;
    private readonly IInputReader _inputReader;

    public ConsoleGameRunner(
        SnakeGame.Core.SnakeGame game,
        GameSettings settings,
        IConsoleRenderer renderer,
        IInputReader inputReader)
    {
        _game = game ?? throw new ArgumentNullException(nameof(game));
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        _inputReader = inputReader ?? throw new ArgumentNullException(nameof(inputReader));
    }

    public void Run()
    {
        _renderer.Prepare(_game.Snapshot.BoardSize);
        _renderer.Render(_game.Snapshot);

        while (!_game.Snapshot.IsFinished)
        {
            ReadInputUntilNextTick();
            _renderer.Render(_game.Tick());
        }

        _renderer.ShowResult(_game.Snapshot);
        _inputReader.WaitForExit();
    }

    private void ReadInputUntilNextTick()
    {
        var stopwatch = Stopwatch.StartNew();

        while (stopwatch.Elapsed < _settings.TickDuration)
        {
            var direction = _inputReader.ReadDirection();

            if (direction is not null)
            {
                _game.TryChangeDirection(direction.Value);
            }

            Thread.Sleep(millisecondsTimeout: 1);
        }
    }
}
