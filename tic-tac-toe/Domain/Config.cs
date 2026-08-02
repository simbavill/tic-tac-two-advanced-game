using System.ComponentModel.DataAnnotations;
using Attributes;

namespace Domain;

public class Config : BaseEntity
{
    [MaxLength(128)] public string ConfigName { get; set; } = null!;
    [MaxLength(128)] public string? UserName { get; set; }
    
    [Range(3, 100)] public int BoardSizeWidth { get; set; }
    [Range(3, 100)] public int BoardSizeHeight { get; set; }
    [Range(3, 100)] public int WinCondition { get; set; }
    

    // ----------------- TIC-TAC-2 SPECIFIC -----------------
    // TicTac2 - WinGridSize at max should be BoardSize - 1 && can only be odd number (square requirement)

    [Range(3, 99)] [OddNumbers] public int? WinGridSize { get; set; } = null;
    [Range(0, 1000)] public int? MovePieceAfterNTurns { get; set; } = null;
    [Range(0, 1000)] public int? MoveGridAfterNTurns { get; set; } = null;

    public ICollection<Game>? Games { get; set; }

    public override string ToString()
    {
        return $"Board {BoardSizeWidth}x{BoardSizeHeight}, " +
               $"Pieces in a straight to win: {WinCondition}";
    }
}