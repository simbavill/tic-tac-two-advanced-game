using DAL;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages;

public class CreateGame : PageModel
{
    private readonly IConfigRepo _configRepo;
    private readonly IGameRepo _gameRepo;


    [BindProperty(SupportsGet = true)] public string? Error { get; set; }

    [BindProperty(SupportsGet = true)] public string UserName { get; set; } = null!;
    [BindProperty(SupportsGet = true)] public string? SecondUserName { get; set; }
    [BindProperty(SupportsGet = true)] public string ConfigName { get; set; } = null!;
    [BindProperty(SupportsGet = true)] public int? ModeId { get; set; }

    [BindProperty] public EGamePiece PlayerOnePiece { get; set; }
    [BindProperty] public string PlayerTwoName { get; set; } = null!;
    [BindProperty] public EPlayerType PlayerTwoType { get; set; }
    [BindProperty] public int StartingPlayerNo { get; set; }

    public SelectList ConfigSelectList { get; set; } = null!;
    public SelectList PlayerTypeSelectList { get; set; } = null!;
    public SelectList PlayerPieceSelectList { get; set; } = null!;

    public CreateGame(IConfigRepo configRepo, IGameRepo gameRepo)
    {
        _configRepo = configRepo;
        _gameRepo = gameRepo;
    }


    public IActionResult OnGet(string configName)
    {
        ConfigName = configName;

        if (ModeId.HasValue)
        {
            switch (ModeId.Value)
            {
                case 2:
                    var gameIdMultiPlayer = SaveEmptyGame();
                    return RedirectToPage("./PlayGameMultiplayer", new { UserName, SecondUserName, GameId = gameIdMultiPlayer });
                case 3:
                case 4:
                    var gameId = SaveEmptyGame();
                    return RedirectToPage("./PlayGame", new { UserName, GameId = gameId });
                default:
                    return RedirectToPage("./CreateGame", new { UserName, Mode = ModeId, ConfigName });
            }
        }

        var configNames = _configRepo.GetConfigNames(UserName);
        ConfigSelectList = new SelectList(configNames);

        EPlayerType[] playerTypes = [EPlayerType.Human, EPlayerType.Ai];
        PlayerTypeSelectList = new SelectList(playerTypes);

        EGamePiece[] playerPieces = [EGamePiece.X, EGamePiece.O];
        PlayerPieceSelectList = new SelectList(playerPieces);

        return Page();
    }

    public IActionResult OnPost()
    {
        var gameId = SaveEmptyGame();


        return RedirectToPage("./PlayGame", new { UserName, SecondUserName, GameId = gameId });
    }


    private Guid SaveEmptyGame()
    {
        var config = _configRepo.GetConfigByName(ConfigName, UserName)!;
        var gameInstance = new TicTacToeBrain(config);

        AddPlayers(gameInstance);

        var gameStateJson = gameInstance.GetGameStateJson();

        var isMultiplayer = ModeId == 2;
        var gameId = _gameRepo.SaveGame(gameStateJson, UserName, SecondUserName, Guid.Empty, isMultiplayer);
        return gameId;
    }

    private void AddPlayers(TicTacToeBrain gameInstance)
    {
        var playerOneNickname = UserName;
        var playerOneType = EPlayerType.Human;
        const EGamePiece playerOnePiece = EGamePiece.X;

        var playerTwoNickname = PlayerTwoName;
        var playerTwoType = PlayerTwoType;

        switch (ModeId)
        {
            // H vs AI
            case 3:
                playerTwoNickname = "AI";
                playerTwoType = EPlayerType.Ai;
                break;
            // AI vs AI
            case 4:
                playerOneNickname = "AI_1";
                playerOneType = EPlayerType.Ai;

                playerTwoNickname = "AI_2";
                playerTwoType = EPlayerType.Ai;
                break;
        }


        var playerOne = new Player
        {
            NickName = playerOneNickname!,
            PlayerType = playerOneType,
            PlayerGamePiece = playerOnePiece
        };

        var playerTwo = new Player
        {
            NickName = playerTwoNickname,
            PlayerType = playerTwoType,
            PlayerGamePiece = playerOnePiece == EGamePiece.X ? EGamePiece.O : EGamePiece.X
        };

        gameInstance.CurrentPlayer = StartingPlayerNo == 0 ? playerOne : playerTwo;
        gameInstance.Players = new Player[2];
        gameInstance.AddPlayer(playerOne, 0);

        var isMultiplayer = ModeId == 2;
        if (isMultiplayer) // Human vs Human Multiplayer
        {
            gameInstance.CurrentPlayer = playerOne;
        }
        else
        {
            if (playerTwo.PlayerType == EPlayerType.Human)
            {
                SecondUserName = PlayerTwoName;
            }

            gameInstance.AddPlayer(playerTwo, 1);
        }
    }
}