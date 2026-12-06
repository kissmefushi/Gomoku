namespace Gomoku.Core;

public sealed class GameController(GomokuGame game)
{
    private const Stone BotStone = Stone.White;

    public IMoveStrategy? Opponent { get; private set; }

    public void SetOpponent(IMoveStrategy? opponent)
    {
        Opponent = opponent;
        MakeBotMoveIfNeeded();
    }

    public bool PlayerMove(Cell cell)
    {
        if (!game.TryMakeMove(cell))
        {
            return false;
        }

        MakeBotMoveIfNeeded();
        return true;
    }

    public void NewGame() => game.Restart();

    private void MakeBotMoveIfNeeded()
    {
        if (Opponent is null || game.Status != GameStatus.InProgress || game.CurrentPlayer != BotStone)
        {
            return;
        }

        var cell = Opponent.ChooseMove(game.Board, BotStone);
        if (!game.TryMakeMove(cell))
        {
            throw new InvalidOperationException($"Стратегія «{Opponent.Name}» обрала неможливий хід {cell}.");
        }
    }
}
