/*************************************************************
 * 
 *  Copyright    :  © VEXIT ® 2025, www.vexit.com, Tomorrow is today...®
 *  Author       :  Vex Tatarevic
 *  Date Created :  2025-11-25
 *  Date Updated : 2025-12-01 - Vex | Added GetFullPath method
 *                 2026-07-13 - Vex | ToCurrentOsFormat converts MSYS /c/ paths on Windows
 *                 2026-08-18 | Vex | Unix Combine / GetDirectoryName (file IO lives in FileUtil)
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

    /// <summary>
    /// Converts a bash/Unix path to the current OS full path. <br/>
    /// On Windows, MSYS/Git Bash paths like <c>/c/_vexit/ai</c> become <c>C:\_vexit\ai</c>. <br/>
    /// Expands a leading <c>~</c> before conversion.
    /// </summary>
    /// <param name="path">Path in Unix/MSYS or native format.</param>
    /// <returns>Full path for the current OS.</returns>
    public static string ToCurrentOsFormat(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return path;

        path = ExpandHomePath(path.Trim());

        if (OperatingSystem.IsWindows())
            path = ConvertUnixPathToWindows(path);

        return Path.GetFullPath(path);
    }

    /// <summary>
    /// <see cref="Path.Combine(string, string)"/> after converting the base to OS form.<br />
    /// Returns Unix (e.g. base <c>/c/dev/my-repo</c> + <c>.git</c> → <c>/c/dev/my-repo/.git</c>).
    /// </summary>
    public static string Combine(string unixBasePath, string relativeSegment) =>
        ToUnixFormat(Path.Combine(ToCurrentOsFormat(unixBasePath), relativeSegment));

    /// <summary>
    /// <see cref="Path.GetDirectoryName(string)"/> after <see cref="ToCurrentOsFormat"/>.<br />
    /// Returns Unix, or empty when there is no parent.
    /// </summary>
    public static string GetDirectoryName(string unixPath)
    {
        var parent = Path.GetDirectoryName(ToCurrentOsFormat(unixPath));
        return string.IsNullOrEmpty(parent) ? string.Empty : ToUnixFormat(parent);
    }

    /// <summary>
    /// Converts Unix-style drive paths (<c>/c/...</c>) to Windows drive paths (<c>C:\...</c>).<br />
    /// Common when users enter paths from Git Bash, MSYS, or other bash terminals on Windows.
    /// </summary>
    private static string ConvertUnixPathToWindows(string path)
    {
        var normalized = path.Replace('\\', '/');

        if (normalized.Length >= 3
            && normalized[0] == '/'
            && char.IsLetter(normalized[1])
            && normalized[2] == '/')
        {
            var drive = char.ToUpperInvariant(normalized[1]);
            var rest = normalized[3..].Replace('/', Path.DirectorySeparatorChar);
            return $"{drive}:{Path.DirectorySeparatorChar}{rest}";
        }

        if (normalized.Length == 2 && normalized[0] == '/' && char.IsLetter(normalized[1]))
            return $"{char.ToUpperInvariant(normalized[1])}:{Path.DirectorySeparatorChar}";

        return path;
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

