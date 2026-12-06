namespace Gomoku.Core;

public sealed class Board : IReadOnlyBoard
{
    private static readonly (int Row, int Column)[] Axes = [(0, 1), (1, 0), (1, 1), (1, -1)];

    private readonly Stone[,] _stones;
    private int _stoneCount;

    public Board(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        Size = size;
        _stones = new Stone[size, size];
    }

    public int Size { get; }

    public Cell Center => new(Size / 2, Size / 2);

    public bool IsFull => _stoneCount == _stones.Length;

    public IEnumerable<Cell> EmptyCells
    {
        get
        {
            for (var row = 0; row < Size; row++)
            {
                for (var column = 0; column < Size; column++)
                {
                    if (_stones[row, column] == Stone.None)
                    {
                        yield return new Cell(row, column);
                    }
                }
            }
        }
    }

    public Stone this[Cell cell]
    {
        get
        {
            EnsureContains(cell);
            return _stones[cell.Row, cell.Column];
        }
    }

    public bool Contains(Cell cell) =>
        cell.Row >= 0 && cell.Row < Size && cell.Column >= 0 && cell.Column < Size;

    public bool IsEmpty(Cell cell) => this[cell] == Stone.None;

    public void Place(Cell cell, Stone stone)
    {
        if (stone == Stone.None)
        {
            throw new ArgumentException("Не можна поставити порожній камінь.", nameof(stone));
        }

        if (!IsEmpty(cell))
        {
            throw new InvalidOperationException($"Точка {cell} уже зайнята.");
        }

        _stones[cell.Row, cell.Column] = stone;
        _stoneCount++;
    }

    public void Clear()
    {
        Array.Clear(_stones);
        _stoneCount = 0;
    }

    public IReadOnlyList<Cell> LongestLineThrough(Cell cell, Stone stone)
    {
        EnsureContains(cell);
        return Axes
            .Select(axis => LineAlong(cell, stone, axis.Row, axis.Column))
            .OrderByDescending(line => line.Count)
            .First();
    }

    private List<Cell> LineAlong(Cell cell, Stone stone, int rowStep, int columnStep)
    {
        List<Cell> line = [cell];

        for (var next = cell.Offset(-rowStep, -columnStep); Holds(next, stone); next = next.Offset(-rowStep, -columnStep))
        {
            line.Insert(0, next);
        }

        for (var next = cell.Offset(rowStep, columnStep); Holds(next, stone); next = next.Offset(rowStep, columnStep))
        {
            line.Add(next);
        }

        return line;
    }

    private bool Holds(Cell cell, Stone stone) =>
        Contains(cell) && _stones[cell.Row, cell.Column] == stone;

    private void EnsureContains(Cell cell)
    {
        if (!Contains(cell))
        {
            throw new ArgumentOutOfRangeException(nameof(cell), cell, "Точка поза межами дошки.");
        }
    }
}
