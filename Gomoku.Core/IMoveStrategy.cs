namespace Gomoku.Core;

public interface IMoveStrategy
{
    string Name { get; }

    Cell ChooseMove(IReadOnlyBoard board, Stone stone);
}
