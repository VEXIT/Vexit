/*************************************************************
 * 
 *  Copyright    :  © VEXIT ® 2025, www.vexit.com, Tomorrow is today...®
 *  Author       :  Vex Tatarevic
 *  Date Created :  2025-11-25
 *  Date Updated : 2025-12-01 - Vex | Added GetFullPath method
 *  
 *************************************************************/

namespace Vexit.Common.Utils;

/// <summary>
/// Contains helper methods for path manipulation and conversion.
/// </summary>
public static class PathUtil
{
    /// <summary>
    /// Converts Windows paths to unix format (C:\path\to\file → /c/path/to/file). <br/>
    /// At VEXIT we only support bash-enabled terminals, so all paths should be in bash format. <br/>
    /// <strong>Example:</strong> <br/>
    /// - C:\path\to\file → /c/path/to/file <br/>
    /// - C:\path\to\file.txt → /c/path/to/file.txt <br/>
    /// - C:\path\to\file.txt.gz → /c/path/to/file.txt.gz 
    /// </summary>
    /// <param name="path">The Windows path to convert</param>
    /// <returns>Unix-compatible path format</returns>
    public static string ToUnixFormat(string path)
    {
        if (string.IsNullOrEmpty(path))
            return path;

        // Replace backslashes with forward slashes
        var unixFormatedPath = path.Replace('\\', '/');

        // Convert Windows drive letter to unix format (C: → /c)
        if (unixFormatedPath.Length >= 2 && char.IsLetter(unixFormatedPath[0]) && unixFormatedPath[1] == ':')
        {
            unixFormatedPath = $"/{char.ToLowerInvariant(unixFormatedPath[0])}{unixFormatedPath.Substring(2)}";
        }

        return unixFormatedPath;
    }

    /// <summary>
    /// Gets the full path and converts it to Unix format for VEXIT compatibility.
    /// </summary>
    /// <param name="path">The path to normalize</param>
    /// <returns>Full path in Unix format</returns>
    public static string ToFullPathUnix(string path)
    {
        return ToUnixFormat(Path.GetFullPath(path));
    }

    public static string ToCurrentOsFormat(string pathInUnixFormat)
    {
        return Path.GetFullPath(pathInUnixFormat);
    }

    /// <summary>
    /// Expands a leading '~' to the current user's home directory.
    /// <br/>
    /// e.g. ~/.vexit => /c/Users/Admin/.vexit
    /// </summary>
    /// <param name="path">Path that may start with '~'.</param>
    /// <returns>Path with '~' expanded to user home.</returns>
    public static string ExpandHomePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return path;

        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (path == "~")
            return home;

        if (path.StartsWith("~/", StringComparison.Ordinal) || path.StartsWith("~\\", StringComparison.Ordinal))
            return Path.Combine(home, path[2..]);

        return path;
    }

    /// <summary>
    /// Gets the last path segment from a path with either '/' or '\' separators.
    /// <br/>
    /// e.g. /c/dev/MyProj/MyProj.csproj => MyProj.csproj
    /// </summary>
    /// <param name="path">Input path.</param>
    /// <returns>Last segment or null if empty.</returns>
    public static string? GetLastPathSegment(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;

        var normalized = path.Replace('\\', '/').TrimEnd('/');
        if (string.IsNullOrWhiteSpace(normalized))
            return null;

        return normalized.Split('/').LastOrDefault();
    }
}

