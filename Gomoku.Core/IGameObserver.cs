namespace Gomoku.Core;

public interface IGameObserver
{
    void OnGameChanged(GomokuGame game, GameEventKind kind);
}
