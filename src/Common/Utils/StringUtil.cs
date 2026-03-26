

/*****************************************
 * 
 *  Copyright        :  © VEXIT® 2019, www.vexit.com
 *  Author           :  Vex Tatarevic
 *  Date Created     :  2019-02-07
 *  
 *  Description      :  Contains helper methods for changing string into different cases
 * 
 *****************************************/


using System.Text.RegularExpressions;

namespace Vexit.Common.Utils;

/// <summary>
/// Contains helper methods for changing string into different cases
/// </summary>
public static class StringUtil
{

    private static readonly string newLine = $"{Environment.NewLine}";

    /// <summary>
    ///  Replace all occurences of new line to html line break tag <br>
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static string ToHtml(this string str)
    {
        return str.Replace(newLine, "<br>");
    }

    /// <summary>
    ///     Convert text in Pascal case to sentence (words separated by spaces with first word starting with capital letter).
    ///     Example: TwoWords => Two words
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static string ToSentenceCase(this string str)
    {
        return Regex.Replace(str, "[a-z][A-Z]", m => $"{m.Value[0]} {char.ToLower(m.Value[1])}");
    }


    public static string ToPlural(string singularString, string pluralString) { return pluralString ?? $"{singularString}s"; }

    public static string ToPluralKebabCase(string singularString, string pluralString)
    {
        var text = ToPlural(singularString, pluralString);
        return ToKebabCase(text);
    }

    public static string ToPluralCamelCase(string singularString, string pluralString)
    {
        var text = ToPlural(singularString, pluralString);
        return ToCamelCase(text);
    }

    /// <summary>
    ///  Convert text in Pascal case to Camel case (first word starting with lower case character)
    /// </summary>
    public static string ToCamelCase(string text) { return $"{char.ToLowerInvariant(text[0])}{text.Substring(1)}"; }

    /// <summary>
    ///  Convert text in Pascal case to Kebab case ( - dash separator)
    /// </summary>
    public static string ToKebabCase(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        return Regex.Replace(
            text,
            "(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])",
            "-$1",
            RegexOptions.Compiled)
            .Trim()
            .ToLower();
    }

    /// <summary>
    ///   Convert text in Pascal case to Snake case ( _ underscore separator)
    /// </summary>
    public static string ToSnakeCase(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        return Regex.Replace(
            text,
            "(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])",
            "_$1",
            RegexOptions.Compiled)
            .Trim()
            .ToLower();
    }

    /// <summary>
    ///  Replaces only first occurence of string in text with replacementString
    /// </summary>
    public static string ReplaceFirstOccurrence(string text, string stringToFind, string replacementString)
    {
        var index = text.IndexOf(stringToFind);
        string result = text.Remove(index, stringToFind.Length).Insert(index, replacementString);
        return result;
    }



}
