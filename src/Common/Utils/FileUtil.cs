/*************************************************************
 *
 *  Copyright    :  © VEXIT ® 2026, www.vexit.com, Tomorrow is today...®
 *  Author       :  Vex Tatarevic
 *  Date Created :  2026-08-18
 *  Date Updated :
 *
 *************************************************************/

namespace Vexit.Common.Utils;

/// <summary>
/// Directory and file helpers that accept paths in Windows or Unix/MSYS format.<br />
/// We need it for convenience if we uniformly want to support displaying in unix format and not have to convert manually ToCurrentOsFormat at all the callsites. <br />
/// Converts with <see cref="PathUtil.ToCurrentOsFormat"/> at the OS edge so call sites do not have to.
/// </summary>
public static class FileUtil
{
    /// <summary>
    /// <see cref="Directory.Exists(string)"/> after <see cref="PathUtil.ToCurrentOsFormat"/>.
    /// </summary>
    public static bool DirectoryExists(string path) =>
        Directory.Exists(PathUtil.ToCurrentOsFormat(path));

    /// <summary>
    /// <see cref="File.Exists(string)"/> after <see cref="PathUtil.ToCurrentOsFormat"/>.
    /// </summary>
    public static bool FileExists(string path) =>
        File.Exists(PathUtil.ToCurrentOsFormat(path));

    /// <summary>
    /// True when the path exists as a directory or a file.
    /// </summary>
    public static bool Exists(string path)
    {
        var osPath = PathUtil.ToCurrentOsFormat(path);
        return Directory.Exists(osPath) || File.Exists(osPath);
    }

    /// <summary>
    /// <see cref="Directory.CreateDirectory(string)"/> after <see cref="PathUtil.ToCurrentOsFormat"/>.
    /// </summary>
    public static DirectoryInfo CreateDirectory(string path) =>
        Directory.CreateDirectory(PathUtil.ToCurrentOsFormat(path));

    /// <summary>
    /// <see cref="Directory.Move(string, string)"/> after <see cref="PathUtil.ToCurrentOsFormat"/> on both paths.
    /// </summary>
    public static void DirectoryMove(string sourcePath, string destinationPath) =>
        Directory.Move(
            PathUtil.ToCurrentOsFormat(sourcePath),
            PathUtil.ToCurrentOsFormat(destinationPath));

    /// <summary>
    /// <see cref="Directory.Delete(string, bool)"/> after <see cref="PathUtil.ToCurrentOsFormat"/>.
    /// </summary>
    public static void DirectoryDelete(string path, bool recursive = false) =>
        Directory.Delete(PathUtil.ToCurrentOsFormat(path), recursive);

    /// <summary>
    /// <see cref="File.Delete(string)"/> after <see cref="PathUtil.ToCurrentOsFormat"/>.
    /// </summary>
    public static void FileDelete(string path) =>
        File.Delete(PathUtil.ToCurrentOsFormat(path));

    /// <summary>
    /// True when the path is an existing empty directory.
    /// </summary>
    public static bool IsDirectoryEmpty(string path)
    {
        var osPath = PathUtil.ToCurrentOsFormat(path);
        return Directory.Exists(osPath) && !Directory.EnumerateFileSystemEntries(osPath).Any();
    }
}
