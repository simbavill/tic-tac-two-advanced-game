using System.Text.Json.Nodes;
using Domain;

namespace GameBrain;

public class TicTacToeBrain
{
    private static GameState _gameState = null!;

    public EGamePiece[] GameBoard => GetBoard();

    public int RowXLength => _gameState.Config.BoardSizeWidth;
    public int ColumnYLength => _gameState.Config.BoardSizeHeight;
    private int WinCondition => _gameState.Config.WinCondition;
    private int? WinGridSize => _gameState.Config.WinGridSize;
    public int? MovePieceAfterNTurns => _gameState.Config.MovePieceAfterNTurns;
    public int? MoveGridAfterNTurns => _gameState.Config.MoveGridAfterNTurns;

    public int TurnCount
    {
        get => _gameState.TurnCount;
        set => _gameState.TurnCount = value;
    }

    public Player[] Players
    {
        get => _gameState.Players;
        set => _gameState.Players = value;
    }

    public Player CurrentPlayer
    {
        get => _gameState.CurrentPlayer;
        set => _gameState.CurrentPlayer = value;
    }

    public Coordinate? WinGridCenter
    {
        get => _gameState.WinGridCenter;
        private set => _gameState.WinGridCenter = value;
    }

    public EGameStatus GameStatus
    {
        get => _gameState.GameStatus;
        private set => _gameState.GameStatus = value;
    }

    private ((int min, int max) X, (int min, int max) Y)? WinGridRange { get; set; }
    private readonly HashSet<Coordinate> _emptyPositions = [];
    private static readonly Random Random = new();


    public TicTacToeBrain(Config config, bool isOngoingGame = false, string? gameStateJson = null)
    {
        if (isOngoingGame && gameStateJson != null)
        {
            SetGameState(gameStateJson);
        }
        else
        {
            _gameState = new GameState(
                CreateEmptyGameBoard(config),
                config
            );
        }

        InitEmptyPositions(isOngoingGame);
        if (IsGridEnabled()) InitGrid(isOngoingGame);
    }


    private EGamePiece[] CreateEmptyGameBoard(Config config)
    {
        var length = config.BoardSizeWidth * config.BoardSizeHeight;

        return new EGamePiece[length];
    }

    private void InitEmptyPositions(bool isOngoingGame)
    {
        for (var y = 0; y < ColumnYLength; y++)
        {
            for (var x = 0; x < RowXLength; x++)
            {
                if (isOngoingGame && _gameState.GameBoard[GetCoordIndex(x, y)] != EGamePiece.Empty) continue;
                
                _emptyPositions.Add(new Coordinate(x, y));
            }
            
        }
    }

    private void InitGrid(bool isOngoingGame)
    {
        if (isOngoingGame && WinGridCenter != null)
        {
            UpdateGrid(WinGridCenter);
        }
        else
        {
            var x = (RowXLength - 1) / 2;
            var y = (ColumnYLength - 1) / 2;
            UpdateGrid(new Coordinate(x, y));
        }
    }

    private bool UpdateGrid(Coordinate coord)
    {
        WinGridCenter = coord;

        var centerToEdgeDistance = WinGridSize!.Value / 2;
        centerToEdgeDistance -= (centerToEdgeDistance % 2 == 0) ? 1 : 0;
        var xMin = coord.X - centerToEdgeDistance;
        var xMax = coord.X + centerToEdgeDistance;
        var yMin = coord.Y - centerToEdgeDistance;
        var yMax = coord.Y + centerToEdgeDistance;

        var gridOutOfBounds = xMin < 0 || xMax + 1 > RowXLength || yMin < 0 || yMax + 1> ColumnYLength;
        if (gridOutOfBounds) return false;

        WinGridRange = ((xMin, xMax), (yMin, yMax));

        return true;
    }


    public bool ActionPlaceNewPiece(Coordinate coord)
    {
        if (_gameState.GameBoard[GetCoordIndex(coord.X, coord.Y)] != EGamePiece.Empty) return false;

        _gameState.GameBoard[GetCoordIndex(coord.X, coord.Y)] = CurrentPlayer.PlayerGamePiece;
        _emptyPositions.Remove(coord);

        TurnOver();

        return true;
    }

