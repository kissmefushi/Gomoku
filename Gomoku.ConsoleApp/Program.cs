using System.Text;
using Gomoku.ConsoleApp;
using Gomoku.Core;

const int MinBoardSize = 5;
const int MaxBoardSize = 19;
const int DefaultBoardSize = 15;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("П'ять в ряд — консольна версія");

var game = new GomokuGame(ChooseBoardSize());
var controller = new GameController(game);
var score = new ScoreBoard();

using var viewSubscription = game.Attach(new ConsoleView());
using var scoreSubscription = game.Attach(score);

controller.SetOpponent(ChooseOpponent());
Console.WriteLine(GameText.Opponent(controller.Opponent));
Console.WriteLine("Хід — «стовпець + рядок», наприклад H8. s — змінити суперника, q — вихід.");

do
{
    controller.NewGame();
    if (!PlayUntilGameOver())
    {
        break;
    }

    Console.WriteLine(GameText.Score(score));
}
while (AskYesNo("Зіграти ще раз? (т/н): "));

bool PlayUntilGameOver()
{
    while (game.Status == GameStatus.InProgress)
    {
        Console.Write($"{GameText.Status(game.Status, game.CurrentPlayer)} > ");
        var input = Console.ReadLine()?.Trim();

        if (input is null || input.Equals("q", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (input.Equals("s", StringComparison.OrdinalIgnoreCase))
        {
            controller.SetOpponent(ChooseOpponent());
            Console.WriteLine(GameText.Opponent(controller.Opponent));
        }
        else if (!CellNotation.TryParse(input, out var cell))
        {
            Console.WriteLine("Не вдалося розібрати хід. Приклад: H8.");
        }
        else if (!controller.PlayerMove(cell))
        {
            Console.WriteLine("Цей хід неможливий: точка зайнята або поза дошкою.");
        }
    }

    return true;
}

int ChooseBoardSize()
{
    while (true)
    {
        Console.Write($"Розмір дошки від {MinBoardSize} до {MaxBoardSize} (Enter — {DefaultBoardSize}): ");
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            return DefaultBoardSize;
        }

        if (int.TryParse(input, out var size) && size is >= MinBoardSize and <= MaxBoardSize)
        {
            return size;
        }

        Console.WriteLine("Неправильний розмір дошки.");
    }
}

IMoveStrategy? ChooseOpponent()
{
    while (true)
    {
        Console.Write("Суперник: 1 — інший гравець, 2 — бот (легкий), 3 — бот (складний): ");
        switch (Console.ReadLine()?.Trim())
        {
            case "1" or null:
                return null;
            case "2":
                return new RandomNeighborStrategy(Random.Shared);
            case "3":
                return new GreedyStrategy();
            default:
                Console.WriteLine("Введіть 1, 2 або 3.");
                break;
        }
    }
}

bool AskYesNo(string question)
{
    Console.Write(question);
    return Console.ReadLine()?.Trim().ToLowerInvariant() is "т" or "так" or "y" or "yes";
}
