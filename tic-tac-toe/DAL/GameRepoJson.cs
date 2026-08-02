using System.Resources;
using Domain;
using GameBrain;
using FH = Helpers.FileHelper;

namespace DAL;

public class GameRepoJson : IGameRepo
{
    public List<string> GetGameNames(string userName)
    {
        return Directory
            .GetFiles(FH.PathGames, $"*{FH.GameExtension}")
            .Where(fullFileName =>
            {
                var jsonContent = File.ReadAllText(fullFileName);
                var game = System.Text.Json.JsonSerializer.Deserialize<Game>(jsonContent)!; 
                return game.UserName == userName || game.UserName == null || game.IsMultiplayerGame;
            })
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList();
    }

    public List<Game> GetGames(string userName, bool? isMultiplayer = false)
    {
        var games = new List<Game>();

        var gameNames = GetGameNames(userName);

        foreach (var gameName in gameNames)
        {
            var game = GetGameByName(gameName, userName);
            games.Add(game!);
        }
        
        games = games
            .OrderBy(g => g.CreatedAt)
            .ToList();

        return games;
    }

    public Game? GetGameByName(string gameName, string userName)
    {
        var gameJsonStr = File.ReadAllText(FH.PathGames + gameName + FH.GameExtension);
        var game = System.Text.Json.JsonSerializer.Deserialize<Game>(gameJsonStr);

        if (game?.UserName == userName || game?.UserName == null || game.IsMultiplayerGame)
        {
            return game;
        }
        
        return null;
    }

    public Guid SaveGame(string gameStateJson, string userName, string? secondUserName, Guid? existingGameId, bool? isMultiplayer = false)
    {
        Game game;
        if (existingGameId != null && existingGameId != Guid.Empty)
        {
            game = GetGameById((Guid)existingGameId!, userName)!;
            game.GameState = gameStateJson;
            game.GameStatus = game.GetGameState().GameStatus;
            game.ModifiedAt = DateTime.Now;
        }
        else
        {
            game = new Game
            {
                Id = Guid.NewGuid(),
                GameState = gameStateJson
            };
            
            var gameState = game.GetGameState();
            
            game.GameName = game.CreateGameName(gameState);
            game.GameStatus = gameState.GameStatus;
            game.ConfigId = gameState.Config.Id;
            game.UserName = userName;
            game.SecondUserName = secondUserName;
            
            if (isMultiplayer == true) game.IsMultiplayerGame = true;
        }
        
        var fileName = FH.PathGames +
                       game.GameName +
                       FH.GameExtension;
        
        File.WriteAllText(fileName, game.ToString());
        return game.Id;
    }

    public Game? GetGameById(Guid gameId, string userName)
    {
        var gameFiles = Directory.GetFiles(FH.PathGames, $"*{FH.GameExtension}")
            .Where(fullFileName =>
            {
                var jsonContent = File.ReadAllText(fullFileName);
                var game = System.Text.Json.JsonSerializer.Deserialize<Game>(jsonContent)!; 
                return game.UserName == userName || game.UserName == null || game.IsMultiplayerGame; 
            });

        foreach (var file in gameFiles)
        {
            var gameJsonStr = File.ReadAllText(file);
            var game = System.Text.Json.JsonSerializer.Deserialize<Game>(gameJsonStr);

            if (game != null && game.Id == gameId)
            {
                return game;
            }
        }

        return null;
    }

    public TicTacToeBrain LoadGame(Guid gameId, IConfigRepo configRepo, string userName)
    {
        var game = GetGameById(gameId, userName);
        if (game == null) throw new FileNotFoundException($"No game found with this ID: {gameId}");

        var config = game.GetGameState().Config;

        var gameInstance = new TicTacToeBrain(config);
        gameInstance.SetGameState(game.GameState);

        return gameInstance;
    }

    public Guid DeleteGame(Guid gameId, string userName)
    {
        var game = GetGameById(gameId, userName)!;
        
        var fileName = FH.PathGames +
                       game.GameName +
                       FH.GameExtension;

        File.Delete(fileName);

        return game.Id;
    }
}