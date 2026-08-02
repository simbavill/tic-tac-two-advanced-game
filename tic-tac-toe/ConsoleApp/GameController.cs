using ConsoleUI;
using DAL;
using Domain;
using GameBrain;
using IH = Helpers.InputHelpers;
using SH = Helpers.StringHelpers;
using MenuSystem;

namespace ConsoleApp;

public static class GameController
{
    private static TicTacToeBrain _gameInstance = null!;
    private static Config _config = null!;
    private static IConfigRepo _configRepo = null!;
    private static IGameRepo _gameRepo = null!;
    private static Guid? _ongoingGameId;
    private static string _userName = null!;
    private static string? _secondUserName;



    public static string MainGameLoop(IConfigRepo configRepo, IGameRepo gameRepo, string userName, Guid ongoingGameId = default)
    {
        Init(configRepo, gameRepo, userName, ongoingGameId);

        if (ongoingGameId != Guid.Empty)
        {
            LoadOngoingGame(ongoingGameId);
        }
        else
        {
            var configShortcut = SelectConfiguration();
            if (!int.TryParse(configShortcut, out var configNo)) return configShortcut;
            StartNewGame(configNo);
        }
        
        return RunGame();
    }

    private static string RunGame()
    {
        Visualizer.DrawOngoingGameUi(_gameInstance);
        while (true)
        {
            if (!PlayerChooseAction()) return "";
            Visualizer.DrawOngoingGameUi(_gameInstance);
            IsGameOver();
        }
    }


    private static bool PlayerChooseAction()
    {
        if (_gameInstance.CurrentPlayer.PlayerType == EPlayerType.Ai)
        {
            _gameInstance.ActionAiTurn();
        }
        else
        {
            var chosenHumanAction = Menus.CreateAndRunDynamicActionMenu(_gameInstance);
            return chosenHumanAction is not (SH.ExitShortcut or SH.SaveExitShortcut);
        }

        return true;
    }
    
    public static string ActionPlacePiece()
    {
        ActionValidationLoop(EGameAction.PlacePiece);

        return "1";
    }

    public static string ActionMovePiece()
    {
        var targetPiece = ActionValidationLoop(EGameAction.RemovePiece, SH.PromptRemovePiece);

        ActionValidationLoop(EGameAction.PlacePiece, SH.PromptMovePiece, targetPiece);

        return "2";
    }

    public static string ActionMoveGrid()
    {
        ActionValidationLoop(EGameAction.MoveGrid, SH.PromptMoveGrid);

        return "3";
    }

    private static Coordinate ActionValidationLoop(EGameAction action, string prompt = "", Coordinate? lastLocation = null)
    {
        var targetCoord = new Coordinate(0, 0);
        
        var moveSuccess = false;
        while (!moveSuccess)
        {
            if (prompt != "") Visualizer.WriteLineColored(prompt, ConsoleColor.Yellow);
            targetCoord = IH.PromptAndValidateCoordinates( _gameInstance.RowXLength, _gameInstance.ColumnYLength);
            
            if (lastLocation != null && targetCoord.Equals(lastLocation))
            {
                Visualizer.WriteLineColored(SH.ErrorIncorrectInput + targetCoord, ConsoleColor.Red);
                continue;
            }
            
            moveSuccess = ActionSuccess(targetCoord, action);
        }

        return targetCoord;
    }

    private static bool ActionSuccess(Coordinate targetCoord, EGameAction action)
    {
        var moveSuccess = action switch
        {
            EGameAction.PlacePiece => _gameInstance.ActionPlaceNewPiece(targetCoord),
            EGameAction.RemovePiece => _gameInstance.ActionRemoveExistingPiece(targetCoord),
            EGameAction.MoveGrid => _gameInstance.ActionMoveGrid(targetCoord),
            _ => false
        };

        if (!moveSuccess)
        {
            var errorMessage = action switch
            {
                EGameAction.MoveGrid => SH.ErrorInvalidGridMove,
                _ => SH.ErrorIncorrectInput + targetCoord
            };

            Visualizer.WriteLineColored(errorMessage, ConsoleColor.Red);
        }

        return moveSuccess;
    }

    public static string SaveGame()
    {
        _gameRepo.SaveGame(_gameInstance.GetGameStateJson(), _userName, _secondUserName, _ongoingGameId);
        
        return SH.SaveExitShortcut;
    }


    private static void Init(IConfigRepo configRepo, IGameRepo gameRepo, string userName, Guid? ongoingGameId)
    {
        _configRepo = configRepo;
        _gameRepo = gameRepo;
        _userName = userName;
        _ongoingGameId = ongoingGameId;
    }

