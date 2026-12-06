using Gomoku.Core;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class GomokuGameTests
{
    //21. нова гра
    [TestMethod]
    public void Constructor_Size15_StartsNewGame()
    {
        var game = new GomokuGame(15); //act
        //assert
        Assert.AreEqual(15, game.Board.Size);
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.IsNull(game.LastMove);
        Assert.IsEmpty(game.WinningLine);
    }

    //22. дошка менша за 5
    [TestMethod]
    public void Constructor_BoardSmallerThanFive_ThrowsArgumentOutOfRange()
    {
        Action act = () => new GomokuGame(4); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //23. хід
    [TestMethod]
    public void TryMakeMove_FreeCell_PlacesStoneAndPassesTurn()
    {
        //arrange
        var game = new GomokuGame(15);
        var cell = TestBoards.At("H8");
        var moved = game.TryMakeMove(cell); //act
        //assert
        Assert.IsTrue(moved);
        Assert.AreEqual(Stone.Black, game.Board[cell]);
        Assert.AreEqual(new Move(cell, Stone.Black), game.LastMove);
        Assert.AreEqual(Stone.White, game.CurrentPlayer);
    }

    //24. зайнята точка
    [TestMethod]
    public void TryMakeMove_OccupiedCell_ReturnsFalseAndKeepsTurn()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, "H8");
        var moved = game.TryMakeMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsFalse(moved);
        Assert.AreEqual(Stone.White, game.CurrentPlayer);
    }

    //25. хід за межами
    [TestMethod]
    [DataRow(-1, 0)]
    [DataRow(0, 15)]
    public void TryMakeMove_CellOutsideBoard_ReturnsFalse(int row, int column)
    {
        //arrange
        var game = new GomokuGame(15);
        var moved = game.TryMakeMove(new Cell(row, column)); //act
        Assert.IsFalse(moved); //assert
    }

    //26. перемога чорних
    [TestMethod]
    public void TryMakeMove_FiveInRow_BlackWinsWithWinningLine()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow); //act
        //assert
        Assert.AreEqual(GameStatus.BlackWon, game.Status);
        Assert.AreEqual("D8 E8 F8 G8 H8", TestBoards.Format(game.WinningLine));
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
    }

    //27. перемога білих
    [TestMethod]
    public void TryMakeMove_FiveOnDiagonal_WhiteWins()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.WhiteWinsOnDiagonal); //act
        //assert
        Assert.AreEqual(GameStatus.WhiteWon, game.Status);
        Assert.AreEqual("A1 B2 C3 D4 E5", TestBoards.Format(game.WinningLine));
    }

    //28. хід після кінця гри
    [TestMethod]
    public void TryMakeMove_AfterGameOver_ReturnsFalse()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        var moved = game.TryMakeMove(TestBoards.At("A1")); //act
        Assert.IsFalse(moved); //assert
    }

    //29. нічия
    [TestMethod]
    public void TryMakeMove_LastFreeCellWithoutFive_EndsInDraw()
    {
        //arrange
        var game = new GomokuGame(5);
        TestBoards.Play(game, TestBoards.DrawOnFiveByFive); //act
        //assert
        Assert.AreEqual(GameStatus.Draw, game.Status);
        Assert.IsEmpty(game.WinningLine);
    }

    //30. нова партія
    [TestMethod]
    public void Restart_FinishedGame_ResetsState()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        game.Restart(); //act
        //assert
        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
        Assert.IsNull(game.LastMove);
        Assert.IsEmpty(game.WinningLine);
        Assert.HasCount(225, game.Board.EmptyCells);
    }
}
