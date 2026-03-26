/*************************************************************
 *
 *  Copyright    : © VEXIT ® 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2025-06-20 - Created generic .NET project/assembly utility methods
 *  Date Updated : 2026-03-13 | Vex | Added GetBasePath method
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
    /// Returns the base directory of the running application (entry assembly location).
    /// </summary>
    /// <exception cref="InvalidOperationException">Entry assembly or its directory could not be determined.</exception>
    public static string GetBasePath()
    {
        var assembly = Assembly.GetEntryAssembly();
        if (assembly?.Location == null)
            throw new InvalidOperationException("Entry assembly path not found.");
        var baseDir = Path.GetDirectoryName(assembly.Location);
        if (string.IsNullOrEmpty(baseDir))
            throw new InvalidOperationException("Entry assembly directory not found.");
        return baseDir;
    }
}
