using _3dEYE.Common.Models;
using Xunit;

namespace _3dEYE.Common.UnitTests.Models;

public class EntryTests
{
    [Theory]
    [InlineData("")]
    [InlineData("42")]
    [InlineData("42.Apple")]
    [InlineData("42. ")]
    [InlineData("abc. Apple")]
    [InlineData("9223372036854775808. Apple")]
    public void When_LineIsMalformed_Then_ParsingFails(string line)
    {
        // Act
        var result = Entry.TryParse(line, out var entry);

        // Assert
        Assert.False(result);
        Assert.Equal(default, entry);
    }

    [Fact]
    public void When_LineIsCorrect_Then_ParsingSucceedsAndReturnEntry()
    {
        // Arrange
        const string line = "2.  Яблоко. Green ";

        // Act
        var result = Entry.TryParse(line, out var entry);

        // Assert
        Assert.True(result);
        Assert.Equal("2.  Яблоко. Green ", entry.ToString());
    }

    [Fact]
    public void When_LineIsCorrect_Then_ParsingSucceeds()
    {
        // Arrange
        const string line = "2.  Яблоко. Green ";

        // Act
        var result = Entry.TryParse(line, out var number, out var textStart);

        // Assert
        Assert.True(result);
        Assert.Equal(2L, number);
        Assert.Equal(" Яблоко. Green ", line[textStart..]);
    }
}