    public bool ActionMoveGrid(Coordinate coord)
    {
        var gridDisabled = WinGridSize == null;
        var moveGridDisabled = MoveGridAfterNTurns == null;
        if (gridDisabled || moveGridDisabled || TurnCount < MoveGridAfterNTurns) return false;

        var xDif = Math.Abs(coord.X - WinGridCenter!.X);
        var yDif = Math.Abs(coord.Y - WinGridCenter.Y);
        if (xDif != 1 && yDif != 1) return false;

        var updateSuccess = UpdateGrid(coord);
        if (!updateSuccess) return false;

        TurnOver();

        return true;
    }

    public bool ActionRemoveExistingPiece(Coordinate coord)
    {
        var movePieceDisabled = MovePieceAfterNTurns == null;
        var notPlayerPiece = _gameState.GameBoard[GetCoordIndex(coord.X,coord.Y)] != CurrentPlayer.PlayerGamePiece;

        if (notPlayerPiece || movePieceDisabled || TurnCount < MovePieceAfterNTurns || TurnCount < 2)
        {
            return false;
        }

        _gameState.GameBoard[GetCoordIndex(coord.X,coord.Y)] = EGamePiece.Empty;
        _emptyPositions.Add(coord);

        return true;
    }

    public void ActionAiTurn()
    {
        var randomIndex = Random.Next(0, _emptyPositions.Count);
        var selectedCoord = _emptyPositions.ElementAt(randomIndex);

        ActionPlaceNewPiece(selectedCoord);
    }


    private bool IsDraw()
    {
        return IsBoardFull();
    }

    private EGameStatus IsWin()
    {
        int minX = 0, maxX = RowXLength; // was RowXLength 
        int minY = 0, maxY = ColumnYLength; // was ColumnYLength

        if (IsGridEnabled() && WinGridRange != null)
        {
            minX = WinGridRange.Value.X.min;
            maxX = WinGridRange.Value.X.max;
            minY = WinGridRange.Value.Y.min;
            maxY = WinGridRange.Value.Y.max;
        }

        List<EGamePiece> winningPieces = [];
        EGamePiece[] pieces = [EGamePiece.X, EGamePiece.O];

        foreach (var targetPiece in pieces)
        {
            if (WinCheckerLoop(minX, maxX, minY, maxY, targetPiece))
            {
                winningPieces.Add(targetPiece);
            }
        }

        var gameStatus = winningPieces.Count switch
        {
            2 => EGameStatus.Draw,
            1 => winningPieces[0] == EGamePiece.X ? EGameStatus.XWin : EGameStatus.OWin,
            0 => EGameStatus.Ongoing,
            _ => EGameStatus.Ongoing
        };

        GameStatus = gameStatus;

        return gameStatus;
    }

    private bool WinCheckerLoop(int minX, int maxX, int minY, int maxY, EGamePiece targetPiece)
    {
        for (var y = minY; y < maxY; y++)
        {
            for (var x = minX; x < maxX; x++)
            {
                if (_gameState.GameBoard[GetCoordIndex(x, y)] != targetPiece) continue;
                
                if (IsVerticalWin(x, y, maxY)) return true;
                var straightInbounds = x + WinCondition - 1 <= maxX;
                if (straightInbounds &&
                    (IsHorizontalWin(x, y) || IsUpDiagonalWin(x, y) || IsDownDiagonalWin(x, y, maxY)))
                {
                    return true;
                }
            }
        }

        return false;
    }


    private bool IsMatchingStraight(int x, int y, int stepX, int stepY)
    {
        var targetX = x;
        var targetY = y;

        for (var i = 0; i < WinCondition - 1; i++)
        {
            targetX += stepX;
            targetY += stepY;

            if (_gameState.GameBoard[GetCoordIndex(x, y)] != _gameState.GameBoard[GetCoordIndex(targetX, targetY)])
            {
                return false;
            }
        }

        return true;
    }

    private bool IsVerticalWin(int x, int y, int maxY)
    {
        var straightInbounds = y + WinCondition - 1 <= maxY;
        return straightInbounds && IsMatchingStraight(x, y, 0, 1);
    }

    private bool IsHorizontalWin(int x, int y)
    {
        return IsMatchingStraight(x, y, 1, 0);
    }

    private bool IsDownDiagonalWin(int x, int y , int maxY)
    {
        var straightInbounds = y + WinCondition - 1 <= maxY;
        return straightInbounds && IsMatchingStraight(x, y, 1, 1);
    }

    private bool IsUpDiagonalWin(int x, int y)
    {
        var straightInbounds = y >= WinCondition - 1;
        return straightInbounds && IsMatchingStraight(x, y, 1, -1);
    }


