using Gomoku.Core;
using Moq;

namespace Gomoku.Tests;

[TestClass]
[TestCategory("Unit")]
public sealed class ObserverTests
{
    //31. null-спостерігач
    [TestMethod]
    public void Attach_NullObserver_ThrowsArgumentNull()
    {
        //arrange
        var game = new GomokuGame(15);
        Action act = () => game.Attach(null!); //act
        Assert.ThrowsExactly<ArgumentNullException>(act); //assert
    }

    //32. мок отримує MoveMade
    [TestMethod]
    public void TryMakeMove_AttachedObserver_ReceivesMoveMadeOnce()
    {
        //arrange
        var game = new GomokuGame(15);
        var observer = new Mock<IGameObserver>();
        using var subscription = game.Attach(observer.Object);
        TestBoards.Play(game, "H8"); //act
        //assert
        observer.Verify(o => o.OnGameChanged(game, GameEventKind.MoveMade), Times.Once());
        observer.Verify(o => o.OnGameChanged(game, GameEventKind.GameOver), Times.Never());
    }

    //33. неможливий хід
    [TestMethod]
    public void TryMakeMove_InvalidMove_DoesNotNotify()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, "H8");
        var observer = new Mock<IGameObserver>();
        using var subscription = game.Attach(observer.Object);
        var moved = game.TryMakeMove(TestBoards.At("H8")); //act
        //assert
        Assert.IsFalse(moved);
        observer.Verify(o => o.OnGameChanged(It.IsAny<GomokuGame>(), It.IsAny<GameEventKind>()), Times.Never());
    }

    //34. порядок MoveMade, GameOver
    [TestMethod]
    public void TryMakeMove_WinningMove_NotifiesMoveMadeThenGameOver()
    {
        //arrange
        var game = new GomokuGame(15);
        TestBoards.Play(game, "D8 D9 E8 E9 F8 F9 G8 G9");
        var events = new List<GameEventKind>();
        var observer = new Mock<IGameObserver>();
        observer
            .Setup(o => o.OnGameChanged(game, It.IsAny<GameEventKind>()))
            .Callback<GomokuGame, GameEventKind>((_, kind) => events.Add(kind));
        using var subscription = game.Attach(observer.Object);
        TestBoards.Play(game, "H8"); //act
        CollectionAssert.AreEqual(new[] { GameEventKind.MoveMade, GameEventKind.GameOver }, events); //assert
    }

    //35. мок отримує NewGame
    [TestMethod]
    public void Restart_AttachedObserver_ReceivesNewGame()
    {
        //arrange
        var game = new GomokuGame(15);
        var observer = new Mock<IGameObserver>();
        using var subscription = game.Attach(observer.Object);
        game.Restart(); //act
        observer.Verify(o => o.OnGameChanged(game, GameEventKind.NewGame), Times.Once()); //assert
    }

    //36. відписка
    [TestMethod]
    public void Dispose_Subscription_StopsNotifications()
    {
        //arrange
        var game = new GomokuGame(15);
        var observer = new Mock<IGameObserver>();
        var subscription = game.Attach(observer.Object);
        //act
        subscription.Dispose();
        TestBoards.Play(game, "H8");
        observer.Verify(o => o.OnGameChanged(It.IsAny<GomokuGame>(), It.IsAny<GameEventKind>()), Times.Never()); //assert
    }

    //37. відписка під час сповіщення
    [TestMethod]
    public void Notify_ObserverLeavesDuringNotification_OthersStillNotified()
    {
        //arrange
        var game = new GomokuGame(15);
        IDisposable? leavingSubscription = null;
        var leaving = new Mock<IGameObserver>();
        leaving
            .Setup(o => o.OnGameChanged(game, It.IsAny<GameEventKind>()))
            .Callback(() => leavingSubscription?.Dispose());
        leavingSubscription = game.Attach(leaving.Object);
        var staying = new Mock<IGameObserver>();
        using var subscription = game.Attach(staying.Object);
        TestBoards.Play(game, "H8 H9"); //act
        //assert
        leaving.Verify(o => o.OnGameChanged(game, GameEventKind.MoveMade), Times.Once());
        staying.Verify(o => o.OnGameChanged(game, GameEventKind.MoveMade), Times.Exactly(2));
    }
}

[TestClass]
[TestCategory("Unit")]
public sealed class ScoreBoardTests
{
    //38. рахунок, перемога чорних
    [TestMethod]
    public void OnGameChanged_BlackWins_CountsBlackWin()
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        TestBoards.Play(game, TestBoards.BlackWinsInRow); //act
        //assert
        Assert.AreEqual(1, score.BlackWins);
        Assert.AreEqual(0, score.WhiteWins);
        Assert.AreEqual(0, score.Draws);
    }

    //39. рахунок, перемога білих
    [TestMethod]
    public void OnGameChanged_WhiteWins_CountsWhiteWin()
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        TestBoards.Play(game, TestBoards.WhiteWinsOnDiagonal); //act
        //assert
        Assert.AreEqual(1, score.WhiteWins);
        Assert.AreEqual(0, score.BlackWins);
    }

    //40. рахунок, нічия
    [TestMethod]
    public void OnGameChanged_Draw_CountsDraw()
    {
        //arrange
        var game = new GomokuGame(5);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        TestBoards.Play(game, TestBoards.DrawOnFiveByFive); //act
        Assert.AreEqual(1, score.Draws); //assert
    }

    //41. рахунок без результату
    [TestMethod]
    public void OnGameChanged_MovesWithoutResult_KeepsScoreZero()
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        //act
        TestBoards.Play(game, "H8 H9 G8");
        game.Restart();
        Assert.AreEqual(0, score.BlackWins + score.WhiteWins + score.Draws); //assert
    }

    //42. рахунок за кілька партій
    [TestMethod]
    public void OnGameChanged_SeveralGames_AccumulatesScore()
    {
        //arrange
        var game = new GomokuGame(15);
        var score = new ScoreBoard();
        using var subscription = game.Attach(score);
        //act
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        game.Restart();
        TestBoards.Play(game, TestBoards.BlackWinsInRow);
        game.Restart();
        TestBoards.Play(game, TestBoards.WhiteWinsOnDiagonal);
        //assert
        Assert.AreEqual(2, score.BlackWins);
        Assert.AreEqual(1, score.WhiteWins);
    }
}
