using SnakeGame.Core;

namespace SnakeGame.ConsoleApp;

public sealed class ConsoleInputReader : IInputReader
{
    public Direction? ReadDirection()
    {
        if (!System.Console.KeyAvailable)
        {
            return null;
        }

        return System.Console.ReadKey(intercept: true).Key switch
        {
            ConsoleKey.UpArrow or ConsoleKey.W => Direction.Up,
            ConsoleKey.DownArrow or ConsoleKey.S => Direction.Down,
            ConsoleKey.LeftArrow or ConsoleKey.A => Direction.Left,
            ConsoleKey.RightArrow or ConsoleKey.D => Direction.Right,
            _ => null
        };
    }

    public void WaitForExit()
    {
        System.Console.ReadKey(intercept: true);
    }
}
