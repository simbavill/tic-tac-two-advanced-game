namespace Helpers;

public static class StringHelpers
{
    //BASE
    private const string ErrorStr = "###ERROR###";
    private const string HintStr = " HINT:";
    private const string InputHint = $"{HintStr} Choose from existing options";
    public const string YesShortcut = "Y";
    public const string NoShortcut = "N";
    public const string ReturnShortcut = "R";
    public const string ExitShortcut = "E";
    public const string SaveExitShortcut = "S";
    public const string ReturnToMainMenuShortcut = "M";
    
    // WEB ERRORS (do it later)
    
    
    // CONSOLE ERRORS
    public const string ErrorIncorrectInput =
        $"{ErrorStr} Incorrect input: ";
    
    public const string ErrorEmptyInput = 
        $"{ErrorStr} Empty input, Try again! {InputHint}";
    
    public const string ErrorCannotMovePieces =
        $"{ErrorStr} You don't have any pieces to move! {InputHint}";

    public const string ErrorEmptyMenuItem =
        $"{ErrorStr} Empty Menu Item, Try again! {HintStr} Menu needs at least 1 Menu Item.";

    public const string ErrorEmptyMenuHeader =
        $"{ErrorStr} Empty input, Try again! {HintStr} Menu header cannot be empty.";

    public const string ErrorInvalidGridMove =
        $"{ErrorStr} {WebErrorInvalidGridMove}";
    
    public const string WebErrorInvalidGridMove =
        $"Invalid grid move, Try again! {HintStr} Grid can only be moved 1 space.";
    
    public const string WebErrorInvalidMovePieceTarget =
        $"You cannot move opponent's pieces! {HintStr} Please touch your own pieces";
    
    public const string WebErrorActionRemovePieceUnsuccessful = "Removing piece unsuccessful!";
    public const string WebErrorActionPlacePieceUnsuccessful = "Placing piece unsuccessful!";

    
    
    // PROMPTS
    public const string PromptUsername = "LOGIN \nEnter username (max 32 letters): ";
    public const string PromptRemovePiece = "PIECE TO REMOVE";
    public const string PromptMovePiece = "SUCCESS! NEW LOCATION";
    public const string PromptMoveGrid = "MOVE GRID";

    public const string PromptCoords = "ENTER Coordinates (X,Y): ";
    public const string PromptNewGame = "Do you want to start a new game? (Y/N) [N]: ";
    public const string PromptStartingPlayer = "\nSelect starting player:";
    
    public const string PromptConfigName = "Enter configuration name (name length between 1-32) ";
    public const string PromptConfigBoard = "Board size (enter a number between 3-100) [3]: ";
    public const string PromptConfigWin = "Pieces needed in a straight to win (enter a number between 3 and board size) [3]: ";
    public const string PromptUseWinGrid = "Do you want to use the moveable win grid? (Y/N) [N]: ";

    public const string PromptConfigWinGridSize = "Win grid size (enter a odd number between 3 and board size minus one) [null]: ";
    public const string PromptConfigMovePieces = "Amount of turns before you can move pieces (enter a number between 0-1000) [null]: ";
    public const string PromptConfigMoveGrid = "Amount of turns before you can the grid (enter a number between 0-1000) [null]: ";
    
    public const string PromptDeleteConfig = "Confirm delete? (Y/N) [N]:";

    private const string PromptCloseMessage = "ENTER any key to close this message: ";
    
    // PLAYERS
    public const string PromptPlayerType = $"ENTER player type ({ShortcutAi}-AI / {ShortcutHuman}-Human) [{ShortcutHuman}]: ";
    
    public const string PromptPlayerName = "ENTER player name (1-20 letters) ";
    public const string ShortcutAi = "A";
    public const string ShortcutHuman = "H";
    public const string NickNameAi = "AI";
    
    
    // MENU TITLES
    public const string MenuTitleGames = "TIC-TAC-TOE Games";
    public const string MenuTitleConfig = "TIC-TAC-TOE - Choose configuration";
    public const string MenuTitleConfigCreateOrDelete = "TIC-TAC-TOE - Create or delete configurations";
    public const string MenuTitleGameAction = "Choose turn action:";
    public const string MenuTitleLoadGames = "TIC-TAC-TOE - Load games";

    
    // POP-UPS
    public const string InfoDeleteSuccessful = $"DELETE SUCCESSFUL! \n {PromptCloseMessage}";
    public const string ErrorDelete = $"{ErrorStr} YOU CANNOT DELETE DEFAULT CONFIGURATIONS! \n{PromptCloseMessage}";
    
    
        
    
    
}