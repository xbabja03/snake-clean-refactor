using SnakeGame.Core;

namespace SnakeGame.ConsoleApp;

public interface IInputReader
{
    Direction? ReadDirection();

    void WaitForExit();
}
