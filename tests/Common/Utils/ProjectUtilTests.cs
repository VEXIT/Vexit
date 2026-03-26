using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;
using Vexit.Common.Utils;

namespace Vexit.Tests.Common.Utils;

public class ProjectUtilTests
{
    [Fact]
    public void GetVersion_ShouldReturnVersionLikeStringOrUnknown()
    {
        // Act - caller is this test assembly; version comes from Vexit.Tests.csproj
        var result = ProjectUtil.GetVersion();

        // Assert - either "major.minor.build" (e.g. 1.0.0) or "unknown"
        result.Should().NotBeNullOrEmpty();
        (result == "unknown" || Regex.IsMatch(result, @"^\d+\.\d+\.\d+$"))
            .Should().BeTrue($"GetVersion() should return a version pattern or 'unknown', but was '{result}'");
    }
}
