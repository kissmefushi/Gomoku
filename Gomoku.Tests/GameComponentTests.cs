using Gomoku.Core;
using Moq;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Component")]
public sealed class GameComponentTests
{
    //72. гра двох людей
    [TestMethod]
    public void PlayerMove_TwoPlayers_ColorsAlternate()
    {
        //arrange
        var game = new GomokuGame(15);
        var controller = new GameController(game);
        //act
        var first = controller.PlayerMove(TestBoards.At("H8"));
        var second = controller.PlayerMove(TestBoards.At("H9"));
        //assert
        Assert.IsTrue(first);
        Assert.IsTrue(second);
        Assert.AreEqual(Stone.Black, game.Board[TestBoards.At("H8")]);
        Assert.AreEqual(Stone.White, game.Board[TestBoards.At("H9")]);
        Assert.AreEqual(Stone.Black, game.CurrentPlayer);
    }

    //73. відповідь складного бота
    [TestMethod]
    public void PlayerMove_AgainstGreedyBot_ViewSeesBothMoves()
    {
        //arrange
        var game = new GomokuGame(15);
        var view = new Mock<IGameObserver>();
        using var subscription = game.Attach(view.Object);
        var controller = new GameController(game);
        controller.SetOpponent(new GreedyStrategy());
        controller.PlayerMove(TestBoards.At("H8")); //act
        //assert
        view.Verify(o => o.OnGameChanged(game, GameEventKind.MoveMade), Times.Exactly(2));
        var botMove = game.LastMove.GetValueOrDefault();
        Assert.AreEqual(Stone.White, botMove.Stone);
        Assert.Contains(botMove.Cell, TestBoards.Cells("G7 H7 I7 G8 I8 G9 H9 I9"));
    }

    //74. повна партія з рахунком
    [TestMethod]
    [DataRow(1)]
    [DataRow(7)]
    [DataRow(42)]
    public void FullGame_EasyPlayerAgainstHardBot_HardBotWinsAndScoreCounts(int seed)
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        var controller = new GameController(game);
        controller.SetOpponent(new GreedyStrategy());
        var player = new RandomNeighborStrategy(new Random(seed));
        //act
        while (game.Status == GameStatus.InProgress)
        {
            controller.PlayerMove(player.ChooseMove(game.Board, Stone.Black));
        }
        //assert
        Assert.AreEqual(GameStatus.WhiteWon, game.Status);
        Assert.AreEqual(1, score.WhiteWins);
    }

    //75. нова партія після кінця
    [TestMethod]
    public void NewGame_AfterFinishedGame_KeepsScoreAndClearsBoard()
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        var controller = new GameController(game);
        foreach (var cell in TestBoards.Cells(TestBoards.BlackWinsInRow))
        {
            controller.PlayerMove(cell);
        }
        controller.NewGame(); //act
        //assert
        Assert.AreEqual(1, score.BlackWins);
        Assert.AreEqual(GameStatus.InProgress, game.Status);
        Assert.HasCount(225, game.Board.EmptyCells);
    }
}
