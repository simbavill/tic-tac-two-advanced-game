using DAL;
using MenuSystem;
using SH = Helpers.StringHelpers;

namespace ConsoleApp;

public static class LoadGamesController
{
    private static IGameRepo _gameRepo = null!;
    private static IConfigRepo _configRepo = null!;
    private static string _userName = null!;

    
    public static string MainLoop(IGameRepo gameRepo, IConfigRepo configRepo, string userName)
    {
        Init(gameRepo, configRepo, userName);

        var menuItems = GetGames();

        var loadGamesMenu =
            new Menu(
                EMenuLevel.Secondary,
                SH.MenuTitleLoadGames, 
                menuItems,
                true
            );

        return loadGamesMenu.Run();
    }

    private static void Init(IGameRepo gameRepo, IConfigRepo configRepo, string userName)
    {
        _gameRepo = gameRepo;
        _configRepo = configRepo;
        _userName = userName;
    }

    private static List<MenuItem> GetGames()
    {
        var gamesMenuList = new List<MenuItem>();
        var gamesCount = _gameRepo.GetGameNames(_userName).Count;

        for (var i = 0; i < gamesCount; i++)
        {
            var gameName = _gameRepo.GetGameNames(_userName)[i];
            var gameId = _gameRepo.GetGameByName(gameName, _userName)!.Id;

            gamesMenuList.Add(new MenuItem()
            {
                Title = gameName,
                Shortcut = (i + 1).ToString(),
                MenuItemAction = () => GameController.MainGameLoop(_configRepo, _gameRepo, _userName, gameId)
            });
        }

        if (gamesCount == 0)
        {
            gamesMenuList.Add(new MenuItem()
            {
                Title = "No games found!",
                Shortcut = "INFO"
            });
        }

        return gamesMenuList;
    }
}