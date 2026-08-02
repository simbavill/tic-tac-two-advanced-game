using SH = Helpers.StringHelpers;
using ConsoleUI;

namespace MenuSystem;

public class Menu
{
    private string MenuHeader { get; set; }
    private EMenuLevel MenuLevel { get; set; }
    private bool IsCustomMenu { get; set; }
    private bool IsCustomMenuDesign { get; set; }

    private List<MenuItem> MenuItems { get; set; }
    private readonly MenuItem _menuItemExit = new() { Shortcut = SH.ExitShortcut, Title = "Exit" };
    private readonly MenuItem _menuItemReturn = new() { Shortcut = SH.ReturnShortcut, Title = "Return" };
    private readonly MenuItem _menuItemReturnMain = new() { Shortcut = SH.ReturnToMainMenuShortcut, Title = "Return to Main menu" };

    public void SetMenuItemAction(string shortCut, Func<string> action)
    {
        var menuItem = MenuItems.Single(m => m.Shortcut == shortCut);
        menuItem.MenuItemAction = action;
    }

    public void AddMenuItem(MenuItem menuItem)
    {
        MenuItems.Add(menuItem);
    }

    public Menu(EMenuLevel menuLevel, string menuHeader, List<MenuItem> menuItems,
        bool isCustomMenu = false, bool isCustomMenuDesign = false)
    {
        if (string.IsNullOrWhiteSpace(menuHeader))
        {
            throw new ApplicationException(SH.ErrorEmptyMenuHeader);
        }

        MenuHeader = menuHeader;

        if (menuItems == null || menuItems.Count == 0)
        {
            throw new ApplicationException(SH.ErrorEmptyMenuItem);
        }

        MenuItems = menuItems;
        MenuLevel = menuLevel;
        IsCustomMenu = isCustomMenu;
        IsCustomMenuDesign = isCustomMenuDesign;


        if (MenuLevel != EMenuLevel.Main)
        {
            MenuItems.Add(_menuItemReturn);
        }

        if (MenuLevel == EMenuLevel.Deep)
        {
            MenuItems.Add(_menuItemReturnMain);
        }

        MenuItems.Add(_menuItemExit);
    }


    public string Run()
    {
        do
        {
            var menuItem = DisplayMenuGetUserChoice();
            var menuReturnValue = "";
            
            // DEV MODE
            //Visualizer.WriteLineColored(menuItem.ToString(), ConsoleColor.Red);

            if (menuItem.MenuItemAction != null)
            {
                menuReturnValue = menuItem.MenuItemAction();
                
                if (IsCustomMenu || IsCustomMenuDesign)
                {
                    return menuReturnValue;
                }
            }

            if (menuItem.Shortcut == _menuItemReturn.Shortcut)
            {
                return _menuItemReturn.Shortcut;
            }

            if (menuItem.Shortcut == _menuItemExit.Shortcut || menuReturnValue == _menuItemExit.Shortcut)
            {
                return _menuItemExit.Shortcut;
            }

            if ((menuItem.Shortcut == _menuItemReturnMain.Shortcut || menuReturnValue == _menuItemReturnMain.Shortcut)
                && MenuLevel != EMenuLevel.Main)
            {
                return _menuItemReturnMain.Shortcut;
            }

        } while (true);
        
    }


    private MenuItem DisplayMenuGetUserChoice()
    {
        do
        {
            DrawMenu();

            var userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                Visualizer.WriteLineColored(SH.ErrorEmptyInput, ConsoleColor.Red);
                Console.WriteLine();
            }
            else
            {
                userInput = userInput.ToUpper();
                foreach (var menuItem in MenuItems
                             .Where(menuItem =>
                                 menuItem.Shortcut.Equals(userInput, StringComparison.CurrentCultureIgnoreCase)))
                {
                    return menuItem;
                }

                Visualizer.WriteLineColored(SH.ErrorIncorrectInput + userInput, ConsoleColor.Red);
            }
        } while (true);
    }

    private void DrawMenu()
    {
        if (!IsCustomMenuDesign)
        {
            Visualizer.ClearConsole();
        }

        Console.WriteLine(MenuHeader);
        Console.WriteLine(Visualizer.DividerStr);

        for (var i = 0; i < MenuItems.Count; i++)
        {
            var menuItem = MenuItems[i];

            if (IsCustomMenuDesign)
            {
                Console.Write(menuItem);
                Console.Write("  ");
            }
            else
            {
                Console.WriteLine(menuItem);
            }
        }
        
        Console.WriteLine();
        Console.Write("ENTER: ");
    }
}