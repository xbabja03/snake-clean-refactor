using SnakeGame.Core;

namespace SnakeGame.ConsoleApp;

public interface IConsoleRenderer
{
    void Prepare(BoardSize boardSize);

    void Render(GameSnapshot snapshot);

    void ShowResult(GameSnapshot snapshot);
}