    private static void StartNewGame(int configNo)
    {
        var chosenConfig = _configRepo.GetConfigByName(
            _configRepo.GetConfigNames(_userName)[configNo], _userName);

        _config = chosenConfig!;
        _gameInstance = new TicTacToeBrain(chosenConfig!);

        SelectPlayers();
    }
    
    private static void LoadOngoingGame(Guid gameId)
    {
        var game = _gameRepo.GetGameById(gameId, _userName);
        if (game == null) throw new FileNotFoundException($"No game found with this ID: {gameId}");
        var config = game.GetGameState().Config;

        _config = config;
        _gameInstance = new TicTacToeBrain(config, true, game.GameState);

        if (game.GameStatus != EGameStatus.Ongoing)
        {
            Visualizer.DrawFinishedGameUi(_gameInstance, game.GameStatus);
            AskNewGame();
        }
    }

    private static string SelectConfiguration()
    {
        var configMenuItems = new List<MenuItem>();

        for (var i = 0; i < _configRepo.GetConfigNames(_userName).Count; i++)
        {
            var returnValue = i.ToString();
            configMenuItems.Add(new MenuItem()
            {
                Title = _configRepo.GetConfigNames(_userName)[i],
                Shortcut = (i + 1).ToString(),
                MenuItemAction = () => returnValue
            });
        }

        var configMenu = new Menu(EMenuLevel.Secondary, SH.MenuTitleConfig, configMenuItems, true);

        return configMenu.Run();
    }

    private static void SelectPlayers()
    {
        Visualizer.ClearConsole();

        const int playerCount = 2;
        var playerGamePiece = EGamePiece.X;

        for (var i = 0; i < playerCount; i++)
        {
            Console.WriteLine();

            Console.WriteLine($"PLAYER {i + 1} ({playerGamePiece})");

            var playerType = IH.PromptAndValidateInput(SH.PromptPlayerType, SH.ShortcutHuman, IH.TypeReq);
            Visualizer.WriteLineColored(playerType, ConsoleColor.Green);


            string playerName;
            if (playerType == SH.ShortcutHuman)
            {
                var defaultName = SH.ShortcutHuman + "_" + (i + 1);
                var prompt = SH.PromptPlayerName + $"[{defaultName}]:";
                playerName = i == 0 ? _userName : IH.PromptAndValidateInput(prompt, defaultName, IH.LengthReq32);
                _secondUserName = playerName;
            }
            else
            {
                playerName = i == 0 ? SH.NickNameAi + "_1" : SH.NickNameAi;
            }

            Visualizer.WriteLineColored(playerName, ConsoleColor.Green);

            var player = new Player
            {
                NickName = playerName,
                PlayerType = playerType == SH.ShortcutHuman ? EPlayerType.Human : EPlayerType.Ai,
                PlayerGamePiece = playerGamePiece
            };
            
            _gameInstance.AddPlayer(player, i);
            playerGamePiece = EGamePiece.O;
        }

        SelectStartingPlayer();
    }
    
    private static void SelectStartingPlayer()
    {
        var player1 = _gameInstance.Players[0];
        var player2 = _gameInstance.Players[1];
        var prompt = $"{SH.PromptStartingPlayer} \n  1) {player1} \n  2) {player2} \n[Default: 1]: ";
        var startingPlayerNr = IH.PromptAndValidateInput(prompt , 1, IH.StartingPlayerReq);

        _gameInstance.CurrentPlayer = player1;
        if (startingPlayerNr == 2) _gameInstance.CurrentPlayer = player2;
    }

    private static void IsGameOver()
    {
        var gameStatus = _gameInstance.GetGameStatus();

        if (gameStatus == EGameStatus.Ongoing) return;
        
        Visualizer.DrawFinishedGameUi(_gameInstance, gameStatus);
        
        SaveGame();
        AskNewGame();
    }

    private static void AskNewGame()
    {
        var userInput = IH.PromptAndValidateInput(SH.PromptNewGame, "N", IH.YesNoReq);

        if (userInput == SH.YesShortcut)
        {
            StartNewGameWithSamePlayersAndConfig();
        }
        else
        {
            Menus.MainMenu.Run();
        }
    }
    
    private static void StartNewGameWithSamePlayersAndConfig()
    {
        var players = _gameInstance.Players;
        _gameInstance = new TicTacToeBrain(_config);
        _gameInstance.AddPlayers(players);
        
        SelectStartingPlayer();
        
        RunGame();
    }
}