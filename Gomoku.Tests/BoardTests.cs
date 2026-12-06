using Gomoku.Core;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class BoardTests
{
    //6. недодатний розмір
    [TestMethod]
    [DataRow(0)]
    [DataRow(-3)]
    public void Constructor_NonPositiveSize_ThrowsArgumentOutOfRange(int size)
    {
        Action act = () => new Board(size); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //7. нова дошка
    [TestMethod]
    public void Constructor_NewBoard_AllCellsEmpty()
    {
        var board = new Board(15); //act
        //assert
        Assert.AreEqual(15, board.Size);
        Assert.HasCount(225, board.EmptyCells);
        Assert.IsFalse(board.IsFull);
    }

    //8. центр
    [TestMethod]
    public void Center_OddSize_ReturnsMiddlePoint()
    {
        //arrange
        var board = new Board(15);
        Assert.AreEqual(new Cell(7, 7), board.Center); //assert
    }

    //9. межі дошки
    [TestMethod]
    [DataRow(0, 0, true)]
    [DataRow(14, 14, true)]
    [DataRow(-1, 0, false)]
    [DataRow(15, 3, false)]
    [DataRow(3, -1, false)]
    [DataRow(0, 15, false)]
    public void Contains_Cell_ReturnsWhetherInsideBoard(int row, int column, bool expected)
    {
        //arrange
        var board = new Board(15);
        var contains = board.Contains(new Cell(row, column)); //act
        Assert.AreEqual(expected, contains); //assert
    }

    //10. індекс за межами
    [TestMethod]
    public void Indexer_CellOutsideBoard_ThrowsArgumentOutOfRange()
    {
        //arrange
        var board = new Board(5);
        Action act = () => _ = board[new Cell(5, 0)]; //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //11. постановка каменя
    [TestMethod]
    public void Place_FreeCell_StoresStone()
    {
        //arrange
        var board = new Board(5);
        var cell = new Cell(2, 3);
        board.Place(cell, Stone.White); //act
        //assert
        Assert.AreEqual(Stone.White, board[cell]);
        Assert.IsFalse(board.IsEmpty(cell));
        Assert.HasCount(24, board.EmptyCells);
    }

    //12. зайнята точка
    [TestMethod]
    public void Place_OccupiedCell_ThrowsInvalidOperation()
    {
        //arrange
        var board = TestBoards.Create(5, black: "C3");
        var occupied = TestBoards.At("C3");
        Action act = () => board.Place(occupied, Stone.White); //act
        Assert.ThrowsExactly<InvalidOperationException>(act); //assert
    }

    //13. порожній камінь
    [TestMethod]
    public void Place_NoneStone_ThrowsArgumentException()
    {
        //arrange
        var board = new Board(5);
        Action act = () => board.Place(new Cell(0, 0), Stone.None); //act
        Assert.ThrowsExactly<ArgumentException>(act); //assert
    }

    //14. камінь за межами
    [TestMethod]
    public void Place_CellOutsideBoard_ThrowsArgumentOutOfRange()
    {
        //arrange
        var board = new Board(5);
        Action act = () => board.Place(new Cell(-1, 0), Stone.Black); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }

    //15. повна дошка
    [TestMethod]
    public void IsFull_EveryCellOccupied_ReturnsTrue()
    {
        var board = TestBoards.Create(2, black: "A1 B2", white: "B1 A2"); //act
        //assert
        Assert.IsTrue(board.IsFull);
        Assert.IsEmpty(board.EmptyCells);
    }

    //16. очищення
    [TestMethod]
    public void Clear_BoardWithStones_RemovesAllStones()
    {
        //arrange
        var board = TestBoards.Create(2, black: "A1 B2", white: "B1 A2");
        board.Clear(); //act
        //assert
        Assert.IsFalse(board.IsFull);
        Assert.HasCount(4, board.EmptyCells);
    }

    //17. лінії в 4 напрямках
    [TestMethod]
    [DataRow("D8 E8 F8 G8", "C8", "C8 D8 E8 F8 G8")]
    [DataRow("H4 H5 H6", "H7", "H4 H5 H6 H7")]
    [DataRow("A1 B2 D4", "C3", "A1 B2 C3 D4")]
    [DataRow("E1 D2 B4", "C3", "E1 D2 C3 B4")]
    public void LongestLineThrough_StonesAlongAxis_ReturnsOrderedLine(string black, string through, string expected)
    {
        //arrange
        var board = TestBoards.Create(15, black: black);
        var line = board.LongestLineThrough(TestBoards.At(through), Stone.Black); //act
        Assert.AreEqual(expected, TestBoards.Format(line)); //assert
    }

    //18. камінь суперника на лінії
    [TestMethod]
    public void LongestLineThrough_OpponentStoneInTheWay_StopsBeforeIt()
    {
        //arrange
        var board = TestBoards.Create(15, black: "D8 E8", white: "F8");
        var line = board.LongestLineThrough(TestBoards.At("C8"), Stone.Black); //act
        Assert.AreEqual("C8 D8 E8", TestBoards.Format(line)); //assert
    }

    //19. порожня точка в лінії
    [TestMethod]
    public void LongestLineThrough_EmptyCellInGap_CountsCellAsStone()
    {
        //arrange
        var board = TestBoards.Create(15, black: "D8 E8 G8 H8");
        var line = board.LongestLineThrough(TestBoards.At("F8"), Stone.Black); //act
        Assert.HasCount(5, line); //assert
    }

    //20. лінія за межами
    [TestMethod]
    public void LongestLineThrough_CellOutsideBoard_ThrowsArgumentOutOfRange()
    {
        //arrange
        var board = new Board(5);
        Action act = () => board.LongestLineThrough(new Cell(9, 9), Stone.Black); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }
}
