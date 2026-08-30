using FluentAssertions;
using Vexit.Common.Utils;
using Xunit;

namespace Vexit.Tests.Common.Utils;

public class PathUtilTests
{
    [Theory]
    [InlineData(@"C:\dev\my-repo", "/c/dev/my-repo")]
    [InlineData(@"D:\projects\sample-app", "/d/projects/sample-app")]
    public void ToUnixFormat_WindowsPath_ReturnsUnixFormat(string windowsPath, string expectedUnixPath)
    {
        PathUtil.ToUnixFormat(windowsPath).Should().Be(expectedUnixPath);
    }

    [Theory]
    [InlineData("/c/dev/my-repo", @"C:\dev\my-repo")]
    [InlineData("/d/projects/sample-app", @"D:\projects\sample-app")]
    [InlineData("/c", @"C:\")]
    public void ToCurrentOsFormat_UnixPath_OnWindows_ReturnsWindowsFullPath(string unixPath, string expectedWindowsPath)
    {
        if (!OperatingSystem.IsWindows())
            return;

        PathUtil.ToCurrentOsFormat(unixPath).Should().Be(expectedWindowsPath);
    }

    [Theory]
    [InlineData("/c/dev/my-repo", @"C:\c\dev\my-repo")]
    public void ToCurrentOsFormat_UnixPath_OnWindows_DoesNotDoubleDriveLetter(string unixPath, string incorrectWindowsPath)
    {
        if (!OperatingSystem.IsWindows())
            return;

        PathUtil.ToCurrentOsFormat(unixPath).Should().NotBe(incorrectWindowsPath);
    }

    [Theory]
    [InlineData(@"C:\dev\my-repo")]
    [InlineData(@"C:\projects\sample-app\nested")]
    public void ToCurrentOsFormat_WindowsPath_OnWindows_PreservesNativePath(string windowsPath)
    {
        if (!OperatingSystem.IsWindows())
            return;

        PathUtil.ToCurrentOsFormat(windowsPath).Should().Be(Path.GetFullPath(windowsPath));
    }

    [Theory]
    [InlineData(@"C:\dev\my-repo")]
    [InlineData(@"D:\projects\sample-app")]
    public void ToCurrentOsFormat_RoundTripsWithToUnixFormat_OnWindows(string windowsPath)
    {
        if (!OperatingSystem.IsWindows())
            return;

        var unix = PathUtil.ToUnixFormat(windowsPath);
        var back = PathUtil.ToCurrentOsFormat(unix);

        back.Should().Be(Path.GetFullPath(windowsPath));
    }
}
