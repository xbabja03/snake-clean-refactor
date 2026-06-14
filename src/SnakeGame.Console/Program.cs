using SnakeGame.ConsoleApp;
using SnakeGame.Core;

var settings = GameSettings.Default;
var game = new SnakeGame.Core.SnakeGame(settings, new RandomFoodPositionGenerator());
var runner = new ConsoleGameRunner(game, settings, new ConsoleRenderer(), new ConsoleInputReader());

runner.Run();
