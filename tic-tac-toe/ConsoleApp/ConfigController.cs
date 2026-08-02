using System.Runtime.InteropServices.JavaScript;
using ConsoleUI;
using DAL;
using Domain;
using IH = Helpers.InputHelpers;
using SH = Helpers.StringHelpers;
using MenuSystem;

namespace ConsoleApp;

public static class ConfigController
{
    private static IConfigRepo _configRepo = null!;
    private static string _userName = null!;


    public static string MainLoop(IConfigRepo configRepo, string userName)
    {
        Init(configRepo, userName);

        var configMenuItems = GetConfigs();
        configMenuItems.Add(Menus.MenuItemCreateConfig);

        var configMenu = new Menu(EMenuLevel.Secondary, SH.MenuTitleConfigCreateOrDelete, configMenuItems, true);

        return configMenu.Run();
    }

    private static void Init(IConfigRepo configRepo, string userName)
    {
        _configRepo = configRepo;
        _userName = userName;
    }

    private static List<MenuItem> GetConfigs()
    {
        var configsMenuList = new List<MenuItem>();

        for (var i = 0; i < _configRepo.GetConfigNames(_userName).Count; i++)
        {
            var configName = _configRepo.GetConfigNames(_userName)[i];

            configsMenuList.Add(new MenuItem()
            {
                Title = configName,
                Shortcut = (i + 1).ToString(),
                MenuItemAction = () => DeleteConfig(configName)
            });
        }

        return configsMenuList;
    }

    private static string DeleteConfig(string configName)
    {
        var deletePrompt = $"Configuration - {configName}\n{SH.PromptDeleteConfig}";
        var userInput = IH.PromptAndValidateInput(deletePrompt, SH.NoShortcut, IH.YesNoReq);

        var config = _configRepo.GetConfigByName(configName, _userName);

        if (userInput != SH.YesShortcut) return "";

        if (config?.UserName != null)
        {
            Visualizer.WriteColored(SH.InfoDeleteSuccessful, ConsoleColor.DarkGreen);
            Console.Read();
            _configRepo.DeleteConfigById(config.Id, _userName);
        }
        else
        {
            Visualizer.WriteColored(SH.ErrorDelete, ConsoleColor.Red);
            Console.Read();
        }

        return "";
    }

    public static string CreateConfig()
    {
        var boardSize = IH.PromptAndValidateInput(
            SH.PromptConfigBoard, 3, IH.BoardSizeReq);
        Visualizer.WriteLineColored(boardSize.ToString(), ConsoleColor.Green);

        Func<int, bool> winAmountRangeReq = w => w >= 3 && w <= boardSize;
        var promptConfigWin = $"Pieces needed in a straight to win (enter a number between 3-{boardSize}) [3]: ";
        var winCondition = IH.PromptAndValidateInput(promptConfigWin, 3, winAmountRangeReq);
        Visualizer.WriteLineColored(winCondition.ToString(), ConsoleColor.Green);


        var useWinGrid = IH.PromptAndValidateInput(
            SH.PromptUseWinGrid, SH.NoShortcut, IH.YesNoReq);
        Visualizer.WriteLineColored(useWinGrid == SH.NoShortcut ? "No" : "Yes", ConsoleColor.Green);

        var winGridSize = -1;
        var moveGridAfterNTurns = -1;
        if (useWinGrid == SH.YesShortcut)
        {
            var range = Math.Abs(boardSize - winCondition) < 1 ? $"({winCondition})" : $"({winCondition}-{boardSize - 1})";
            var promptConfigWinGridSize = $"Win grid size (enter a odd number between {range} [3]): ";

            Func<int, bool> gridSizeReq = g => g >= winCondition && g <= boardSize - 1 && g % 2 != 0;
            winGridSize = IH.PromptAndValidateInput(promptConfigWinGridSize, -1, gridSizeReq);
            Visualizer.WriteLineColored(winGridSize == -1 ? "Special win grid disabled" : winGridSize.ToString(),
                ConsoleColor.Green);


            moveGridAfterNTurns = IH.PromptAndValidateInput(
                SH.PromptConfigMoveGrid, -1, IH.MoveReq);
            Visualizer.WriteLineColored(
                moveGridAfterNTurns == -1 ? "Moving grid disabled" : moveGridAfterNTurns.ToString(),
                ConsoleColor.Green);
        }

        var movePieceAfterNTurns = IH.PromptAndValidateInput(
            SH.PromptConfigMovePieces, -1, IH.MoveReq);
        Visualizer.WriteLineColored(
            movePieceAfterNTurns == -1 ? "Moving pieces disabled" : movePieceAfterNTurns.ToString(),
            ConsoleColor.Green);

        var rng = new Random();
        var defaultName = $"CustomConfig-{rng.Next(10, 99)} {DateTime.Now:M-dd}";
        var namePrompt = SH.PromptConfigName + $"[{defaultName}]";
        var configName = IH.PromptAndValidateInput(namePrompt, defaultName, IH.ConfigNameReq, true);
        Visualizer.WriteLineColored(configName, ConsoleColor.Green);


        var config = new Config()
        {
            ConfigName = configName,
            BoardSizeWidth = boardSize,
            BoardSizeHeight = boardSize,
            WinCondition = winCondition,
            WinGridSize = winGridSize == -1 ? null : winGridSize,
            MovePieceAfterNTurns = movePieceAfterNTurns == -1 ? null : movePieceAfterNTurns,
            MoveGridAfterNTurns = moveGridAfterNTurns == -1 ? null : moveGridAfterNTurns,
        };

        _configRepo.SaveConfig(config, _userName);

        return SH.ReturnShortcut;
    }
}