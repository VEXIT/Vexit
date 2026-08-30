/*************************************************************
 *
 *  Copyright    : © VEXIT ® 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2025-06-20 - Created generic .NET project/assembly utility methods
 *  Date Updated : 2026-03-13 | Vex | Added GetBasePath method
 *                 2026-06-16 | Vex | Updated GetBasePath method - prefer entry assembly directory, fallback to AppContext.BaseDirectory, then Directory.GetCurrentDirectory()
 *
 *************************************************************/

using System.Reflection;

namespace Vexit.Common.Utils;

/// <summary>
/// Generic .NET project/assembly utility methods.
/// </summary>
public static class ProjectUtil
{
    /// <summary>
    /// Returns the version that is recorded inside the .csproj of the assembly that called this method.
    /// </summary>
    /// <returns>Version string (e.g. 1.0.0) or "unknown" if not set.</returns>
    public static string GetVersion()
    {
        var targetAssembly = Assembly.GetCallingAssembly();
        var version = targetAssembly.GetName().Version;
        return version != null ? $"{version.Major}.{version.Minor}.{version.Build}" : "unknown";
    }

    /// <summary>
    /// Returns the base directory of the running application.<br />
    /// Prefers the entry assembly directory; falls back to <see cref="AppContext.BaseDirectory"/> then
    /// <see cref="Directory.GetCurrentDirectory"/> when <c>Assembly.Location</c> is empty (EF migration bundles, single-file apps).
    /// </summary>
    /// <exception cref="InvalidOperationException">Application base directory could not be determined.</exception>
    public static string GetBasePath()
    {
        var location = Assembly.GetEntryAssembly()?.Location;
        if (!string.IsNullOrEmpty(location))
        {
            var entryDir = Path.GetDirectoryName(location);
            if (!string.IsNullOrEmpty(entryDir))
                return entryDir;
        }

        var baseDirectory = AppContext.BaseDirectory;
        if (!string.IsNullOrEmpty(baseDirectory))
            return Path.GetFullPath(baseDirectory);

        var cwd = Directory.GetCurrentDirectory();
        if (!string.IsNullOrEmpty(cwd))
            return cwd;

        throw new InvalidOperationException("Application base directory could not be determined.");
    }
}
