namespace Gomoku.Core;

public sealed class GomokuGame
{
    private const int WinLength = 5;

    private readonly Board _board;
    private readonly List<IGameObserver> _observers = [];

    public GomokuGame(int boardSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(boardSize, WinLength);
        _board = new Board(boardSize);
    }

    public IReadOnlyBoard Board => _board;

    public Stone CurrentPlayer { get; private set; } = Stone.Black;

    public GameStatus Status { get; private set; } = GameStatus.InProgress;

    public Move? LastMove { get; private set; }

    public IReadOnlyList<Cell> WinningLine { get; private set; } = [];

    public IDisposable Attach(IGameObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
        return new Subscription(this, observer);
    }

    public bool TryMakeMove(Cell cell)
    {
        if (Status != GameStatus.InProgress || !_board.Contains(cell) || !_board.IsEmpty(cell))
        {
            return false;
        }

        _board.Place(cell, CurrentPlayer);
        LastMove = new Move(cell, CurrentPlayer);
        UpdateStatus(cell);

        Notify(GameEventKind.MoveMade);
        if (Status != GameStatus.InProgress)
        {
            Notify(GameEventKind.GameOver);
        }

        return true;
    }

    public void Restart()
    {
        _board.Clear();
        CurrentPlayer = Stone.Black;
        Status = GameStatus.InProgress;
        LastMove = null;
        WinningLine = [];
        Notify(GameEventKind.NewGame);
    }

    private void UpdateStatus(Cell cell)
    {
        var line = _board.LongestLineThrough(cell, CurrentPlayer);
        if (line.Count >= WinLength)
        {
            WinningLine = line;
            Status = CurrentPlayer == Stone.Black ? GameStatus.BlackWon : GameStatus.WhiteWon;
        }
        else if (_board.IsFull)
        {
            Status = GameStatus.Draw;
        }
        else
        {
            CurrentPlayer = CurrentPlayer.Opponent();
        }
    }

    private void Notify(GameEventKind kind)
    {
        foreach (var observer in _observers.ToArray())
        {
            observer.OnGameChanged(this, kind);
        }
    }

    private sealed class Subscription(GomokuGame game, IGameObserver observer) : IDisposable
    {
        public void Dispose() => game._observers.Remove(observer);
    }
}
