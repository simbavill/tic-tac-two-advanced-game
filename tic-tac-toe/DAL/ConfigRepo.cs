using Domain;
using GameBrain;

namespace DAL;

public class ConfigRepo
{
    private readonly List<Config> _configs =
    [
        new Config()
        {
            ConfigName = "Classical Tic-Tac-Toe (3x3)",
            BoardSizeWidth = 3,
            BoardSizeHeight = 3,
            WinCondition = 3,
        },
        new Config()
        {
            ConfigName = "Tic-Tac-Two with Grid (5x5)",
            BoardSizeWidth = 5,
            BoardSizeHeight = 5,
            WinCondition = 3,
            
            WinGridSize = 3,
            MovePieceAfterNTurns = 4,
            MoveGridAfterNTurns = 4,
        },
        new Config()
        {
            ConfigName = "Four-in-a-row (10x10)",
            BoardSizeWidth = 10,
            BoardSizeHeight = 10,
            WinCondition = 4,
        },
        new Config()
        {
            ConfigName = "Gomoku aka Five-in-a-row (15x15)",
            BoardSizeWidth = 15,
            BoardSizeHeight = 15,
            WinCondition = 5,
        },
        
        // FUTURE IMPLEMENTATION after defending.
        // new Config()
        // {
        //     ConfigName = "XXX Ultimate Tic-Tac-Toe",
        //     IsDefaultConfig = true,
        //     BoardSizeWidth = 9,
        //     BoardSizeHeight = 9,
        //     WinCondition = 3,
        // },
        // new Config()
        // {
        //     ConfigName = "XXX Connect Four",
        //     IsDefaultConfig = true,
        //     BoardSizeWidth = 7,
        //     BoardSizeHeight = 6,
        //     WinCondition = 4,
        // }

    ];

    public List<string> GetConfigurationNames(string? userName = null)
    {
        return _configs
            .OrderBy(c => c.ConfigName)
            .Select(config => config.ConfigName)
            .ToList();
    }

    public Config GetConfigurationByName(string configName, string? userName = null)
    {
        return _configs
            .Single(c => c.ConfigName == configName);
    }
    
    
}