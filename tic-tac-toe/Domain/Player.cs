namespace Domain;

public class Player
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NickName { get; set; } = null!;
    public EPlayerType PlayerType { get; set; }
    public EGamePiece PlayerGamePiece { get; set; }

    public override string ToString()
    {
        return $"{NickName} ({PlayerGamePiece})";
    }
}