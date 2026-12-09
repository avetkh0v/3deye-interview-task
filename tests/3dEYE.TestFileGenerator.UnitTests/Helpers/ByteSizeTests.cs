using _3dEYE.TestFileGenerator.Helpers;
using Xunit;

namespace _3dEYE.TestFileGenerator.UnitTests.Helpers;

public class ByteSizeTests
{
    [Theory]
    [InlineData("42", 42L)]
    [InlineData(" 2 kb ", 2_048L)]
    [InlineData("50MB", 52_428_800L)]
    [InlineData("1gb", 1_073_741_824L)]
    [InlineData("9223372036854775807", long.MaxValue)]
    public void When_SizeIsValid_Then_ParsingReturnsExpectedByteCount(string input, long expected)
    {
        Assert.True(ByteSize.TryParse(input, out var bytes));
        Assert.Equal(expected, bytes);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1MB")]
    [InlineData("1.5MB")]
    [InlineData("2TB")]
    [InlineData("9223372036854775808")]
    [InlineData("8589934592GB")]
    public void When_SizeIsInvalidOrOverflows_Then_ParsingFailsAndReturnsZeroBytes(string input)
    {
        Assert.False(ByteSize.TryParse(input, out var bytes));
        Assert.Equal(0L, bytes);
    }
}
