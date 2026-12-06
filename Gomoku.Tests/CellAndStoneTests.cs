using Gomoku.Core;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class CellTests
{
    //1. зсув точки
    [TestMethod]
    public void Offset_PositiveAndNegativeSteps_ShiftsRowAndColumn()
    {
        //arrange
        var cell = new Cell(3, 4);
        var shifted = cell.Offset(1, -2); //act
        Assert.AreEqual(new Cell(4, 2), shifted); //assert
    }

    //2. Equals і GetHashCode
    [TestMethod]
    public void Equals_SameCoordinates_EqualWithSameHashCode()
    {
        //arrange
        var first = new Cell(5, 6);
        var second = new Cell(5, 6);
        //assert
        Assert.AreEqual(first, second);
        Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
    }

    //3. HashSet без дублікатів
    [TestMethod]
    public void HashSet_SameCellTwice_StoresItOnce()
    {
        HashSet<Cell> cells = [new Cell(1, 1), new Cell(1, 1), new Cell(2, 2)]; //act
        Assert.HasCount(2, cells); //assert
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class StoneTests
{
    //4. суперник
    [TestMethod]
    [DataRow(Stone.Black, Stone.White)]
    [DataRow(Stone.White, Stone.Black)]
    public void Opponent_PlayerStone_ReturnsOtherColor(Stone stone, Stone expected)
    {
        var opponent = stone.Opponent(); //act
        Assert.AreEqual(expected, opponent); //assert
    }

    //5. суперник порожньої точки
    [TestMethod]
    public void Opponent_None_ThrowsArgumentOutOfRange()
    {
        Action act = () => Stone.None.Opponent(); //act
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act); //assert
    }
}