    private bool IsBoardFull()
    {
        if (GetConfig() is { MovePieceAfterNTurns: null, MoveGridAfterNTurns: null })
        {
            return TurnCount - 1 == RowXLength * ColumnYLength;
        }

        return _emptyPositions.Count == 0;
    }

    public bool IsCoordinateInGrid(int x, int y)
    {
        if (Equals(WinGridRange, null)) return false;

        var minX = WinGridRange.Value.X.min;
        var maxX = WinGridRange.Value.X.max;
        var minY = WinGridRange.Value.Y.min;
        var maxY = WinGridRange.Value.Y.max;


        return (x >= minX && x <= maxX) && (y >= minY && y <= maxY);
    }

    public bool IsMovePiecesEnabled()
    {
        return MovePieceAfterNTurns != null;
    }
    
    public bool CanMovePiece()
    {
        return TurnCount > MovePieceAfterNTurns;
    }

    public bool IsGridEnabled()
    {
        return WinGridSize != null;
    }

    public bool IsMoveGridEnabled()
    {
        return MoveGridAfterNTurns != null;
    }
    
    public bool CanMoveGrid()
    {
        return TurnCount > MoveGridAfterNTurns;
    }

    public void AddPlayer(Player player, int index)
    {
        Players[index] = player;
    }
    
    public void AddPlayers(Player[] players)
    {
        for (var i = 0; i < players.Length; i++)
        {
            Players[i] = players[i];
        }
    }

    private void TurnOver()
    {
        TurnCount += 1;
        var otherPlayer = CurrentPlayer.Id == Players[0].Id ? Players[1] : Players[0];
        CurrentPlayer = otherPlayer;
    }


    private EGamePiece[] GetBoard()
    {
        // REMARK: Make a copy of board instead of giving away array reference
        var length = _gameState.GameBoard.Length;
        var copyOfBoard = new EGamePiece[length];
        for (var x = 0; x < length; x++)
        {
            copyOfBoard[x] = _gameState.GameBoard[x];
        }

        return copyOfBoard;
    }

    private Player GetPlayerByPiece(EGamePiece targetPiece)
    {
        Player targetPlayer = null!;

        foreach (var player in Players)
        {
            if (player.PlayerGamePiece == targetPiece) targetPlayer = player;
        }

        return targetPlayer;
    }

    public Player GetWinner(EGameStatus eGameStatus)
    {
        return eGameStatus switch
        {
            EGameStatus.XWin => GetPlayerByPiece(EGamePiece.X),
            EGameStatus.OWin => GetPlayerByPiece(EGamePiece.O),
            _ => new Player()
        };
    }
    
    public EGameStatus GetGameStatus()
    {
        if (IsDraw())
        {
            return EGameStatus.Draw;
        }
        
        var gameStatus = IsWin() switch
        {
            EGameStatus.Draw => EGameStatus.Draw,
            EGameStatus.XWin => EGameStatus.XWin,
            EGameStatus.OWin => EGameStatus.OWin,
            _ => EGameStatus.Ongoing
        };

        _gameState.GameStatus = gameStatus;

        return gameStatus;
    }
    

    public int GetCoordIndex(int x, int y)
    {
        return x + y * ColumnYLength;
    }

    public GameState GetGameState()
    {
        return _gameState;
    }

    public string GetGameStateJson()
    {
        return _gameState.ToString();
    }

    public string GetConfigName()
    {
        return _gameState.Config.ConfigName;
    }

    private Config GetConfig()
    {
        return _gameState.Config;
    }

    public void SetGameState(string existingGameState)
    {
        _gameState = System.Text.Json.JsonSerializer.Deserialize<GameState>(existingGameState)!;
    }
    
    public string WinGridRangeToString()
    {
        return WinGridRange == null ? "WinGridRange is NULL!" : 
            $"X({WinGridRange.Value.Item1.Item1 + 1}, {WinGridRange.Value.Item1.Item2 + 1})" + ' ' +
            $"Y({WinGridRange.Value.Item2.Item1 + 1}, {WinGridRange.Value.Item2.Item2 + 1})";
    }
    
    public string WinGridCenterPosToString()
    {
        return WinGridCenter == null ? "WinGridCenter is NULL!" : $"({WinGridCenter?.X + 1}, {WinGridCenter?.Y + 1})";
    }
}