namespace Gomoku.Core;

public static class GameText
{
    public static string StoneName(Stone stone) => stone switch
    {
        Stone.Black => "чорні",
        Stone.White => "білі",
        _ => throw new ArgumentOutOfRangeException(nameof(stone), stone, "Порожня точка не належить гравцю."),
    };

    public static string Status(GameStatus status, Stone currentPlayer) => status switch
    {
        GameStatus.InProgress => $"Хід: {StoneName(currentPlayer)}",
        GameStatus.BlackWon => "Перемогли чорні!",
        GameStatus.WhiteWon => "Перемогли білі!",
        GameStatus.Draw => "Нічия!",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Невідомий стан гри."),
    };

    public static string Opponent(IMoveStrategy? opponent) =>
        opponent is null ? "Суперник: інший гравець" : $"Суперник: бот, рівень «{opponent.Name}»";

    public static string Score(ScoreBoard score) =>
        $"Рахунок — чорні: {score.BlackWins}, білі: {score.WhiteWins}, нічиї: {score.Draws}";
}
