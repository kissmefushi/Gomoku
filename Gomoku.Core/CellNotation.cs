using System.Globalization;

namespace Gomoku.Core;

public static class CellNotation
{
    public static string ColumnLabel(int column) => ((char)('A' + column)).ToString();

    public static string RowLabel(int row) => (row + 1).ToString(CultureInfo.InvariantCulture);

    public static string Format(Cell cell) => ColumnLabel(cell.Column) + RowLabel(cell.Row);

    public static bool TryParse(string? text, out Cell cell)
    {
        cell = default;
        var input = text?.Trim().ToUpperInvariant();

        if (input is not { Length: >= 2 }
            || !char.IsAsciiLetterUpper(input[0])
            || !int.TryParse(input.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            || number < 1)
        {
            return false;
        }

        cell = new Cell(number - 1, input[0] - 'A');
        return true;
    }
}
