using Gomoku.Core;
using Moq;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class GameControllerTests
{
    //63. бот чекає хід чорних
    [TestMethod]
    public void SetOpponent_BlackToMove_BotWaits()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        var bot = new Mock<IMoveStrategy>();
        controller.SetOpponent(bot.Object); //act
        //assert
        Assert.AreSame(bot.Object, controller.Opponent);
        bot.Verify(s => s.ChooseMove(It.IsAny<IReadOnlyBoard>(), It.IsAny<Stone>()), Times.Never());
    }

    //64. мок стратегії ходить
    [TestMethod]
    public void PlayerMove_AgainstBot_AsksStrategyOnceAndPlaysItsMove()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        var bot = new Mock<IMoveStrategy>();
        bot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        controller.SetOpponent(bot.Object);
        var moved = controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsTrue(moved);
        bot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        Assert.AreEqual(new Move(TestBoards.At("A1"), Stone.White), game.LastMove);
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
    }

    //65. зайнята точка, бот чекає
    [TestMethod]
    public void PlayerMove_OccupiedCell_ReturnsFalseAndBotWaits()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        var bot = new Mock<IMoveStrategy>();
        bot.SetupSequence(s => s.ChooseMove(game.Board, Stone.White))
            .Returns(TestBoards.At("A1"))
            .Returns(TestBoards.At("A2"));
        controller.SetOpponent(bot.Object);
        controller.PlayerMove(TestBoards.At("H8"));
        var moved = controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsFalse(moved);
        bot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
    }

    //66. виграшний хід, бот мовчить
    [TestMethod]
    public void PlayerMove_WinningMoveAgainstBot_BotDoesNotAnswer()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        var bot = new Mock<IMoveStrategy>();
        bot.SetupSequence(s => s.ChooseMove(game.Board, Stone.White))
            .Returns(TestBoards.At("A1"))
            .Returns(TestBoards.At("A2"))
            .Returns(TestBoards.At("A3"))
            .Returns(TestBoards.At("A4"));
        controller.SetOpponent(bot.Object);
        //act
        foreach (var cell in TestBoards.Cells("D8 E8 F8 G8 H8"))
        {
            controller.PlayerMove(cell);
        }
        //assert
        Assert.AreEqual(GameStatus.BlackWon, game.Status);
        bot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Exactly(4));
    }

    //67. бот ходить одразу
    [TestMethod]
    public void SetOpponent_WhiteToMove_BotMovesAtOnce()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        controller.PlayerMove(TestBoards.At("H8"));
        var bot = new Mock<IMoveStrategy>();
        bot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        controller.SetOpponent(bot.Object); //act
        //assert
        bot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        Assert.AreEqual(new Move(TestBoards.At("A1"), Stone.White), game.LastMove);
    }

    //68. гра двох людей
    [TestMethod]
    public void SetOpponent_Null_SwitchesToTwoPlayers()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        var bot = new Mock<IMoveStrategy>();
        controller.SetOpponent(bot.Object);
        //act
        controller.SetOpponent(null);
        controller.PlayerMove(TestBoards.At("H8"));
        //assert
        Assert.IsNull(controller.Opponent);
        Assert.AreEqual(Stone.White, game.CurrentPlayer);
        bot.Verify(s => s.ChooseMove(It.IsAny<IReadOnlyBoard>(), It.IsAny<Stone>()), Times.Never());
    }

    //69. заміна стратегії
    [TestMethod]
    public void SetOpponent_NewStrategyMidGame_OnlyNewStrategyIsUsed()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        var firstBot = new Mock<IMoveStrategy>();
        firstBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A1"));
        var secondBot = new Mock<IMoveStrategy>();
        secondBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("A2"));
        controller.SetOpponent(firstBot.Object);
        controller.PlayerMove(TestBoards.At("H8"));
        //act
        controller.SetOpponent(secondBot.Object);
        controller.PlayerMove(TestBoards.At("H9"));
        //assert
        firstBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        secondBot.Verify(s => s.ChooseMove(game.Board, Stone.White), Times.Once());
        Assert.AreEqual(new Move(TestBoards.At("A2"), Stone.White), game.LastMove);
    }

    //70. стратегія обрала зайняту точку
    [TestMethod]
    public void SetOpponent_StrategyPicksOccupiedCell_ThrowsInvalidOperation()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        controller.PlayerMove(TestBoards.At("H8"));
        var brokenBot = new Mock<IMoveStrategy>();
        brokenBot.Setup(s => s.ChooseMove(game.Board, Stone.White)).Returns(TestBoards.At("H8"));
        Action act = () => controller.SetOpponent(brokenBot.Object); //act
        Assert.ThrowsExactly<InvalidOperationException>(act); //assert
    }

    //71. нова гра
    [TestMethod]
    public void NewGame_AfterMoves_ClearsBoardAndNotifies()
    {
        //arrange
        var game = new GomokuGame(15);
        var observer = new Mock<IGameObserver>();
        using var subscription = game.Attach(observer.Object);
        var controller = new GameController(game);
        controller.PlayerMove(TestBoards.At("H8"));
        controller.NewGame(); //act
        //assert
        observer.Verify(o => o.OnGameChanged(game, GameEventKind.NewGame), Times.Once());
        Assert.HasCount(225, game.Board.EmptyCells);
    }
}
