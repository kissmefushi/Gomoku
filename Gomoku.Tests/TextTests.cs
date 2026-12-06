using Gomoku.Core;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class CellNotationTests
{
    //51. запис точки
    [TestMethod]
    [DataRow(0, 0, "A1")]
    [DataRow(7, 7, "H8")]
    [DataRow(14, 14, "O15")]
    public void Format_Cell_ReturnsColumnLetterAndRowNumber(int row, int column, string expected)
    {
        var text = CellNotation.Format(new Cell(row, column)); //act
        Assert.AreEqual(expected, text); //assert
    }

    //52. розбір точки
    [TestMethod]
    [DataRow("H8", 7, 7)]
    [DataRow("a1", 0, 0)]
    [DataRow("  o15 ", 14, 14)]
    public void TryParse_ValidText_ReturnsCell(string text, int row, int column)
    {
        var parsed = CellNotation.TryParse(text, out var cell); //act
        //assert
        Assert.IsTrue(parsed);
        Assert.AreEqual(new Cell(row, column), cell);
    }

    //53. некоректний ввід
    [TestMethod]
    [DataRow("")]
    [DataRow("H")]
    [DataRow("8H")]
    [DataRow("HH")]
    [DataRow("H0")]
    [DataRow("H-1")]
    [DataRow("Я5")]
    public void TryParse_InvalidText_ReturnsFalse(string text)
    {
        var parsed = CellNotation.TryParse(text, out _); //act
        Assert.IsFalse(parsed); //assert
    }

    //54. ввід null
    [TestMethod]
    public void TryParse_Null_ReturnsFalse()
    {
        var parsed = CellNotation.TryParse(null, out _); //act
        Assert.IsFalse(parsed); //assert
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class GameTextTests
{
    //55. назва гравця
    [TestMethod]
    [DataRow(Stone.Black, "чорні")]
    [DataRow(Stone.White, "білі")]
    public void StoneName_PlayerStone_ReturnsName(Stone stone, string expected)
    {
        var name = GameText.StoneName(stone); //act
        Assert.AreEqual(expected, name); //assert
    }

    //56. назва порожньої точки
    [TestMethod]
    public void StoneName_None_ThrowsArgumentOutOfRange()
    {
        Action act = () => GameText.StoneName(Stone.None); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //57. текст стану
    [TestMethod]
    [DataRow(GameStatus.InProgress, Stone.White, "Хід: білі")]
    [DataRow(GameStatus.BlackWon, Stone.Black, "Перемогли чорні!")]
    [DataRow(GameStatus.WhiteWon, Stone.White, "Перемогли білі!")]
    [DataRow(GameStatus.Draw, Stone.Black, "Нічия!")]
    public void Status_EachState_ReturnsText(GameStatus status, Stone currentPlayer, string expected)
    {
        var text = GameText.Status(status, currentPlayer); //act
        Assert.AreEqual(expected, text); //assert
    }

    //58. невідомий стан
    [TestMethod]
    public void Status_UnknownState_ThrowsArgumentOutOfRange()
    {
        Action act = () => GameText.Status((GameStatus)42, Stone.Black); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //59. суперник-людина
    [TestMethod]
    public void Opponent_NoBot_DescribesHuman()
    {
        var text = GameText.Opponent(null); //act
        Assert.AreEqual("Суперник: інший гравець", text); //assert
    }

    //60. легкий бот
    [TestMethod]
    public void Opponent_EasyBot_ShowsLevelName()
    {
        var text = GameText.Opponent(new RandomNeighborStrategy(new Random(1))); //act
        Assert.AreEqual("Суперник: бот, рівень «легкий»", text); //assert
    }

    //61. рахунок
    [TestMethod]
    public void Score_AfterBlackWin_ShowsAllCounters()
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        var text = GameText.Score(score); //act
        Assert.AreEqual("Рахунок — чорні: 1, білі: 0, нічиї: 0", text); //assert
    }

    //62. складний бот
    [TestMethod]
    public void Opponent_HardBot_ShowsLevelName()
    {
        var text = GameText.Opponent(new GreedyStrategy()); //act
        Assert.AreEqual("Суперник: бот, рівень «складний»", text); //assert
    }
}
