using Gomoku.Core;

namespace Gomoku.ConsoleApp;

internal sealed class ConsoleView : IGameObserver
{
    public void OnGameChanged(GomokuGame game, GameEventKind kind)
    {
        switch (kind)
        {
            case GameEventKind.NewGame:
                Console.WriteLine();
                Console.WriteLine("Нова партія. Першими ходять чорні (X).");
                PrintBoard(game.Board);
                break;

            case GameEventKind.MoveMade when game.LastMove is { } move:
                Console.WriteLine($"{GameText.StoneName(move.Stone)} → {CellNotation.Format(move.Cell)}");
                PrintBoard(game.Board);
                break;

            case GameEventKind.GameOver:
                Console.WriteLine(GameText.Status(game.Status, game.CurrentPlayer));
                if (game.WinningLine.Count > 0)
                {
                    Console.WriteLine(
                        $"Виграшна лінія: {CellNotation.Format(game.WinningLine[0])}–{CellNotation.Format(game.WinningLine[^1])}");
                }
                break;
        }
    }

    private static void PrintBoard(IReadOnlyBoard board)
    {
        var columns = Enumerable.Range(0, board.Size).ToList();

        Console.WriteLine("    " + string.Join(' ', columns.Select(CellNotation.ColumnLabel)));
        for (var row = 0; row < board.Size; row++)
        {
            var cells = columns.Select(column => Symbol(board[new Cell(row, column)]));
            Console.WriteLine($"{CellNotation.RowLabel(row),3} {string.Join(' ', cells)}");
        }
    }

    private static char Symbol(Stone stone) => stone switch
    {
        Stone.Black => 'X',
        Stone.White => 'O',
        _ => '.',
    };
}
