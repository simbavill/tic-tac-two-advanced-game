namespace Domain;

public class GameState
{
    public EGameStatus GameStatus { get; set; }
    public EGamePiece[] GameBoard { get; set; } = null!;
    public Player[] Players { get; set; } = new Player[2];
    public Player CurrentPlayer { get; set; } = null!;
    public int TurnCount { get; set; } = 1;
    public Coordinate? WinGridCenter { get; set; }
    public Config Config { get; set; } = null!;

    public GameState(EGamePiece[] gameBoard, Config config)
    {
        GameBoard = gameBoard;
        Config = config;
    }
    
    // public EGamePiece[][] GetGameBoardAs2D()
    // {
    //     var twoDimensionalBoard = GameBoard
    //         .Select((value, index) => new { value, index })
    //         .GroupBy(x => x.index / Config.BoardSizeHeight)
    //         .Select(g => g.Select(x => x.value).ToArray())
    //         .ToArray();
    //     
    //     return twoDimensionalBoard;
    // }
    
    public override string ToString()
    {
        return System.Text.Json.JsonSerializer.Serialize(this);
    }
}