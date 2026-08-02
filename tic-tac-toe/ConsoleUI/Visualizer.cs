using System.Text;
using Domain;
using GameBrain;

namespace ConsoleUI;

public static class Visualizer
{
    public const string DividerStr = "-----------------------------------------------------------------";
    private const string EmptySpace4X = "    ";
    private const string EmptySpace5X = "     ";
    private const string DrawMessage = DividerStr + "\nGAME OVER! The game ended in a DRAW!\n"  + DividerStr;
    private const string WinMessageBase = $"\nGAME OVER! Congratulations for the WIN \nPlayer ";

    
    public static void DrawOngoingGameUi(TicTacToeBrain gameInstance)
    {
        ClearConsole();
        
        DrawGameInfo(gameInstance);
        DrawGameBoard(gameInstance);
        WriteLineColored($"Current Player: {gameInstance.CurrentPlayer}", ConsoleColor.DarkGreen);
        
        if (gameInstance.CurrentPlayer.PlayerType == EPlayerType.Ai)
        {
            WriteLineColored("\n AI is thinking... ", ConsoleColor.DarkBlue);
            Thread.Sleep(500);
        }

    }
    
    public static void DrawFinishedGameUi(TicTacToeBrain gameInstance, EGameStatus eGameStatus)
    {
        ClearConsole();
        WriteLineColored($"GAME: {gameInstance.GetConfigName()}");
        WriteLineColored($"PLAYERS: {gameInstance.Players[0]} vs {gameInstance.Players[1]}");

        DrawGameBoard(gameInstance);

        if (eGameStatus == EGameStatus.Draw)
        {
            WriteLineColored(DrawMessage, ConsoleColor.Magenta);
        }
        else
        {
            var winMessage = DividerStr + WinMessageBase + gameInstance.GetWinner(eGameStatus) + "\n" + DividerStr;
            WriteLineColored(winMessage, ConsoleColor.Magenta);
        }

        Console.WriteLine();
    }

    private static void DrawGameInfo(TicTacToeBrain gameInstance)
    {
        WriteLineColored($"GAME: {gameInstance.GetConfigName()}");
        WriteLineColored($"TurnCount: {gameInstance.TurnCount}");
        WriteLineColored($"Current Player: {gameInstance.CurrentPlayer}", ConsoleColor.DarkGreen);

        if (gameInstance.WinGridCenter != null)
        {
            // WriteLineColored("///DEV MODE///", ConsoleColor.Red);
            // WriteLineColored($"Grid center: {gameInstance.WinGridCenterPosToString()}", ConsoleColor.Red);
            // WriteLineColored($"Grid range: {gameInstance.WinGridRangeToString()}", ConsoleColor.Red);
        }
        
    }

    private static void DrawGameBoard(TicTacToeBrain gameInstance)
    {
        DrawRowXCoordinates(gameInstance.RowXLength);

        for (var y = 0; y < gameInstance.ColumnYLength; y++)
        {
            
            // MAIN LINES
            DrawColumnYCoordinate(y);
            Console.Write(" ");
            
            for (var x = 0; x < gameInstance.RowXLength; x++)
            {
                var piece = GamePieceToString(gameInstance.GameBoard[gameInstance.GetCoordIndex(x, y)]);
                if (gameInstance.IsGridEnabled() && gameInstance.IsCoordinateInGrid(x, y))
                {
                    WriteColored($" {piece} ", default, ConsoleColor.DarkGreen);
                }
                else
                {
                    Console.Write($" {piece} ");
                }

                var isNotLastRow = x != gameInstance.RowXLength - 1;
                if (isNotLastRow) Console.Write('|'); 
            }

            Console.Write(" ");
            DrawColumnYCoordinate(y);
            Console.WriteLine();
            
            var isLastColumn = y == gameInstance.ColumnYLength - 1;
            if (isLastColumn) continue;
            
            // SEPARATOR LINES
            WriteColoredCoordinates(EmptySpace4X);
            Console.Write(" ");
            
            for (var x = 0; x < gameInstance.RowXLength; x++)
            {
                var isLastRow = x == gameInstance.RowXLength - 1;
                
                Console.Write(isLastRow ? "--- " : "---+");
                WriteColoredCoordinates(isLastRow ? EmptySpace4X : "");
            }
            Console.WriteLine();
            
        }
        DrawRowXCoordinates(gameInstance.RowXLength);
        Console.WriteLine();
    }

    private static void DrawRowXCoordinates(int rowLength)
    {
        var stringBuilder = new StringBuilder();
        
        stringBuilder.Append(EmptySpace5X);
        for (var x = 0; x < rowLength; x++)
        {
            stringBuilder.Append(x < 8 ? ($" {x + 1}  ") : ($" {x + 1} "));
        }
        
        stringBuilder.Append(EmptySpace4X);
        if (rowLength >= 10)
        {
            stringBuilder.Append(' ');
        } 
        stringBuilder.AppendLine();
        
        WriteColoredCoordinates(stringBuilder.ToString());
    }

    private static void DrawColumnYCoordinate(int y)
    {
        WriteColoredCoordinates(y < 9 ? ($" {y + 1}  ") : ($" {y + 1} "));
    }

    private static string GamePieceToString(EGamePiece piece)
    {
        return piece switch
        {
            EGamePiece.X => "X",
            EGamePiece.O => "O",
            _ => " "
        };
    }
    
    public static void WriteColored(string text, ConsoleColor fg = ConsoleColor.White,
        ConsoleColor bg = ConsoleColor.Black)
    {
        WriteColoredInternal(text, fg, bg, false);
    }

    public static void WriteLineColored(string text, ConsoleColor fg = ConsoleColor.White,
        ConsoleColor bg = ConsoleColor.Black)
    {
        WriteColoredInternal(text, fg, bg, true);
    }

    private static void WriteColoredCoordinates(string text)
    {
        WriteColoredInternal(text, ConsoleColor.Black , ConsoleColor.Gray, false);
    }
    
    private static void WriteColoredInternal(string text, ConsoleColor fg, ConsoleColor bg, bool appendNewLine)
    {
        Console.ForegroundColor = fg;
        Console.BackgroundColor = bg;

        if (appendNewLine)
        {
            Console.WriteLine(text);
        }
        else
        {
            Console.Write(text);
        }

        Console.ResetColor();
    }

    public static void ClearConsole(bool softClearDevMode = false)
    {
        // REMARK: Console.Clear() only "jumps you forward", you can still scroll upwards to see last stuff!
        Console.Clear();
        if (softClearDevMode) return;

        // REMARK This helps to actually clear the entire console
        Console.WriteLine("\x1b[3J");
    }
}