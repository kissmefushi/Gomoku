namespace Gomoku.Core;

public sealed class ScoreBoard : IGameObserver
{
    public int BlackWins { get; private set; }

    public int WhiteWins { get; private set; }

    public int Draws { get; private set; }

    public void OnGameChanged(GomokuGame game, GameEventKind kind)
    {
        if (kind != GameEventKind.GameOver)
        {
            return;
        }

        switch (game.Status)
        {
            case GameStatus.BlackWon:
                BlackWins++;
                break;
            case GameStatus.WhiteWon:
                WhiteWins++;
                break;
            case GameStatus.Draw:
                Draws++;
                break;
        }
    }
}
