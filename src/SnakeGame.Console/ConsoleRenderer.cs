using SnakeGame.Core;

namespace SnakeGame.ConsoleApp;

public sealed class ConsoleRenderer : IConsoleRenderer
{
    private const char Wall = '■';
    private const char Food = '●';
    private const char Head = '█';
    private const char Body = '■';

    public void Prepare(BoardSize boardSize)
    {
        TryConfigureConsoleWindow(boardSize);
        System.Console.CursorVisible = false;
        System.Console.Clear();
        DrawBorder(boardSize);
    }

    public void Render(GameSnapshot snapshot)
    {
        ClearPlayableArea(snapshot.BoardSize);
        DrawFood(snapshot.Food);
        DrawSnake(snapshot.Snake);
        DrawScore(snapshot);
    }

    public void ShowResult(GameSnapshot snapshot)
    {
        var message = snapshot.Status == GameStatus.Won
            ? $"Vyhral si! Skóre: {snapshot.Score}"
            : $"Game over. Skóre: {snapshot.Score}";

        WriteStatusLine(snapshot.BoardSize, message);
        System.Console.CursorVisible = true;
    }

    private static void TryConfigureConsoleWindow(BoardSize boardSize)
    {
        try
        {
            var neededWidth = boardSize.Width;
            var neededHeight = boardSize.Height + 2;

            if (System.Console.BufferWidth < neededWidth || System.Console.BufferHeight < neededHeight)
            {
                System.Console.SetBufferSize(
                    Math.Max(System.Console.BufferWidth, neededWidth),
                    Math.Max(System.Console.BufferHeight, neededHeight));
            }

            if (System.Console.LargestWindowWidth >= neededWidth
                && System.Console.LargestWindowHeight >= neededHeight)
            {
                System.Console.SetWindowSize(neededWidth, neededHeight);
            }
        }
        catch (IOException)
        {
            // Some terminals do not allow changing their size. The game can still run.
        }
        catch (PlatformNotSupportedException)
        {
            // Window sizing is not supported by every host.
        }
        catch (ArgumentOutOfRangeException)
        {
            // Keep the current terminal size if the requested size cannot be applied.
        }
    }

    private static void DrawBorder(BoardSize boardSize)
    {
        var horizontalWall = new string(Wall, boardSize.Width);

        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.SetCursorPosition(0, 0);
        System.Console.Write(horizontalWall);
        System.Console.SetCursorPosition(0, boardSize.Height - 1);
        System.Console.Write(horizontalWall);

        for (var y = 1; y < boardSize.Height - 1; y++)
        {
            DrawCell(new Position(0, y), Wall, ConsoleColor.DarkGray);
            DrawCell(new Position(boardSize.Width - 1, y), Wall, ConsoleColor.DarkGray);
        }
    }

    private static void ClearPlayableArea(BoardSize boardSize)
    {
        var emptyRow = new string(' ', boardSize.Width - 2);

        for (var y = 1; y < boardSize.Height - 1; y++)
        {
            System.Console.SetCursorPosition(1, y);
            System.Console.Write(emptyRow);
        }
    }

    private static void DrawFood(Position food)
    {
        DrawCell(food, Food, ConsoleColor.Cyan);
    }

    private static void DrawSnake(IReadOnlyList<Position> snake)
    {
        for (var index = snake.Count - 1; index > 0; index--)
        {
            DrawCell(snake[index], Body, ConsoleColor.Green);
        }

        DrawCell(snake[0], Head, ConsoleColor.Red);
    }

    private static void DrawScore(GameSnapshot snapshot)
    {
        System.Console.ResetColor();
        System.Console.SetCursorPosition(0, snapshot.BoardSize.Height);
        System.Console.Write($"Skóre: {snapshot.Score}   Pohyb: šípky alebo WASD".PadRight(snapshot.BoardSize.Width));
    }

    private static void WriteStatusLine(BoardSize boardSize, string text)
    {
        System.Console.ResetColor();
        System.Console.SetCursorPosition(0, boardSize.Height);
        System.Console.Write(text.PadRight(boardSize.Width));
        System.Console.SetCursorPosition(0, boardSize.Height + 1);
        System.Console.Write("Stlač ľubovoľný kláves na ukončenie.".PadRight(boardSize.Width));
    }

    private static void DrawCell(Position position, char symbol, ConsoleColor color)
    {
        System.Console.ForegroundColor = color;
        System.Console.SetCursorPosition(position.X, position.Y);
        System.Console.Write(symbol);
    }
}
