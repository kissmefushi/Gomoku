namespace Gomoku.Core;

public sealed class GreedyStrategy : IMoveStrategy
{
    public string Name => "складний";

    public Cell ChooseMove(IReadOnlyBoard board, Stone stone)
    {
        var opponent = stone.Opponent();
        return board.EmptyCells.MaxBy(cell => Evaluate(board, cell, stone, opponent));
    }

    private static (int Priority, int Benefit, int Closeness) Evaluate(
        IReadOnlyBoard board, Cell cell, Stone stone, Stone opponent)
    {
        var attack = board.LongestLineThrough(cell, stone).Count;
        var defense = board.LongestLineThrough(cell, opponent).Count;

        var priority = attack >= defense ? 2 * attack : 2 * defense - 1;

        var center = board.Center;
        var closeness = -(Math.Abs(cell.Row - center.Row) + Math.Abs(cell.Column - center.Column));

        return (priority, attack + defense, closeness);
    }
}
