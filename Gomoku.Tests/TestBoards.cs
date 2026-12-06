using Gomoku.Core;

namespace Gomoku.Tests;

internal static class TestBoards
{
    internal const string BlackWinsInRow = "D8 D9 E8 E9 F8 F9 G8 G9 H8";

    internal const string WhiteWinsOnDiagonal = "A15 A1 B15 B2 C15 C3 D15 D4 O1 E5";

    internal const string DrawOnFiveByFive =
        "A1 C1 B1 D1 E1 A2 C2 B2 D2 E2 A3 C3 B3 D3 E3 A4 C4 B4 D4 E4 A5 C5 B5 D5 E5";

    public static Board Create(int size, string black = "", string white = "")
    {
        var board = new Board(size);
        foreach (var cell in Cells(black))
        {
            board.Place(cell, Stone.Black);
        }

        foreach (var cell in Cells(white))
        {
            board.Place(cell, Stone.White);
        }

        return board;
    }

    public static void Play(GomokuGame game, string moves)
    {
        foreach (var cell in Cells(moves))
        {
            if (!game.TryMakeMove(cell))
            {
                throw new InvalidOperationException($"Тестовий хід {CellNotation.Format(cell)} неможливий.");
            }
        }
    }

    public static Cell At(string notation) =>
        CellNotation.TryParse(notation, out var cell)
            ? cell
            : throw new ArgumentException($"Некоректна точка: {notation}", nameof(notation));

    public static List<Cell> Cells(string notations) =>
        [.. notations.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(At)];

    public static string Format(IEnumerable<Cell> cells) =>
        string.Join(' ', cells.Select(CellNotation.Format));
}
