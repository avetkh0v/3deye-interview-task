using _3dEYE.FileSorter.Options;
using Xunit;

namespace _3dEYE.FileSorter.UnitTests.Options;

public class FileSorterOptionsTests
{
    private static FileSorterOptions ValidOptions => new()
    {
        InputPath = "input.txt",
        OutputPath = "output.txt",
        TempDirectory = "chunks",
        MaxLinesPerChunk = 1,
        MaxChunksPerMerge = 2,
        IoBufferSize = 1,
        MaxDegreeOfParallelism = 1
    };

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void When_InputPathIsNullOrWhiteSpace_Then_ValidationFails(string? path)
    {
        // Arrange
        var options = ValidOptions with { InputPath = path! };

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(options.Validate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void When_OutputPathIsNullOrWhiteSpace_Then_ValidationFails(string? path)
    {
        // Arrange
        var options = ValidOptions with { OutputPath = path! };

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(options.Validate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void When_TempDirectoryIsNullOrWhiteSpace_Then_ValidationFails(string? path)
    {
        // Arrange
        var options = ValidOptions with { TempDirectory = path! };

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(options.Validate);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void When_MaxLinesPerChunkIsBelowMinimum_Then_ValidationFails(int value)
    {
        // Arrange
        var options = ValidOptions with { MaxLinesPerChunk = value };

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(nameof(FileSorterOptions.MaxLinesPerChunk), options.Validate);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void When_MaxChunksPerMergeIsBelowMinimum_Then_ValidationFails(int value)
    {
        // Arrange
        var options = ValidOptions with { MaxChunksPerMerge = value };

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(nameof(FileSorterOptions.MaxChunksPerMerge), options.Validate);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void When_IoBufferSizeIsBelowMinimum_Then_ValidationFails(int value)
    {
        // Arrange
        var options = ValidOptions with { IoBufferSize = value };

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(nameof(FileSorterOptions.IoBufferSize), options.Validate);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void When_MaxDegreeOfParallelismIsBelowMinimum_Then_ValidationFails(int value)
    {
        // Arrange
        var options = ValidOptions with { MaxDegreeOfParallelism = value };

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(nameof(FileSorterOptions.MaxDegreeOfParallelism), options.Validate);
    }
}
