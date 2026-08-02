using ConsoleUI;
using Domain;
using GameBrain;

namespace TestGameBrain;

public class Tests
{
    private TicTacToeBrain _gameClassical;
    private TicTacToeBrain _gameBig;
    private TicTacToeBrain _gameMedium;
    private TicTacToeBrain _gameGomoku;


    [SetUp]
    public void Setup()
    {
        var confClassical = new Config()
        {
            ConfigName = "A Classical (3x3)",
            BoardSizeWidth = 3,
            BoardSizeHeight = 3,
            WinCondition = 3,
            MovePieceAfterNTurns = 0
        };


        var confBig = new Config()
        {
            ConfigName = "Big board (10x10)",
            BoardSizeWidth = 10,
            BoardSizeHeight = 10,
            WinCondition = 3,
            MovePieceAfterNTurns = 0
        };

        var confMedium = new Config()
        {
            ConfigName = "Medium board (5x5)",
            BoardSizeWidth = 5,
            BoardSizeHeight = 5,
            WinCondition = 3,
            MovePieceAfterNTurns = 0
        };

        var confGomoku = new Config()
        {
            ConfigName = "Gomoku aka Five-in-a-row (15x15)",
            BoardSizeWidth = 15,
            BoardSizeHeight = 15,
            WinCondition = 5,
            MovePieceAfterNTurns = 0
        };

        _gameClassical = new TicTacToeBrain(confClassical);
        _gameBig = new TicTacToeBrain(confBig);
        _gameMedium = new TicTacToeBrain(confMedium);
        _gameGomoku = new TicTacToeBrain(confGomoku);
    }
    
    [Test]
    public void Test3x3_HorizontalWin()
    {
        var gameInstance = _gameClassical;
        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O      
        gameInstance.ActionPlaceNewPiece(1, 2); // X
        gameInstance.ActionPlaceNewPiece(3, 2); // O
        gameInstance.ActionPlaceNewPiece(1, 3); // X

        Visualizer.DrawOngoingGameUi(gameInstance);
        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected a horizontal win for X.");
    }

    [Test]
    public void Test3x3_VerticalWin()
    {
        var gameInstance = _gameClassical;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(1, 2); // O
        gameInstance.ActionPlaceNewPiece(2, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 2); // O
        gameInstance.ActionPlaceNewPiece(3, 1); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected a vertical win for X.");
    }

    [Test]
    public void Test3x3_DownwardDiagonalWin()
    {
        var gameInstance = _gameClassical;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O
        gameInstance.ActionPlaceNewPiece(2, 2); // X
        gameInstance.ActionPlaceNewPiece(3, 1); // O
        gameInstance.ActionPlaceNewPiece(3, 3); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected a downward diagonal win for X.");
    }

    [Test]
    public void Test3x3_UpwardDiagonalWin()
    {
        var gameInstance = _gameClassical;

        gameInstance.ActionPlaceNewPiece(3, 1); // X
        gameInstance.ActionPlaceNewPiece(1, 1); // O
        gameInstance.ActionPlaceNewPiece(2, 2); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O
        gameInstance.ActionPlaceNewPiece(1, 3); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected an upward diagonal win for X.");
    }

    [Test]
    public void Test3x3_NoWin()
    {
        var gameInstance = _gameClassical;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O
        gameInstance.ActionPlaceNewPiece(1, 2); // X
        gameInstance.ActionPlaceNewPiece(3, 2); // O
        gameInstance.ActionPlaceNewPiece(3, 3); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.Ongoing), "There should not be a win.");
    }
    
    [Test]
    public void Test3x3_NearHorizontalWin()
    {
        var gameInstance = _gameClassical;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O
        gameInstance.ActionPlaceNewPiece(1, 2); // X
        gameInstance.ActionPlaceNewPiece(3, 2); // O

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.Ongoing), "There should not be a win, it's one move away for X.");
    }

    [Test]
    public void Test3x3_NearVerticalWin()
    {
        var gameInstance = _gameClassical;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(1, 2); // O
        gameInstance.ActionPlaceNewPiece(2, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 2); // O

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.Ongoing), "There should not be a win, it's one move away for X.");
    }

    [Test]
    public void Test3x3_NearDownwardDiagonalWin()
    {
        var gameInstance = _gameClassical;

        Console.WriteLine("Current Player:");
        Console.WriteLine(gameInstance.CurrentPlayer);

        gameInstance.CurrentPlayer = new Player()
        {
            PlayerGamePiece = EGamePiece.X
        };

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O
        gameInstance.ActionPlaceNewPiece(2, 2); // X
        gameInstance.ActionPlaceNewPiece(3, 1); // O

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.Ongoing), "There should not be a win, it's one move away for X.");
    }


    [Test]
    public void Test5x5_HorizontalWin()
    {
        var gameInstance = _gameMedium;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 1); // O
        gameInstance.ActionPlaceNewPiece(1, 2); // X
        gameInstance.ActionPlaceNewPiece(3, 2); // O
        gameInstance.ActionPlaceNewPiece(1, 3); // X
        gameInstance.ActionPlaceNewPiece(2, 3); // O
        gameInstance.ActionPlaceNewPiece(1, 4); // X
        gameInstance.ActionPlaceNewPiece(2, 4); // O
        gameInstance.ActionPlaceNewPiece(1, 5); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected a horizontal win for X.");
    }

    [Test]
    public void Test5x5_VerticalWin()
    {
        var gameInstance = _gameMedium;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(1, 2); // O
        gameInstance.ActionPlaceNewPiece(2, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 2); // O
        gameInstance.ActionPlaceNewPiece(3, 1); // X
        gameInstance.ActionPlaceNewPiece(3, 2); // O
        gameInstance.ActionPlaceNewPiece(4, 1); // X
        gameInstance.ActionPlaceNewPiece(4, 2); // O
        gameInstance.ActionPlaceNewPiece(5, 1); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected a vertical win for X.");
    }

    [Test]
    public void Test5x5_DownwardDiagonalWin()
    {
        var gameInstance = _gameMedium;

        gameInstance.ActionPlaceNewPiece(1, 1); // X
        gameInstance.ActionPlaceNewPiece(2, 2); // O
        gameInstance.ActionPlaceNewPiece(2, 1); // X
        gameInstance.ActionPlaceNewPiece(3, 3); // O
        gameInstance.ActionPlaceNewPiece(3, 1); // X
        gameInstance.ActionPlaceNewPiece(4, 4); // O
        gameInstance.ActionPlaceNewPiece(4, 1); // X
        gameInstance.ActionPlaceNewPiece(5, 5); // O
        gameInstance.ActionPlaceNewPiece(5, 1); // X

        Visualizer.DrawOngoingGameUi(gameInstance);

        Assert.That(gameInstance.IsWin(), Is.EqualTo(EGameStatus.XWin), "Expected a downward diagonal win for X.");
    }
}