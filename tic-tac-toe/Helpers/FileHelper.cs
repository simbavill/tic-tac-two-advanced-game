namespace Helpers;

public static class FileHelper
{
    private const string RiderCatalogAddress = "RiderStuff";

    private static readonly string BasePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) +
                                              Path.DirectorySeparatorChar +
                                              RiderCatalogAddress +
                                              Path.DirectorySeparatorChar;

    public static readonly string PathConfig = BasePath +
                                               "tictactoe_configurations" +
                                               Path.DirectorySeparatorChar;

    public static readonly string PathGames = BasePath +
                                              "games" +
                                              Path.DirectorySeparatorChar;

    public static readonly string PathDb = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) +
                                           Path.DirectorySeparatorChar +
                                           "RiderProjects" +
                                           Path.DirectorySeparatorChar +
                                           "C_Sharp1_icd0008-24f" +
                                           Path.DirectorySeparatorChar +
                                           "tic-tac-toe" +
                                           Path.DirectorySeparatorChar +
                                           "WebApp" +
                                           Path.DirectorySeparatorChar;
    

    public const string ConfigExtension = ".config.json";
    public const string GameExtension = ".game.json";
}