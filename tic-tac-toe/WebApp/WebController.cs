using DAL;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;

namespace WebApp;

public static class WebController
{
    private static IGameRepo _gameRepo = null!;
    private static string? Error { get; set; }
    private static string UserName { get; set; } = null!;
    private static string? SecondUserName { get; set; }

    private static Guid GameId { get; set; }
    private static Game Game { get; set; } = null!;
    private static TicTacToeBrain GameInstance { get; set; } = null!;
    private static bool? MoveGrid { get; set; }
    private static bool? RemovePiece { get; set; }

    public static bool MainGameLoop(IGameRepo gameRepo, Guid gameId, string userName, string? secondUserName,
        bool? isMultiplayer, int? x, int? y, bool? moveGrid, bool? removePiece = false)
    {
        Init(gameRepo, gameId, userName, secondUserName, isMultiplayer, moveGrid, removePiece);

        if (GameInstance.CurrentPlayer.PlayerType == EPlayerType.Ai)
        {
            Thread.Sleep(500);
            GameInstance.ActionAiTurn();
            return SaveGame() == EGameStatus.Ongoing;
        } 
        
        if ( x == null || y == null)
        {
            if (SecondUserName != null) SaveGame();
            return true;
        }

        var coord = new Coordinate((int)x, (int)y);

        if (RemovePiece == true)
        {
            var moveSuccess = ActionMovePieceSuccess(coord);
            if (!moveSuccess) return true;
        }
        else
        {
            if (moveGrid == true && GameInstance.WinGridCenter != null)
            {
                var centerX = GameInstance.WinGridCenter.X + coord.X;
                var centerY = GameInstance.WinGridCenter.Y + coord.Y;
                var newWinGridCenter = new Coordinate(centerX, centerY);

                var moveGridSuccess = GameInstance.ActionMoveGrid(newWinGridCenter);

                if (!moveGridSuccess)
                {
                    Error = Helpers.StringHelpers.WebErrorInvalidGridMove;
                    return true;
                }
            }
            else
            {
                GameInstance.ActionPlaceNewPiece(coord);
            }
        }

        var gameStatus = SaveGame();

        return gameStatus == EGameStatus.Ongoing;
    }

    private static void Init(IGameRepo gameRepo, Guid gameId, string userName, string? secondUserName,
        bool? isMultiplayer, bool? moveGrid, bool? removePiece)
    {
        UserName = userName;
        SecondUserName = secondUserName;
        MoveGrid = moveGrid;
        RemovePiece = removePiece;

        _gameRepo = gameRepo;
        Game = _gameRepo.GetGameById(gameId, UserName)!;
        GameId = Game.Id;
        GameInstance = new TicTacToeBrain(Game.GetGameState().Config, true, Game.GameState);

        if (isMultiplayer == true)
        {
            _gameRepo.SaveGame(Game.GameState, UserName, SecondUserName, Game.Id);
        }
    }

    private static bool ActionMovePieceSuccess(Coordinate coord)
    {
        var gamePiece = GameInstance.GameBoard[GameInstance.GetCoordIndex(coord.X, coord.Y)];
        if (gamePiece != EGamePiece.Empty)
        {
            var removeSuccess = GameInstance.ActionRemoveExistingPiece(coord);
            if (removeSuccess) return false;

            Error = Helpers.StringHelpers.WebErrorInvalidGridMove;
            return true;
        }

        GameInstance.ActionPlaceNewPiece(coord);
        RemovePiece = false;

        return false;
    }

    private static EGameStatus SaveGame()
    {
        
        var playerOne = GameInstance.GetGameState().Players[0];
        var playerCount = GameInstance.Players.Count(p => p != null);

        if (SecondUserName != null && playerCount < 2)
        {
            var playerTwo = new Player
            {
                NickName = SecondUserName,
                PlayerType = EPlayerType.Human,
                PlayerGamePiece = playerOne.PlayerGamePiece == EGamePiece.X ? EGamePiece.O : EGamePiece.X
            };
            GameInstance.GetGameState().Players[1] = playerTwo;
        }

        var gameStatus = GameInstance.GetGameStatus();
        _gameRepo.SaveGame(GameInstance.GetGameStateJson(), UserName, SecondUserName, Game.Id);

        return gameStatus;
    }

    public static Game GetGame()
    {
        return Game;
    }

    public static TicTacToeBrain GetGameInstance()
    {
        return GameInstance;
    }
}
