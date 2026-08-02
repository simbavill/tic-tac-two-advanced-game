using DAL;
using GameBrain;
using SH = Helpers.StringHelpers;
using MenuSystem;

namespace ConsoleApp;

public abstract class Menus
{
    private static IConfigRepo _configRepo = null!;
    private static IGameRepo _gameRepo = null!;
    private static string _userName = null!;


    public static void Init(IConfigRepo configRepo, IGameRepo gameRepo, string username)
    {
        _configRepo = configRepo;
        _gameRepo = gameRepo;
        _userName = username;
    }

    private static readonly MenuItem MenuItemNewGame = new MenuItem()
    {
        Shortcut = "N",
        Title = "New game",
        MenuItemAction = () => GameController.MainGameLoop(_configRepo, _gameRepo, _userName, Guid.Empty)
    };

    private static readonly MenuItem MenuItemLoadGame = new MenuItem()
    {
        Shortcut = "L",
        Title = "Load game",
        MenuItemAction = () => LoadGamesController.MainLoop(_gameRepo, _configRepo, _userName)
    };

    private static readonly MenuItem MenuItemConfigs = new MenuItem()
    {
        Shortcut = "C",
        Title = "Configurations",
        MenuItemAction = () => ConfigController.MainLoop(_configRepo, _userName)
    };

    private static readonly List<MenuItem> MainMenuItemsArray =
        [MenuItemNewGame, MenuItemLoadGame, MenuItemConfigs];

    public static readonly Menu MainMenu = new Menu(
        EMenuLevel.Main,
        SH.MenuTitleGames,
        MainMenuItemsArray);
    
    public static readonly MenuItem MenuItemPlacePiece = new MenuItem()
    {
        Shortcut = "1",
        Title = "PLACE PIECE",
        MenuItemAction = GameController.ActionPlacePiece
    };

    public static readonly MenuItem MenuItemMovePiece = new MenuItem()
    {
        Shortcut = "2",
        Title = "MOVE PIECE",
        MenuItemAction = GameController.ActionMovePiece
    };

    public static readonly MenuItem MenuItemMoveGrid = new MenuItem()
    {
        Shortcut = "3",
        Title = "MOVE GRID",
        MenuItemAction = GameController.ActionMoveGrid
    };

    public static readonly MenuItem MenuItemSaveAndExit = new MenuItem()
    {
        Shortcut = SH.SaveExitShortcut,
        Title = "Save & Exit",
        MenuItemAction = GameController.SaveGame
    };
    
    public static readonly MenuItem MenuItemCreateConfig = new MenuItem()
    {
        Shortcut = "C",
        Title = "Create custom configuration",
        MenuItemAction = ConfigController.CreateConfig
    };
    
    public static string CreateAndRunDynamicActionMenu(TicTacToeBrain gBrain)
    {
        List<MenuItem> menuItems = [MenuItemPlacePiece];
        
        if (gBrain.IsMovePiecesEnabled() && gBrain.TurnCount > 2 && gBrain.MovePieceAfterNTurns < gBrain.TurnCount)
        {
            menuItems.Add(MenuItemMovePiece);
        }

        if (gBrain.IsMoveGridEnabled() && gBrain.MoveGridAfterNTurns < gBrain.TurnCount)
        {
            menuItems.Add(MenuItemMoveGrid);
        }
        
        menuItems.Add(MenuItemSaveAndExit);

        var gameActionMenu = new Menu(
            EMenuLevel.Main,
            SH.MenuTitleGameAction,
            menuItems,
            true,
            true
        );

        return gameActionMenu.Run();
    }
}