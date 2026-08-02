using Domain;
using GameBrain;

namespace DAL;

public interface IGameRepo
{
    List<string> GetGameNames(string userName);
    List<Game> GetGames(string userName, bool? isMultiplayer = false);
    Game? GetGameByName(string gameName, string userName);
    Game? GetGameById(Guid gameId, string userName);
    Guid SaveGame(string gameStateJson, string userName, string? secondUserName = null, Guid? existingGameId = null, bool? isMultiplayer = false);
    TicTacToeBrain LoadGame(Guid gameId, IConfigRepo configRepo, string userName);
    Guid DeleteGame(Guid gameId, string userName);

}