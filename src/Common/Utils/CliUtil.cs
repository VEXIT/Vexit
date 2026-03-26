/*************************************************************
 * 
 *  Copyright    : © VEXIT 2025, www.vexit.com  
 *  Author       : Vex Tatarevic
 *  Date Created : 2025-06-20 
 *  Date Updated : 
 *  
 ************************************************************/


using System.Text;

namespace Vexit.Common.Utils;

/// <summary>
/// Command line interface utility methods
/// </summary>
public static class CliUtil
{
    public static void WriteSuccess(string message)
    {
        WriteLn(message, ConsoleColor.DarkGreen);
    }
    public static void WriteError(string message)
    {
        WriteLn(message, ConsoleColor.Red);
    }
    public static void WriteWarning(string message)
    {
        WriteLn(message, ConsoleColor.Yellow);
    }
    public static void WriteInfo(string message)
    {
        WriteLn(message, ConsoleColor.Blue);
    }

    public static void WriteLn(string text, ConsoleColor color) { Write(text, color, true); }
    public static void WriteLn(string text) { Console.WriteLine(text); }
    public static void Write(string text, ConsoleColor color, bool newLine = false)
    {
        Console.ForegroundColor = color;
        var sb = new StringBuilder(text);
        if (newLine)
        {
            sb.Append("\n");
        }
        Console.Write(sb.ToString());
        Console.ResetColor();
    }
    public static void Write(string text) { Console.Write(text); }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="color"></param>
    /// <param name="masked">
    /// If set to true, masks user input with asterisk so that it's not visible on the screen. <br />
    /// Can be used for password input, or other sensitive data input.</param>
    /// <returns></returns>
    public static string ReadLn(ConsoleColor? color = null, bool masked = false)
    {
        var input = new StringBuilder();
        while (true)
        {
            var keyInfo = Console.ReadKey(intercept: true);
            var key = keyInfo.Key;

            if (key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            else if (key == ConsoleKey.Backspace && input.Length > 0)
            {
                input.Remove(input.Length - 1, 1);
                Console.Write("\b \b");
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                char character = keyInfo.KeyChar;
                input.Append(character);

                // Determine what character to display on screen
                char displayChar = masked ? '*' : character;

                // Handle coloring
                if (color.HasValue)
                {
                    var originalColor = Console.ForegroundColor;
                    Console.ForegroundColor = color.Value;
                    Console.Write(displayChar);
                    Console.ForegroundColor = originalColor;
                }
                else
                {
                    Console.Write(displayChar);
                }
            }
        }
        return input.ToString();
    }

    /// <summary>
    ///  Read multi line input
    /// </summary>
    /// <returns></returns>
    public static string ReadLnMulti()
    {
        var lines = new List<string>();
        string? line;
        while ((line = Console.ReadLine()) != null)
        {
            lines.Add(line);
        }
        return string.Join(Environment.NewLine, lines);
    }
}
