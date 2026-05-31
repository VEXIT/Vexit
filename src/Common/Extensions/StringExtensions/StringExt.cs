/************************************************
 *
 * Copyright:	    © 2025 VEXIT ®, www.vexit.com, Tomorrow is today...
 * Author:          Vex Tatarevic
 * Date Created:    2026-05-02 - Initial creation for string extensions
 * Date Updated:    2026-05-17 | Vex | Added ToUnixLineEndings extension method to normalize line endings to Unix standards LF (\n)
 *
 ************************************************/


using Vexit.Common.Utils;

namespace Vexit.Common.Extensions.StringExtensions;

public static class StringExt
{
        /// <summary>
        /// Convert text in Pascal case to Kebab case ( - dash separator)
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string ToKebabCase(this string text)
                => StringUtil.ToKebabCase(text);

        /// <summary>
        /// Convert text in Pascal case to Camel case (first word starting with lower case character)
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string ToCamelCase(this string text)
                => StringUtil.ToCamelCase(text);

        /// <summary>
        /// Convert text in Pascal case to Snake case ( _ underscore separator)
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string ToSnakeCase(this string text)
                => StringUtil.ToSnakeCase(text);

        /// <summary>
        /// Convert text in Pascal case to sentence (words separated by spaces with first word starting with capital letter).
        /// Example: TwoWords => Two words
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string ToSentenceCase(this string text)
                => StringUtil.ToSentenceCase(text);


        /// <summary>
        /// Normalizes cross-platform line endings to Unix standards LF (\n) by removing carriage returns (\r) typically found in Windows environments.
        /// </summary>
        public static string ToUnixLineEndings(this string? input)
        {
                if (input == null) return string.Empty;

                return input.Replace("\r\n", "\n").Replace("\r", "\n").Trim();   
        }
}