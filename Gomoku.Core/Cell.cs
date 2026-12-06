namespace Gomoku.Core;

public readonly record struct Cell(int Row, int Column)
{
    public Cell Offset(int rowStep, int columnStep) => new(Row + rowStep, Column + columnStep);
}
