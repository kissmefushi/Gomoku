namespace Gomoku.Core;

public sealed class RandomNeighborStrategy(Random random) : IMoveStrategy
{
    private static readonly (int Row, int Column)[] Neighbors =
        [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)];

    public string Name => "легкий";

    public Cell ChooseMove(IReadOnlyBoard board, Stone stone)
    {
        var candidates = board.EmptyCells.Where(cell => HasStoneNearby(board, cell)).ToList();
        if (candidates.Count > 0)
        {
            return candidates[random.Next(candidates.Count)];
        }

        return board.IsEmpty(board.Center)
            ? board.Center
            : throw new InvalidOperationException("На дошці немає вільних точок.");
    }

    private static bool HasStoneNearby(IReadOnlyBoard board, Cell cell) =>
        Neighbors
            .Select(step => cell.Offset(step.Row, step.Column))
            .Any(neighbor => board.Contains(neighbor) && !board.IsEmpty(neighbor));
}
