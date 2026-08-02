using System.Text.RegularExpressions;
using ConsoleUI;
using Domain;
using SH = Helpers.StringHelpers;

namespace Helpers;

public static class InputHelpers
{
    private static readonly Func<string, bool> CoordsReq = (c => Regex.IsMatch(c, @"^\d{1,2}([.,])\d{1,2}$"));
    public static readonly Func<string, bool> YesNoReq = input => input is SH.YesShortcut or "N";
    public static readonly Func<int, bool> StartingPlayerReq = input => input is 1 or 2;

    public static readonly Func<string, bool> TypeReq = playerType => playerType is SH.ShortcutAi or SH.ShortcutHuman;
    public static readonly Func<string, bool> LengthReq32 = name => name.Length is >= 1 and <= 32;
    public static readonly Func<int, bool> BoardSizeReq = size => size is >= 3 and <= 100;
    public static readonly Func<int, bool> WinGridOddSizeReq = size => size % 2 != 0;
    public static readonly Func<int, bool> MoveReq = turns => turns is >= 0 and <= 1000;
    public static readonly Func<string, bool> ConfigNameReq = name => (name.Length is >= 1 and <= 32) 
                                                                      && !string.IsNullOrWhiteSpace(name);


    
    public static T PromptAndValidateInput<T>(
        string? prompt = null,
        T? defaultValue = default,
        Func<T, bool>? funcRequirement = null,
        bool isCaseSensitive = false
    ) where T : IComparable<T>
    {
        while (true)
        {
            Console.Write(prompt);

            var userInputString = Console.ReadLine()?.Trim();
            if (!isCaseSensitive) userInputString = userInputString?.ToUpper();

            if (string.IsNullOrWhiteSpace(userInputString))
            {
                if (defaultValue != null) return defaultValue;
                
                Visualizer.WriteLineColored(SH.ErrorIncorrectInput + userInputString, ConsoleColor.Red);
                
                continue;
            }

            try
            {
                object parsedInput;

                var targetType = typeof(T);
                if (targetType == typeof(int))
                {
                    parsedInput = int.Parse(userInputString);
                }
                else if (targetType == typeof(bool))
                {
                    parsedInput = bool.Parse(userInputString);
                }
                else
                {
                    parsedInput = userInputString;
                }

                var castedInput = (T)parsedInput;
                if (funcRequirement == null || funcRequirement(castedInput))
                {
                    return castedInput;
                }

                Visualizer.WriteLineColored(SH.ErrorIncorrectInput + userInputString, ConsoleColor.Red);
            }
            catch
            {
                Visualizer.WriteLineColored(SH.ErrorIncorrectInput + userInputString, ConsoleColor.Red);
            }
        }
    }
    
    
    public static Coordinate PromptAndValidateCoordinates(int rowXLength, int columnYLength)
    {
        var validCoords = false;
        var x = 0;
        var y = 0;
        
        do
        {
            var userInputString = PromptAndValidateInput(SH.PromptCoords, null, CoordsReq);
            var separator = userInputString.Contains(',') ? ',' : '.';
            var inputSplit = userInputString.Split(separator);
            var stringCoordX = inputSplit[0];
            var stringCoordY = inputSplit[1];
            
            if (int.TryParse(stringCoordX, out x) && x - 1 >= 0 && x - 1 < rowXLength 
                && int.TryParse(stringCoordY, out y) && y - 1 >= 0 && y - 1 < columnYLength)
            {
                validCoords = true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(SH.ErrorIncorrectInput + userInputString);

                Console.ResetColor();
            }
            
        } while (!validCoords);

        return new Coordinate(x - 1, y - 1);
    }
    
}