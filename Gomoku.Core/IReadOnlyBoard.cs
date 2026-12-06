namespace Gomoku.Core;

public interface IReadOnlyBoard
{
    int Size { get; }

    Cell Center { get; }

    IEnumerable<Cell> EmptyCells { get; }

    Stone this[Cell cell] { get; }

    bool Contains(Cell cell);

    bool IsEmpty(Cell cell);

    IReadOnlyList<Cell> LongestLineThrough(Cell cell, Stone stone);
}
