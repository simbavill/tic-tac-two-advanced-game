using System.Resources;
using Domain;
using GameBrain;
using Microsoft.EntityFrameworkCore;

namespace DAL;

public class GameRepoDb : IGameRepo
{
    private readonly AppDbContext _ctx;

    public GameRepoDb(AppDbContext ctx)
    {
        _ctx = ctx;
    }

    public List<string> GetGameNames(string userName)
    {
        return _ctx.Games
            .Where(g => g.UserName == userName || g.UserName == null || g.IsMultiplayerGame)
            .OrderByDescending(g => g.ModifiedAt)
            .Select(g => g.GameName)
            .ToList();
    }

    public List<Game> GetGames(string userName, bool? isMultiplayer = false)
    {
        return _ctx.Games
            .Where(g => g.UserName == userName || g.UserName == null || g.IsMultiplayerGame)
            .OrderByDescending(g => g.CreatedAt)
            .ToList();
    }

    public Game GetGameByName(string gameName, string userName)
    {
        var game = _ctx.Games
            .Where(g => g.UserName == userName || g.UserName == null || g.IsMultiplayerGame)
            .First(g => g.GameName == gameName);

        return game;
    }

    public Guid SaveGame(string gameStateJson, string? userName, string? secondUserName, Guid? existingGameId = null, bool? isMultiplayer = false)
    {
        Game game;
        
        if (existingGameId != null && existingGameId != Guid.Empty)
        {
            game = GetGameById((Guid)existingGameId, userName);
            game.GameState = gameStateJson;
            game.GameStatus = game.GetGameState().GameStatus;
            game.ModifiedAt = DateTime.Now;
            
            _ctx.Games.Update(game);
        }
        else
        {
            game = new Game
            {
                Id = Guid.NewGuid(),
                GameState = gameStateJson,
            };

            var gameState = game.GetGameState();
            
            game.GameStatus = gameState.GameStatus;
            game.ConfigId = gameState.Config.Id;
            game.UserName = userName;
            game.SecondUserName = secondUserName;
            game.GameName = game.CreateGameName(gameState);

            if (isMultiplayer == true) game.IsMultiplayerGame = true;

            _ctx.Games.Add(game);
        }

        _ctx.SaveChanges();

        return game.Id;
    }

    public Game GetGameById(Guid gameId, string userName)
    {
        var game = _ctx.Games
            .Where(g => g.UserName == userName || g.UserName == null || g.IsMultiplayerGame)
            .First(g => g.Id == gameId);
        return game;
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
        var game = GetGameById(gameId, userName);

        _ctx.Games.Remove(game);
        _ctx.SaveChanges();

        return game.Id;
    }
}