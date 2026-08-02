using System.ComponentModel.DataAnnotations;

namespace Domain;

public class Game : BaseEntity
{
    [MaxLength(256)] public string GameName { get; set; } = null!;
    [MaxLength(10240)] public string GameState { get; set; } = null!;
    [MaxLength(128)] public string UserName { get; set; } = null!;
    [MaxLength(128)] public string? SecondUserName { get; set; } = null!;

    public bool IsMultiplayerGame { get; set; } = false;
    public EGameStatus GameStatus { get; set; } = EGameStatus.Ongoing;
    public Guid ConfigId { get; set; }


    public override string ToString()
    {
        return System.Text.Json.JsonSerializer.Serialize(this);
    }

    public GameState GetGameState()
    {
        return System.Text.Json.JsonSerializer.Deserialize<GameState>(GameState)!;
    }

    public string CreateGameName(GameState gameState)
    {
        return gameState.Config.ConfigName + "  " +
               gameState.Players[0].NickName + " vs " + gameState.Players[1]?.NickName + "  " +
               CreatedAt.ToString("dd-MMM (HH\\'mm)");
    }
}