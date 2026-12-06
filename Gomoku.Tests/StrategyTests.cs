using Gomoku.Core;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class RandomNeighborStrategyTests
{
    //43. легкий бот, порожня дошка
    [TestMethod]
    public void ChooseMove_EmptyBoard_ReturnsCenter()
    {
        //arrange
        var strategy = new RandomNeighborStrategy(new Random(1));
        var cell = strategy.ChooseMove(new Board(15), Stone.Black); //act
        Assert.AreEqual(new Cell(7, 7), cell); //assert
    }

    //44. легкий бот, хід поруч
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    public void ChooseMove_StonesOnBoard_ReturnsFreeCellNextToStone(int seed)
    {
        //arrange
        var board = TestBoards.Create(15, black: "H8", white: "A1");
        var strategy = new RandomNeighborStrategy(new Random(seed));
        var allowed = TestBoards.Cells("G7 H7 I7 G8 I8 G9 H9 I9 B1 A2 B2");
        var cell = strategy.ChooseMove(board, Stone.White); //act
        Assert.Contains(cell, allowed); //assert
    }

    //45. легкий бот, повна дошка
    [TestMethod]
    public void ChooseMove_FullBoard_ThrowsInvalidOperation()
    {
        //arrange
        var board = TestBoards.Create(2, black: "A1 B2", white: "B1 A2");
        var strategy = new RandomNeighborStrategy(new Random(1));
        Action act = () => strategy.ChooseMove(board, Stone.Black); //act
        Assert.ThrowsExactly<InvalidOperationException>(act); //assert
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class GreedyStrategyTests
{
    //46. складний бот, порожня дошка
    [TestMethod]
    public void ChooseMove_EmptyBoard_ReturnsCenter()
    {
        var cell = new GreedyStrategy().ChooseMove(new Board(15), Stone.Black); //act
        Assert.AreEqual(new Cell(7, 7), cell); //assert
    }

    //47. складний бот, відповідь поруч
    [TestMethod]
    public void ChooseMove_SingleOpponentStone_RepliesNextToIt()
    {
        //arrange
        var board = TestBoards.Create(15, black: "H8");
        var neighbors = TestBoards.Cells("G7 H7 I7 G8 I8 G9 H9 I9");
        var cell = new GreedyStrategy().ChooseMove(board, Stone.White); //act
        Assert.Contains(cell, neighbors); //assert
    }

    //48. складний бот блокує четвірку
    [TestMethod]
    public void ChooseMove_OpponentHasFour_BlocksIt()
    {
        //arrange
        var board = TestBoards.Create(15, black: "D8 E8 F8 G8", white: "C8 A1");
        var cell = new GreedyStrategy().ChooseMove(board, Stone.White); //act
        Assert.AreEqual(TestBoards.At("H8"), cell); //assert
    }

    //49. складний бот добиває п'ятірку
    [TestMethod]
    public void ChooseMove_BothHaveFour_CompletesOwnFiveInsteadOfBlocking()
    {
        //arrange
        var board = TestBoards.Create(15, black: "D8 E8 F8 G8", white: "D5 E5 F5 G5");
        var cell = new GreedyStrategy().ChooseMove(board, Stone.White); //act
        Assert.AreEqual(TestBoards.At("H5"), cell); //assert
    }

    //50. складний бот, повна дошка
    [TestMethod]
    public void ChooseMove_FullBoard_ThrowsInvalidOperation()
    {
        //arrange
        var board = TestBoards.Create(2, black: "A1 B2", white: "B1 A2");
        Action act = () => new GreedyStrategy().ChooseMove(board, Stone.Black); //act
        Assert.ThrowsExactly<InvalidOperationException>(act); //assert
    }
}
